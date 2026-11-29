namespace Ragged.AiRacing.Api.Infrastructure.Controllers;

using System.Text.Json.Serialization;
using Microsoft.Extensions.DependencyInjection;

public static class ControllerStartup
{
    public static IServiceCollection AddCustomControllers(this IServiceCollection services)
    {
        services
            .AddControllers()
            .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

        return services;
    }
}