using System.Globalization;
using TeploobmenWeb.Infrastructure;
using Xunit;

namespace TeploobmenLib.Tests.Web;

public class FlexibleDoubleModelBinderTests
{
    [Theory]
    [InlineData("2,3", 2.3)]
    [InlineData("2.3", 2.3)]
    [InlineData(" 0,73 ", 0.73)]
    [InlineData("−5,5", -5.5)]
    [InlineData("1,5e2", 150.0)]
    [InlineData("-100", -100.0)]
    public void TryParse_AcceptsDotAndComma_InAnyCulture(string raw, double expected)
    {
        var original = CultureInfo.CurrentCulture;

        try
        {
            foreach (var cultureName in new[] { "ru-RU", "en-US" })
            {
                CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(cultureName);

                Assert.True(FlexibleDoubleModelBinder.TryParse(raw, out var actual));
                Assert.Equal(expected, actual, 9);
            }
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("abc")]
    [InlineData("1,2,3")]
    [InlineData("1.2.3")]
    [InlineData("1e400")]
    [InlineData("NaN")]
    [InlineData("Infinity")]
    public void TryParse_RejectsInvalidValues(string? raw)
    {
        Assert.False(FlexibleDoubleModelBinder.TryParse(raw, out _));
    }
}
