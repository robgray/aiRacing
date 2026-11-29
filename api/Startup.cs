namespace Ragged.AiRacing.Api;

using System;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Ragged.AiRacing.Api.Infrastructure.ApiDocumentation;
using Ragged.AiRacing.Api.Infrastructure.Auth;
using Ragged.AiRacing.Api.Infrastructure.Controllers;
using Ragged.AiRacing.Api.Infrastructure.Cors;
using Ragged.AiRacing.Api.Infrastructure.Hangfire;
using Ragged.AiRacing.Api.Infrastructure.HealthChecks;
using Ragged.AiRacing.Api.Infrastructure.Options;
using Ragged.AiRacing.Api.Infrastructure.User;
using Ragged.AiRacing.Api.Infrastructure.Validation;
using Ragged.AiRacing.Core.Infrastructure.Caching;
using Ragged.AiRacing.Core.Infrastructure.Database;
using Ragged.AiRacing.Core.Infrastructure.KeyVault;
using Ragged.AiRacing.Core.Infrastructure.MappingLibrary;
using Ragged.AiRacing.Core.Infrastructure.Mediator;
using Ragged.AiRacing.Core.Infrastructure.Messaging;
using Ragged.AiRacing.Core.Infrastructure.Storage;
using Serilog;

public class Startup
{
    public Startup(IConfiguration configuration, IWebHostEnvironment env)
    {
        Configuration = configuration;
        Env = env;
    }

    public IConfiguration Configuration { get; }

    public IWebHostEnvironment Env { get; }


    private IOptionsProvider OptionsProvider { get; set; } =
        Infrastructure.Options.OptionsProvider.Empty;


    public void ConfigureServices(IServiceCollection services)
    {
        OptionsProvider = services.AddCustomOptions(Configuration);
        var applicationInsightsOptions = OptionsProvider.GetOptions<ApplicationInsightsOptions>();

        services.AddSingleton(TimeProvider.System);

        services.AddLogging();

        if (!string.IsNullOrEmpty(applicationInsightsOptions.ConnectionString))
        {
            services.AddApplicationInsightsTelemetry();
        }

        services.AddCustomCors(Configuration);

        services.AddCustomControllers();

        services.AddCustomValidation();

        services.AddCustomOpenApi();

        services.AddCustomAuth();

        services.AddHealthChecks();

        services.AddCustomMediator();

        services.AddCustomMappingLibrary(typeof(Startup));

        services.AddCustomMessaging();

        services.AddCustomAzureStorage();

        services.AddCustomKeyVault();

        services.AddCustomHangfire(Configuration);

        services.AddCustomUsers();

        services.AddCustomCaching();

        services.AddCustomDataContext(OptionsProvider.GetOptions<ConnectionStringsOptions>());
    }

    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        var authenticationOptions = OptionsProvider.GetOptions<AuthenticationOptions>();

        app.UseSerilogRequestLogging();

        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }

        app.UseRouting();

        app.UseCustomHealthChecks();

        app.ConfigureCustomCors();

        app.UseHttpsRedirection();


        app.ConfigureCustomAuth();

        app.UseCustomHangfire(env, authenticationOptions);

        app.UseEndpoints(endpoints =>
        {
            if (env.IsDevelopment())
            {
                endpoints.MapCustomApiDocumentation();
            }

            endpoints.MapControllers();
        });
    }
}