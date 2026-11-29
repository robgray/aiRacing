namespace Ragged.AiRacing.Api.Infrastructure.Options;

public class ApplicationInsightsOptions
{
    public const string Key = "ApplicationInsights";
    
    public string ConnectionString { get; set; }
}