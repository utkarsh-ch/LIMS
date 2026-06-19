using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using NCLims.Business.Lims6000.Parsers;
using NCLims.Data;
using NCLims.Models.Lims6000;
using Xunit;

namespace NCLims.NewBatchTests
{
    public class DataFileParsingServiceTests
    {
        private INCLimsContextFactory _ctxFactory;
        private ResourceInstrumentTestFileService _testFileService;

        public DataFileParsingServiceTests()
        {
            var ctxString = "Server =.;Database=NCLimsFeatureLocal;Trusted_Connection=True;MultipleActiveResultSets=true;";
            _ctxFactory = new NCLimsContextFactory(null, ctxString);

            _testFileService = new ResourceInstrumentTestFileService();
        }

        #region Ohio
        [Fact]
        [Trait("Category", "Integration")]
        public async Task ParseAllLevelsForOhioCannabinoidsFilesTest()
        {
            var fileNames = _testFileService.ResourceDirectory()
                .Where(fn =>
                    fn.Contains("Ohio")
                    && fn.Contains("Cannabinoids"))
                .ToList();

            var labId = 1001;

            fileNames.Should().HaveCountGreaterThan(0);

            foreach (var fileName in fileNames)
            {
                var ext = Path.GetExtension(fileName);
                try
                {
                    var sut = new DataFileParsingService(_ctxFactory);
                    var file = _testFileService.ReadTextFileFromResource(fileName);
                    var result = await sut.ParseAllLevels(file, fileName, labId);
                    ValidateResults(result, sut.FileParser);
                }
                catch (Exception ex)
                {

                    throw;
                }
            }
        }

         [Fact]
        [Trait("Category", "Integration")]
        public async Task ParseAllLevelsForOhioResidualSolventsFilesTest()
        {
            var fileNames = _testFileService.ResourceDirectory()
                .Where(fn =>
                    fn.Contains("Ohio")
                    && fn.Contains("Residual_Solvents")
                )
                .ToList();

            fileNames.Should().HaveCountGreaterThan(0);

            var labId = 1001;

            foreach (var fileName in fileNames)
            {
                var ext = Path.GetExtension(fileName);
                try
                {
                    var sut = new DataFileParsingService(_ctxFactory);
                    var file = _testFileService.ReadTextFileFromResource(fileName);
                    var result = await sut.ParseAllLevels(file, fileName, labId);
                }
                catch (Exception ex)
                {

                    throw;
                }
            }
        }

        [Fact]
        [Trait("Category", "Integration")]
        public async Task ParseAllLevelsForOhioTerpenesFilesTest()
        {
            var fileNames = _testFileService.ResourceDirectory()
                .Where(fn =>
                    fn.Contains("Ohio")
                    && fn.Contains("Terpenes")
                )
                .ToList();

            fileNames.Should().HaveCountGreaterThan(0);

            var labId = 1001;

            foreach (var fileName in fileNames)
            {
                var ext = Path.GetExtension(fileName);
                try
                {
                    var sut = new DataFileParsingService(_ctxFactory);
                    var file = _testFileService.ReadTextFileFromResource(fileName);
                    var result = await sut.ParseAllLevels(file, fileName, labId);
                    ValidateResults(result, sut.FileParser);
                }
                catch (Exception ex)
                {

                    throw;
                }
            }
        }

        [Fact]
        [Trait("Category", "Integration")]
        public async Task ParseAllLevelsForOhioPesticidesAndMycoFilesTest()
        {
            var fileNames = _testFileService.ResourceDirectory()
                .Where(fn =>
                    fn.Contains("Ohio")
                    && fn.Contains("Pesticides")
                )
                .ToList();

            fileNames.Should().HaveCountGreaterThan(0);

            var labId = 1001;

            foreach (var fileName in fileNames)
            {
                var ext = Path.GetExtension(fileName);
                try
                {
                    var sut = new DataFileParsingService(_ctxFactory);
                    var file = _testFileService.ReadTextFileFromResource(fileName);
                    var result = await sut.ParseAllLevels(file, fileName, labId);
                    ValidateResults(result, sut.FileParser);
                }
                catch (Exception ex)
                {

                    throw;
                }
            }
        }

