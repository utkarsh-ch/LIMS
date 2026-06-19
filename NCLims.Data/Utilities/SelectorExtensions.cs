using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using NCLims.Models;
using NCLims.Models.DTOs;
using Telerik.DataSource.Extensions;

namespace NCLims.Data.Utilities;

public static partial class LinqExtension
{
    // If the source table has a record with this key, it means to add a blank first element.
    //  and suppress that record from the list.
    public static string FakeNullRecordSignal = "<null>";

    public static async Task<SelectorVm> ToSelectorVmAsync(
        this IQueryable<KeyValuePair<string, int?>> sourceQuery,
        bool orderByKey = true,
        bool isFirstElementBlank = false)
    {
        try
        {
            if (sourceQuery == null) throw new ArgumentNullException(nameof(sourceQuery));
            var source = await sourceQuery.ToListAsync();
            if (orderByKey)
            {
                source = source.OrderBy(k => k.Key).ToList();
            }
            var sv = new SelectorVm();
            var fakeNullRecords = source.Where(s => s.Key.Equals(FakeNullRecordSignal)).ToList();
            if (isFirstElementBlank || fakeNullRecords.Any()) sv.Selectors.Add(string.Empty, null);
            source.RemoveAll(s => s.Key.Equals(FakeNullRecordSignal, StringComparison.InvariantCultureIgnoreCase));
            sv.Selectors.AddRange(source);
            return sv;
        }
        catch (Exception ex)
        {

            throw ex;
        }
    }

    public static SelectorVm ToSelectorVm(
        this IQueryable<KeyValuePair<string, int?>> sourceQuery,
        bool orderByKey = true,
        bool isFirstElementBlank = false)
    {
        try
        {
            if (sourceQuery == null) throw new ArgumentNullException(nameof(sourceQuery));
            var source = sourceQuery.ToList();
            if (orderByKey)
            {
                source = source.OrderBy(k => k.Key).ToList();
            }
            var sv = new SelectorVm();
            var fakeNullRecords = source.Where(s => s.Key.Equals(FakeNullRecordSignal)).ToList();
            if (isFirstElementBlank || fakeNullRecords.Any()) sv.Selectors.Add(string.Empty, null);
            source.RemoveAll(s => s.Key.Equals(FakeNullRecordSignal, StringComparison.InvariantCultureIgnoreCase));
            sv.Selectors.AddRange(source);
            return sv;
        }
        catch (Exception ex)
        {

            throw ex;
        }
    }


    public static async Task<SelectorVm> ToSelectorVmAsync<T>(
        this IQueryable<T> sourceQuery,
        bool orderByKey = true, bool isFirstElementBlank = false) where T : INamedModel
    {
        try
        {
            return await sourceQuery
                .Select(q => new KeyValuePair<string, int?>(q.Name, q.Id))
                .ToSelectorVmAsync(orderByKey, isFirstElementBlank);

        }
        catch (Exception ex)
        {

            throw ex;
        }
    }
}