namespace SymfoniaApplication.Infrastructure.Options;

public class OpenMeteoOptions
{
    public const string SectionName = "OpenMeteo";

    public string ForecastBaseUrl { get; set; } = string.Empty;
    public string GeocodingBaseUrl { get; set; } = string.Empty;
}