        [Fact]
        [Trait("Category", "Integration")]
        public async Task ParseAllLevelsForOhioHeavyMetalsFilesTest()
        {
            var fileNames = _testFileService.ResourceDirectory()
                .Where(fn =>
                    fn.Contains("Ohio")
                    && fn.Contains("Metals")
                )
                .ToList();

            fileNames.Should().HaveCountGreaterThan(0);

            var labId = 1001;

            foreach (var fileName in fileNames)
            {
                var ext = Path.GetExtension(fileName);
                try
                {
                    var sut = new DataFileParsingService(_ctxFactory);
                    var file = _testFileService.ReadTextFileFromResource(fileName);
                    var result = await sut.ParseAllLevels(file, fileName, labId);
                    ValidateResults(result, sut.FileParser);
                }
                catch (Exception ex)
                {

                    throw;
                }
            }
        }

        #endregion

        #region Mich

        [Fact]
        [Trait("Category", "Integration")]
        public async Task ParseAllLevelsForMichCannabinoidsFilesTest()
        {
            var fileNames = _testFileService.ResourceDirectory()
                .Where(fn =>
                    fn.Contains("Mich")
                    && fn.Contains("Potency"))
                .ToList();

            fileNames.Should().HaveCountGreaterThan(0);

            var labId = 1003;

            foreach (var fileName in fileNames)
            {
                var ext = Path.GetExtension(fileName);
                try
                {
                    var sut = new DataFileParsingService(_ctxFactory);
                    var file = _testFileService.ReadTextFileFromResource(fileName);
                    var result = await sut.ParseAllLevels(file, fileName, labId);
                    ValidateResults(result, sut.FileParser);
                }
                catch (Exception ex)
                {

                    throw;
                }
            }
        }


        [Fact]
        [Trait("Category", "Integration")]
        public async Task ParseAllLevelsForMichResidualSolventsFilesTest()
        {
            var fileNames = _testFileService.ResourceDirectory()
                .Where(fn =>
                    fn.Contains("Mich")
                    && fn.Contains("Solvents"))
                .ToList();

            fileNames.Should().HaveCountGreaterThan(0);

            var labId = 1003;

            foreach (var fileName in fileNames)
            {
                var ext = Path.GetExtension(fileName);
                try
                {
                    var sut = new DataFileParsingService(_ctxFactory);
                    var file = _testFileService.ReadTextFileFromResource(fileName);
                    var result = await sut.ParseAllLevels(file, fileName, labId);
                    ValidateResults(result, sut.FileParser);
                }
                catch (Exception ex)
                {

                    throw;
                }
            }
        }

        [Fact]
        [Trait("Category", "Integration")]
        public async Task ParseAllLevelsForMichTerpenesFilesTest()
        {
            var fileNames = _testFileService.ResourceDirectory()
                .Where(fn =>
                    fn.Contains("Mich")
                    && fn.Contains("Terpenes")
                )
                .ToList();

            fileNames.Should().HaveCountGreaterThan(0);

            var labId = 1003;

            foreach (var fileName in fileNames)
            {
                var ext = Path.GetExtension(fileName);
                try
                {
                    var sut = new DataFileParsingService(_ctxFactory);
                    var file = _testFileService.ReadTextFileFromResource(fileName);
                    var result = await sut.ParseAllLevels(file, fileName, labId);
                    ValidateResults(result, sut.FileParser);
                }
                catch (Exception ex)
                {

                    throw;
                }
            }
        }


        [Fact]
        [Trait("Category", "Integration")]
        public async Task ParseAllLevelsForMichCRAbyGCFilesTest()
        {
            var fileNames = _testFileService.ResourceDirectory()
                .Where(fn =>
                    fn.Contains("Mich")
                    && fn.Contains("CRA")
                    && fn.Contains("GC")
                )
                .ToList();

            fileNames.Should().HaveCountGreaterThan(0);

            var labId = 1003;

            foreach (var fileName in fileNames)
            {
                var ext = Path.GetExtension(fileName);
                try
                {
                    var sut = new DataFileParsingService(_ctxFactory);
                    var file = _testFileService.ReadTextFileFromResource(fileName);
                    var result = await sut.ParseAllLevels(file, fileName, labId);
                    ValidateResults(result, sut.FileParser);
                }
                catch (Exception ex)
                {

                    throw;
                }
            }
        }

