using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace NCLims.Utilities;

public static class StringExtensions
{
    public static bool IsDigitsOnly(this string str)
    {
        return str.All(c => c >= '0' && c <= '9');
    }

    public static bool IsAlphabetOnly(this string str)
    {
        return Regex.IsMatch(str, @"^[a-zA-Z]+$");
    }

    public static string ToValidFileName(this string str)
    {
        var fileName = Regex.Replace(str, "[^a-zA-Z0-9&_-]+", " ");
        return fileName;
    }

    public static DateTime AddBusinessDays(this DateTime dt, int nDays, bool includeSaturdayAsBusinessDay = false)
    {
        int weeks = nDays / (includeSaturdayAsBusinessDay ? 6 : 5);
        nDays %= (includeSaturdayAsBusinessDay ? 6 : 5);
        while ((dt.DayOfWeek == DayOfWeek.Saturday && !includeSaturdayAsBusinessDay) || dt.DayOfWeek == DayOfWeek.Sunday)
            dt = dt.AddDays(1);

        while (nDays-- > 0)
        {
            dt = dt.AddDays(1);
            if (dt.DayOfWeek == DayOfWeek.Saturday && !includeSaturdayAsBusinessDay)
                dt = dt.AddDays(2);
            if (dt.DayOfWeek == DayOfWeek.Sunday && includeSaturdayAsBusinessDay)
                dt = dt.AddDays(1);
        }
        return dt.AddDays(weeks * 7);
    }

    public static DateTime Next(this DateTime from, DayOfWeek dayOfWeek, string dayTime = null)
    {
        int start = (int)from.DayOfWeek;
        int target = (int)dayOfWeek;
        if (target <= start)
            target += 7;

        var date = from.AddDays(target - start);

        if (string.IsNullOrEmpty(dayTime))
            return date;

        var time = TimeSpan.Parse(dayTime);
        return date + time;
    }
}