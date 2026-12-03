using System.Globalization;

namespace TeploobmenWeb;

public static class Num
{
    private static readonly CultureInfo Ru = CultureInfo.GetCultureInfo("ru-RU");

    public static string F(double value, string format = "0.0")
        => value.ToString(format, Ru);
}
