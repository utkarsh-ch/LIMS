using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text.Json.Serialization;

namespace NCLims.Models.DTOs;

public class SelectorVm
{
    [JsonInclude]
    [JsonPropertyName("selectors")]
    public Dictionary<string, int?> Selectors = new Dictionary<string, int?>();

    public int? Value(string key)
    {
        if (key == null) return null;
        if (!Selectors.ContainsKey(key)) return null;
        return Selectors[key];
    }

    public string Key(int? value)
    {
        if (value is null) return null;
        var ret = Selectors
            .FirstOrDefault(s => s.Value == value).Key;
        return ret;
    }

    public List<DropDownItem> DropDownItems()
    {
        return Selectors.Select(s => new DropDownItem { Id = s.Value ?? 0, Label = s.Key }).ToList();
    }

    public List<string> Keys => Selectors.Select(s => s.Key).ToList();

    public void FromEnum<T>(bool orderbyValue = false, bool isFirstElementBlank = false) where T : Enum
    {
        var values = Enum.GetValues(typeof(T));

        if (isFirstElementBlank)
            Selectors.Add("", null);

        var pairs =
            from object? value in values
            let field = value.GetType().GetField(value.ToString())
            let attribs = field.GetCustomAttributes(typeof(DescriptionAttribute), true)
            let name = attribs.Length > 0 ? ((DescriptionAttribute)attribs[0]).Description : value.ToString()
            let intValue = (int)value
            select new KeyValuePair<string, int?>(name, intValue);

        pairs = orderbyValue ? pairs.OrderBy(p => p.Value) : pairs.OrderBy(p => p.Key);

        foreach (var pair in pairs)
            Selectors.Add(pair.Key, pair.Value);
    }

    public T ToEnum<T>(string key) where T : Enum
    {
        var found = Enum.TryParse(typeof(T), key, ignoreCase: true, result: out var result);

        if(!found) throw new InvalidDataException($"Value '{key}' not contained in Enum '{typeof(T)}'");

        return (T)Convert.ChangeType(result, typeof(T));
    }
}