        [Fact]
        [Trait("Category", "Integration")]
        public async Task ParseAllLevelsForMichCRAbyLCFilesTest()
        {
            var fileNames = _testFileService.ResourceDirectory()
                .Where(fn =>
                    fn.Contains("Mich")
                    && fn.Contains("CRA")
                    && fn.Contains("LC")
                    && !fn.Contains("LCMS1")
                    && !fn.Contains("LCMS2")
                )
                .ToList();

            fileNames.Should().HaveCountGreaterThan(0);

            var labId = 1003;

            foreach (var fileName in fileNames)
            {
                var ext = Path.GetExtension(fileName);
                try
                {
                    var sut = new DataFileParsingService(_ctxFactory);
                    var file = _testFileService.ReadTextFileFromResource(fileName);
                    var result = await sut.ParseAllLevels(file, fileName, labId);
                    ValidateResults(result, sut.FileParser);
                }
                catch (Exception ex)
                {

                    throw;
                }
            }
        }

        [Fact]
        [Trait("Category", "Integration")]
        public async Task ParseAllLevelsForMichCRAbyLCMS1FilesTest()
        {
            var fileNames = _testFileService.ResourceDirectory()
                .Where(fn =>
                    fn.Contains("Mich")
                    && fn.Contains("CRA")
                    && fn.Contains("LCMS1")
                )
                .ToList();

            fileNames.Should().HaveCountGreaterThan(0);

            var labId = 1003;

            foreach (var fileName in fileNames)
            {
                var ext = Path.GetExtension(fileName);
                try
                {
                    var sut = new DataFileParsingService(_ctxFactory);
                    var file = _testFileService.ReadTextFileFromResource(fileName);
                    var result = await sut.ParseAllLevels(file, fileName, labId);
                    ValidateResults(result, sut.FileParser);
                }
                catch (Exception ex)
                {

                    throw;
                }
            }
        }

        [Fact]
        [Trait("Category", "Integration")]
        public async Task ParseAllLevelsForMichCRAbyLCMS2FilesTest()
        {
            var fileNames = _testFileService.ResourceDirectory()
                .Where(fn =>
                    fn.Contains("Mich")
                    && fn.Contains("CRA")
                    && fn.Contains("LCMS2")
                )
                .ToList();

            fileNames.Should().HaveCountGreaterThan(0);

            var labId = 1003;

            foreach (var fileName in fileNames)
            {
                var ext = Path.GetExtension(fileName);
                try
                {
                    var sut = new DataFileParsingService(_ctxFactory);
                    var file = _testFileService.ReadTextFileFromResource(fileName);
                    var result = await sut.ParseAllLevels(file, fileName, labId);
                    ValidateResults(result, sut.FileParser);
                }
                catch (Exception ex)
                {

                    throw;
                }
            }
        }

        [Fact]
        [Trait("Category", "Integration")]
        public async Task ParseAllLevelsForMichMycotoxinsFilesTest()
        {
            var fileNames = _testFileService.ResourceDirectory()
                .Where(fn =>
                    fn.Contains("Mich")
                    && fn.Contains("Mycotoxins")
                )
                .ToList();

            fileNames.Should().HaveCountGreaterThan(0);

            var labId = 1003;

            foreach (var fileName in fileNames)
            {
                var ext = Path.GetExtension(fileName);
                try
                {
                    var sut = new DataFileParsingService(_ctxFactory);
                    var file = _testFileService.ReadTextFileFromResource(fileName);
                    var result = await sut.ParseAllLevels(file, fileName, labId);
                    ValidateResults(result, sut.FileParser);
                }
                catch (Exception ex)
                {

                    throw;
                }
            }
        }

        [Fact]
        [Trait("Category", "Integration")]
        public async Task ParseAllLevelsForMichVitaminEAcetateFilesTest()
        {
            var fileNames = _testFileService.ResourceDirectory()
                .Where(fn =>
                    fn.Contains("Mich")
                    && fn.Contains("Vitamin")
                )
                .ToList();

            fileNames.Should().HaveCountGreaterThan(0);

            var labId = 1003;

            foreach (var fileName in fileNames)
            {
                var ext = Path.GetExtension(fileName);
                try
                {
                    var sut = new DataFileParsingService(_ctxFactory);
                    var file = _testFileService.ReadTextFileFromResource(fileName);
                    var result = await sut.ParseAllLevels(file, fileName, labId);
                    ValidateResults(result, sut.FileParser);
                }
                catch (Exception ex)
                {

                    throw;
                }
            }
        }

