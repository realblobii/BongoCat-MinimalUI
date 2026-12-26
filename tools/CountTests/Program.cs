using System;
using System.Globalization;

CultureInfo.CurrentCulture = new CultureInfo("de-DE");
var cases = new (long Count, string Expected)[] {
    (0, "0"), (9999, "9,999"), (10000, "10.0k"), (10050, "10.1k"),
    (99949, "99.9k"), (99950, "100k"), (123456, "123k"),
    (999499, "999k"), (999500, "1.00m"), (1000000, "1.00m"),
    (1234567, "1.23m"), (9995000, "10.0m"), (12345678, "12.3m"),
    (123456789, "123m"), (999500000, "1.00b"), (int.MaxValue, "2.15b")
};
foreach (var (count, expected) in cases)
{
    string actual = CountFormat.Display(count, true);
    if (actual != expected) throw new Exception($"{count} expected {expected}, got {actual}");
}
if (CountFormat.Display(9999, false) != "9999") throw new Exception("Separator setting");
Console.WriteLine("17 formatting checks passed.");
