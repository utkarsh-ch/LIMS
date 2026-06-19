using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Transactions;
using Ardalis.GuardClauses;
using FluentDateTime;
using Microsoft.EntityFrameworkCore;
using NCLims.Business.FileParsers;
using NCLims.Data;
using NCLims.Models;
using Serilog;

namespace NCLims.Business;

public class ManifestImportService
{
    private readonly ILabCounterService _counterService;
    private readonly NCLimsContextFactory _ctxFactory;
    private readonly List<string> _errors = new List<string>();
    private readonly ISelectorService _selectorService;

    public int? LabId { get; set; }

    public ManifestImportService(
        ILabCounterService counterService,
        NCLimsContextFactory ctxFactory,
        ISelectorService selectorService,
        IUserDetailService userDetailsService)
    {
        Guard.Against.Null(counterService, nameof(counterService));
        Guard.Against.Null(ctxFactory, nameof(ctxFactory));
        Guard.Against.Null(selectorService, nameof(selectorService));

        _counterService = counterService;
        _ctxFactory = ctxFactory;
        _selectorService = selectorService as SelectorService;
        LabId = userDetailsService?.Lab?.Id;
    }

    public ManifestImportService(
        ILabCounterService counterService,
        NCLimsContextFactory ctxFactory,
        ISelectorService selectorService)
    {
        Guard.Against.Null(counterService, nameof(counterService));
        Guard.Against.Null(ctxFactory, nameof(ctxFactory));
        Guard.Against.Null(selectorService, nameof(selectorService));

        _counterService = counterService;
        _ctxFactory = ctxFactory;
        _selectorService = selectorService as SelectorService;
    }

    /// <summary>
    /// Import manifest from Excel file. All data (manifest number, dates, samples) is read from the Excel file.
    /// </summary>
    public async Task<List<string>> ImportMetrcExcelManifest(int labId, Stream stream, int userId)
    {
        _errors.Clear();

        Guard.Against.Null(stream, nameof(stream));

        using (var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
        {
            await using var ctx = _ctxFactory.Create;
            _errors.Clear();
            try
            {
                var stateId = ctx.Labs.Where(x => x.Id == labId).Select(x => x.StateId).FirstOrDefault();

                Guard.Against.Null(stateId, "Null or empty StateId");

                var state = ctx.States.Single(s => s.Id == stateId);

                var stateInfo = await ctx.Labs
                    .Where(l => l.Id == labId)
                    .Select(l => new { l.StateId, StateAbbreviation = l.State.Abbreviation })
                    .SingleOrDefaultAsync();

                if (stateInfo == null) throw new InvalidOperationException($"Unknown State information.");

                var parser = MetrcManifestExcelParser.Create(_ctxFactory,
                    _selectorService as SelectorService, stateInfo.StateId, stateInfo.StateAbbreviation, labId);
                if (parser.Errors.Any()) return parser.Errors;

                parser.GenerateFieldSpecs();
                parser.ParseManifestSpreadsheet(stream);
                if (parser.Errors.Any()) return parser.Errors;
                if (!parser.Values.Any()) throw new ValidationException("Manifest is empty.");

                parser.ValidateParsedValues();

                _errors.AddRange(parser.Errors);
                if (_errors.Any()) return _errors;

                parser.ValidateParsedValuesAcrossColumns();

                _errors.AddRange(parser.Errors);
                if (_errors.Any()) return _errors;

                // Get manifest number from Excel file (first row)
                var metrcManifestNr = parser.Values[0]["MetrcManifestNumberKey"]?.ToString() ?? "";
                if (string.IsNullOrWhiteSpace(metrcManifestNr))
                {
                    _errors.Add("METRC Manifest Number is missing from Excel file");
                    return _errors;
                }
                // Pad to 10 digits
                metrcManifestNr = metrcManifestNr.PadLeft(10, '0');

                var manifest = GenerateManifestSkeleton(parser, metrcManifestNr, labId, stateId);

                await parser.MapValuesToModel(manifest);

                _errors.AddRange(parser.Errors);
                if (_errors.Any()) return _errors;

                await ValidateManifestNumbersFormAndUnique(manifest, ctx, stateId);
                if (_errors.Any()) return _errors;

                await ctx.Manifests.AddAsync(manifest);
                await ctx.SaveChangesAsync();

                scope.Complete();
                return _errors;
            }
            catch (ValidationException vex)
            {
                _errors.Add(vex.Message);
                return _errors;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "ManifestImportService.ImportExcelManifest exception");
                throw;
            }
        }
    }

