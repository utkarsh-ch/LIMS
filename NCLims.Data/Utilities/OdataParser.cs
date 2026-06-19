using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;

namespace NCLims.Data.Utilities;

public class OdataParser
{

    static readonly char[] amper = {'&'};

    public Pager Pager { get; protected set; }
    public List<QueryFilter> Filters { get; protected set; } = new List<QueryFilter>();
    public QuerySortBy Sorter { get; protected set; }

    //$count=true&$filter=(contains(Name,'a') and contains(ClientType,'c'))&$orderby=ClientType&$skip=0&$top=15
    public OdataParser(string odata)
    {
        odata = WebUtility.UrlDecode(odata);
        var fields = odata.Split(amper, StringSplitOptions.RemoveEmptyEntries);
        Pager = null;
        Sorter = null;
        Filters = null;
        Pager = Pager.ParsePager(fields);
        Sorter = QuerySortBy.ParseSortBy(fields);
        Filters = Utilities.QueryFilter.ParseQueryFilters(fields);
    }

    public QueryFilter QueryFilter(string fieldName)
    {
        var field = Filters.SingleOrDefault(f => f.FieldName == fieldName);
        return field;
    }
}

public class QueryFilter
{
    private const string filterSig = "$filter";
    private const string andSig = "and";
    private const string containsSig = "contains";
    private const string equalsSig = "eq";
    private static char[] comma = {','};
    private static char space = ' ';
    public string FieldName { get; set; }
    public string Value { get; set; }

    public QueryFilter(string fieldName, string Value)
    {
        FieldName = fieldName;
        this.Value = Value;
    }

    // $filter=(contains(Name,'a') and contains(ClientType,'c'))
    public static List<QueryFilter> ParseQueryFilters(string[] fields)
    {
        var filters = new List<QueryFilter>();
        if (fields == null || !fields.Any()) return filters;

        var filterField = fields.FirstOrDefault(f => f.Contains(filterSig));
        if (filterField == null) return filters;

        var filterTerms = filterField
            .Replace(filterSig, string.Empty)
            .Split(andSig, StringSplitOptions.RemoveEmptyEntries);

        filters.AddRange(from filterTerm in filterTerms
            where filterTerm.Contains(containsSig)
            select filterTerm.Replace(containsSig, string.Empty)
                .Replace("(", string.Empty)
                .Replace(")", string.Empty)
                .Replace("=", string.Empty)
                .Replace("'", string.Empty)
                .Trim()
            into term
            select term.Split(comma, StringSplitOptions.RemoveEmptyEntries)
            into pairs
            where pairs.Length == 2
            select new QueryFilter(pairs[0].Trim(), pairs[1].Trim()));

        filters.AddRange(from filterTerm in filterTerms
            where filterTerm.Contains(equalsSig)
            select filterTerm.Replace(equalsSig + space, string.Empty)
                .Replace("(", string.Empty)
                .Replace(")", string.Empty)
                .Replace("=", string.Empty)
                .Replace("'", string.Empty)
                .Replace("True", "true")
                .Replace("False", "false")
                .Trim()
            into term
            select term.Split(space, StringSplitOptions.RemoveEmptyEntries)
            into pairs
            where pairs.Length == 2
            select new QueryFilter(pairs[0].Trim(), pairs[1].Trim()));

        return filters;
    }
}

public class QuerySortBy
{
    private const string sortSig = "$orderby=";
    private const string ascSig = "asc";
    private const string descSig = "desc";
    private static readonly char[] comma = {','};
    public string FieldName { get; set; }
    public bool Descending { get; set; }

    // $orderby=ClientType
    public static QuerySortBy ParseSortBy(string[] fields)
    {
        var sortField = fields.FirstOrDefault(f => f.Contains(sortSig));
        if (sortField == null) return null;

        var descending = sortField.Contains(descSig);
        sortField = sortField
            .Replace(ascSig, string.Empty)
            .Replace(descSig, string.Empty)
            .Replace(sortSig, string.Empty)
            .Replace(" ", string.Empty)
            .Trim();
            
        var sortTerms = sortField.Split(comma, StringSplitOptions.RemoveEmptyEntries);
        if (!sortTerms.Any()) return null;

        var fieldName = sortTerms[0].Replace("/", string.Empty);
        return new QuerySortBy(fieldName, descending);
    }

    public QuerySortBy(string name, bool descending)
    {
            
        FieldName = name;
        Descending = descending;
    }
}

public class Pager
{
    private const string topSig = "$top=";
    private const string skipSig = "$skip=";

    // $skip=0&$top=15
    public static Pager ParsePager(string[] fields)
    {
        var topField = fields.FirstOrDefault(f => f.Contains(topSig));
        var skipField = fields.FirstOrDefault(f => f.Contains(skipSig));
        if (topField == null || skipField == null) return null;

        var topValue = topField.Trim().Replace(topSig, string.Empty);
        var skipValue = skipField.Trim().Replace(skipSig, string.Empty);

        return new Pager(int.Parse(topValue), int.Parse(skipValue));
    }

    public Pager(int top, int skip)
    {
        Top = top;
        Skip = skip;
    }
    public int Top { get; set;}
    public int Skip { get; set;}
}