        [Fact]
        [Trait("Category", "Integration")]
        public async Task ParseAllLevelsForMichHomogeneityFilesTest()
        {
            var fileNames = _testFileService.ResourceDirectory()
                .Where(fn =>
                    fn.Contains("Mich")
                    && fn.Contains("Homogeneity")
                )
                .ToList();

            fileNames.Should().HaveCountGreaterThan(0);

            var labId = 1003;

            foreach (var fileName in fileNames)
            {
                var ext = Path.GetExtension(fileName);
                try
                {
                    var sut = new DataFileParsingService(_ctxFactory);
                    var file = _testFileService.ReadTextFileFromResource(fileName);
                    var result = await sut.ParseAllLevels(file, fileName, labId);
                    ValidateResults(result, sut.FileParser);
                }
                catch (Exception ex)
                {

                    throw;
                }
            }
        }

        [Fact]
        [Trait("Category", "Integration")]
        public async Task ParseAllLevelsForMichHeavyMetalsFilesTest()
        {
            var fileNames = _testFileService.ResourceDirectory()
                .Where(fn =>
                    fn.Contains("Mich")
                    && fn.Contains("Metals")
                )
                .ToList();

            fileNames.Should().HaveCountGreaterThan(0);

            var labId = 1003;

            foreach (var fileName in fileNames)
            {
                var ext = Path.GetExtension(fileName);
                try
                {
                    var sut = new DataFileParsingService(_ctxFactory);
                    var file = _testFileService.ReadTextFileFromResource(fileName);
                    var result = await sut.ParseAllLevels(file, fileName, labId);
                    ValidateResults(result, sut.FileParser);
                }
                catch (Exception ex)
                {

                    throw;
                }
            }
        }

        #endregion

        [Fact]
        [Trait("Category", "Integration")]
        public void GetResourceDirectoryTest()
        {
            var fileNames = _testFileService.ResourceDirectory()
                .Where(fn => 
                    fn.Contains("Ohio")
                    && fn.Contains("HPLC"))
                .ToList();

            var file = _testFileService.ReadTextFileFromResource(fileNames[0]);
        }

        private void ValidateResults(InstrumentFileRaw raw, FileParser parser)
        {
            raw.Should().NotBeNull("there should always be file information.");
            raw.InstrumentSampleRaws.Should().NotBeEmpty("there should always be at least one sample.");
            foreach (var sample in raw.InstrumentSampleRaws)
                sample.InstrumentAnalyteRaws.Should()
                    .NotBeEmpty("there should always be at least on analyte for each sample.");

            var fileLevelFields = parser.Fields
                .Where(f =>
                    f.DataFileLevel == DataFileLevel.File
                    && f.Required)
                .ToList();

            ValidateProperty(raw, fileLevelFields);

            var sampleLevelFields = parser.Fields
                .Where(f =>
                    f.DataFileLevel == DataFileLevel.Sample
                    && f.Required)
                .ToList();

            foreach (var sample in raw.InstrumentSampleRaws)
                ValidateProperty(sample, sampleLevelFields);

            var analyteLevelFields = parser.Fields
                .Where(f =>
                    f.DataFileLevel == DataFileLevel.Analyte
                    && f.Required)
                .ToList();

            foreach (var analyte in raw.InstrumentSampleRaws.SelectMany(s => s.InstrumentAnalyteRaws))
                ValidateProperty(analyte, analyteLevelFields);
        }

        private static void ValidateProperty(object raw, List<FileParserField> fileLevelFields)
        {
            foreach (var field in fileLevelFields)
            {
                var property = raw.GetType().GetProperty(field.BindingProperty);
                var value = property.GetValue(raw);
                value.Should().NotBeNull($"because {property.Name} should have a value in {raw.GetType()} ");
            }
        }
    }
}