    protected async Task ValidateManifestNumbersFormAndUnique(Manifest manifest, NCLimsContext ctx, int stateId)
    {
        Guard.Against.NullOrWhiteSpace(manifest.MetrcManifestId, $"Null or empty MetrcManifestNr");
        Guard.Against.Null(ctx, nameof(ctx));
        Guard.Against.Null(LabId);

        var rgx = new Regex(Manifest.MetrcManifestIdRegex);
        if (!rgx.IsMatch(manifest.MetrcManifestId)) throw new ValidationException("MetrcManifestId must be 10 numerical digits");

        var manifestExists = await ctx.Manifests.AsNoTracking()
            .AnyAsync(m =>
                m.MetrcManifestId == manifest.MetrcManifestId
                && m.StateId == stateId);

        if (manifestExists) throw new ValidationException($"Manifest Number {manifest.MetrcManifestId} already exists");

        var packageNumbers = manifest.Samples.Select(s => s.MetrcPackageNr).ToList();
        if (packageNumbers.Distinct().Count() != packageNumbers.Count)
            _errors.Add("Non-unique package numbers in manifest");

        var alreadyUsedPackageNumbers = await ctx.Samples
            .Where(s =>
                packageNumbers.Contains(s.MetrcPackageNr)
                && s.LabId == LabId)
            .Select(s => s.MetrcPackageNr)
            .ToListAsync();
        if (alreadyUsedPackageNumbers.Any())
            _errors.Add($"Package Numbers already used: {string.Join(',', alreadyUsedPackageNumbers)}");

        var incomingCcIds = manifest.Samples.Select(s => s.ConfidentCannabisId)
            .Where(ccid => ccid != null).ToList();

        var alreadyUsedCCIds = await ctx.Samples
            .Where(s =>
                incomingCcIds.Contains(s.ConfidentCannabisId)
                && s.LabId == LabId)
            .Select(s => s.ConfidentCannabisId)
            .ToListAsync();
        if (alreadyUsedCCIds.Any())
            _errors.Add($"Confident Cannabis Ids already used: {string.Join(',', alreadyUsedCCIds)}");
    }

    private Manifest GenerateManifestSkeleton(
        ExcelTableParser parser,
        string metrcManifestId,
        int labId,
        int stateId)
    {
        if (parser == null) throw new ArgumentNullException(nameof(parser));

        var labManifestId =
            _counterService.IncrementAndReturnNewValue(labId, LabCounterService.LabCounters.ManifestNr, 1);

        var manifest = new Manifest
        {
            Active = true,
            MetrcManifestId = metrcManifestId,
            LabManifestNr = labManifestId,
            LabId = labId,
            StateId = stateId,
            NeededBy = DateTime.Today.AddBusinessDays(3),
            ReceivedOn = DateTime.Now,
            NewBatch = true
        };

        var sampleCount = parser.Values.Count;
        var highestLabSampleId =
            _counterService.IncrementAndReturnNewValue(labId, LabCounterService.LabCounters.SampleNr, sampleCount);
        var firstLabSampleId = highestLabSampleId - sampleCount + 1;

        var sampleNr = firstLabSampleId;
        foreach (var sampleSpec in parser.Values)
        {
            var sample = new Sample
            {
                Active = true,
                LabSampleNr = sampleNr++,
                NeededBy = DateTime.Today.AddBusinessDays(3),
                LabId = labId
            };

            manifest.Samples.Add(sample);
        }
        return manifest;
    }
}
