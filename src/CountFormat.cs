using System;
using System.Globalization;

internal static class CountFormat
{
    // The game uses a signed 32-bit counter, so billions cover its full range.
    internal static string Display(long count, bool separators)
    {
        var culture = CultureInfo.InvariantCulture;
        if (count < 10000) return count.ToString(separators ? "N0" : "0", culture);

        decimal value = count / 1000m;
        const string suffix = "kmb";
        for (int tier = 0; ; tier++)
        {
            int places = value < 10 ? 2 : value < 100 ? 1 : 0;
            decimal rounded = Math.Round(value, places, MidpointRounding.AwayFromZero);
            if (rounded < 1000 || tier == suffix.Length - 1)
            {
                string pattern = rounded < 10 ? "0.00" : rounded < 100 ? "0.0" : "0";
                return rounded.ToString(pattern, culture) + suffix[tier];
            }
            value /= 1000;
        }
    }
}
