using System;
using System.Collections.Generic;
using System.Linq;
using NCLims.Models.Enums;

namespace NCLims.Business;

public static class MathExtensions
{
    // Return the standard deviation of an array of Doubles.
    //
    // If the second argument is True, evaluate as a sample.
    // If the second argument is False, evaluate as a population.
    public static double? StdDev(this IEnumerable<double> values,
        bool as_sample = true)
    {
        if (values == null) throw new ArgumentNullException(nameof(values));
        if (values.Count() < 3) return null;

        // Get the mean.
        //   var mean = values.Sum() / values.Count();
        var mean = values.Average();

        // Get the sum of the squares of the differences
        // between the values and the mean.
        var squares_query =
            from double value in values
            select (value - mean) * (value - mean);
        var sum_of_squares = squares_query.Sum();

        return as_sample 
            ? Math.Sqrt(sum_of_squares / (values.Count() - 1)) 
            : Math.Sqrt(sum_of_squares / values.Count());
    }

    public static double? Rsd(this IEnumerable<double> values, double? stdDev)
    {
        if (stdDev is null) return null;
        if (values.Count() < 3) return null;
        if (stdDev == 0D) return 0D;

        var absoluteMean = Math.Abs(values.Average());
        if (absoluteMean == 0D) return 0D;

        return (stdDev * 100D) / absoluteMean;
    }

    public static double Rpd(double x1, double x2)
    {
        if (x1 == 0D && x2 == 0D) return 0;
        return (Math.Abs(x1 - x2) / ((x2 + x1) / 2D)) * 100D;
    }

    /*
     *RULES FOR SIGNIFICANT FIGURES

        1. All non-zero numbers ARE significant. The number 33.2 has THREE significant figures because all of the digits present are non-zero.

        2. Zeros between two non-zero digits ARE significant. 2051 has FOUR significant figures. The zero is between a 2 and a 5.

        3. Leading zeros are NOT significant. They're nothing more than "place holders." The number 0.54 has only TWO significant figures. 0.0032 also has TWO significant figures. All of the zeros are leading.

        4. Trailing zeros to the right of the decimal ARE significant. There are FOUR significant figures in 92.00.

        92.00 is different from 92: a scientist who measures 92.00 milliliters knows his value to the nearest 1/100th milliliter; meanwhile his colleague who measured 92 milliliters only knows his value to the nearest 1 milliliter. It's important to understand that "zero" does not mean "nothing." Zero denotes actual information, just like any other number. You cannot tag on zeros that aren't certain to belong there.

        5. Trailing zeros in a whole number with the decimal shown ARE significant. Placing a decimal at the end of a number is usually not done. By convention, however, this decimal indicates a significant zero. For example, "540." indicates that the trailing zero IS significant; there are THREE significant figures in this value.

        6. Trailing zeros in a whole number with no decimal shown are NOT significant. Writing just "540" indicates that the zero is NOT significant, and there are only TWO significant figures in this value.

        7. Exact numbers have an INFINITE number of significant figures. This rule applies to numbers that are definitions. For example, 1 meter = 1.00 meters = 1.0000 meters =
        1.0000000000000000000 meters, etc.

        So now back to the example posed in the Rounding Tutorial: Round 1000.3 to four significant figures. 1000.3 has five significant figures (the zeros are between non-zero digits 1 and 3, so by rule 2 above, they are significant.) We need to drop the final 3, and since 3 < 5, we leave the last zero alone. so 1000. is our four-significant-figure answer. (from rules 5 and 6, we see that in order for the trailing zeros to "count" as significant, they must be followed by a decimal. Writing just "1000" would give us only one significant figure.)

        8. For a number in scientific notation: N x 10x, all digits comprising N ARE significant by the first 6 rules; "10" and "x" are NOT significant. 5.02 x 104 has THREE significant figures: "5.02." "10 and "4" are not significant.

        Rule 8 provides the opportunity to change the number of significant figures in a value by manipulating its form. For example, let's try writing 1100 with THREE significant figures. By rule 6, 1100 has TWO significant figures; its two trailing zeros are not significant. If we add a decimal to the end, we have 1100., with FOUR significant figures (by rule 5.) But by writing it in scientific notation: 1.10 x 103, we create a THREE-significant-figure value.


     */
    public static string RoundToSignificantDigits(this double d, int digits)
    {
        if (Math.Abs(d) < .0000001)
            return "0.00";

        var scale = (decimal)Math.Pow(10, Math.Floor(Math.Log10(Math.Abs(d))) + 1);

        var rounded = (double)(scale * Math.Round((decimal)d / scale, digits, MidpointRounding.AwayFromZero));
        var roundedText = rounded.ToString("0.###########");

        // We don't fix exponential notation yet.
        if (roundedText.Contains("E") || roundedText.Contains("e"))
            return roundedText;

        // Add trailing zeros where needed.
        var stripped = roundedText.Replace(".", null).TrimStart(new[] { '0' });
        var remainingDigits = stripped.Length;
        var missingDigits = digits - remainingDigits;

        if (missingDigits <= 0) return roundedText;
        if (!roundedText.Contains('.'))
            roundedText += ".";
        var paddedLength = roundedText.Length + missingDigits;
        roundedText = roundedText.PadRight(paddedLength, '0');

        return roundedText;
    }

    public static string RoundToSignificantDigits(this double? ds, int digits)
    {
        if (digits == 0) return ds?.ToString();
        return ds == null ? null : RoundToSignificantDigits(ds.Value, digits);
    }

    private static string DigitsAfterDecimalPoint(this double? ds, int digits)
    {
        if (ds is null) return null;
        var rounded = Math.Round(ds.Value, digits, MidpointRounding.AwayFromZero);
        var format = "f" + ((digits > 0) ? digits : 0);
        return rounded.ToString(format);
    }

    public static string FormatDouble(this double? ds, int digits, DecimalFormatType formatType)
    {
        if (ds is null) return null;
        return formatType switch
        {
            DecimalFormatType.SignificantDigits => ds.RoundToSignificantDigits(digits),
            DecimalFormatType.DigitsAfterTheDecimalPoint => ds.DigitsAfterDecimalPoint(digits),
            _ => throw new ArgumentOutOfRangeException(nameof(formatType), formatType, null)
        };
    }
}