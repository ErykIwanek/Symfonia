using SymfoniaApplication.Application.Helpers;

namespace SymfoniaApplication.Tests.Helpers;

public class WeatherDescriptionHelperTests
{
    [Theory]
    [InlineData(0,  "Clear sky")]
    [InlineData(1,  "Mainly clear")]
    [InlineData(2,  "Partly cloudy")]
    [InlineData(3,  "Overcast")]
    [InlineData(45, "Foggy")]
    [InlineData(48, "Foggy")]
    [InlineData(51, "Drizzle")]
    [InlineData(53, "Drizzle")]
    [InlineData(55, "Drizzle")]
    [InlineData(56, "Freezing drizzle")]
    [InlineData(57, "Freezing drizzle")]
    [InlineData(61, "Rain")]
    [InlineData(63, "Rain")]
    [InlineData(65, "Rain")]
    [InlineData(66, "Freezing rain")]
    [InlineData(67, "Freezing rain")]
    [InlineData(71, "Snow fall")]
    [InlineData(73, "Snow fall")]
    [InlineData(75, "Snow fall")]
    [InlineData(77, "Snow grains")]
    [InlineData(80, "Rain showers")]
    [InlineData(81, "Rain showers")]
    [InlineData(82, "Rain showers")]
    [InlineData(85, "Snow showers")]
    [InlineData(86, "Snow showers")]
    [InlineData(95, "Thunderstorm")]
    [InlineData(96, "Thunderstorm with hail")]
    [InlineData(99, "Thunderstorm with hail")]
    public void GetDescription_KnownCode_ReturnsExpectedString(int code, string expected)
    {
        var result = WeatherDescriptionHelper.GetDescription(code);

        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(4)]
    [InlineData(100)]
    [InlineData(999)]
    public void GetDescription_UnknownCode_ReturnsUnknown(int code)
    {
        var result = WeatherDescriptionHelper.GetDescription(code);

        Assert.Equal("Unknown", result);
    }
}
