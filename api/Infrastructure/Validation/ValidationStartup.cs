namespace Ragged.AiRacing.Api.Infrastructure.Validation;

using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Ragged.AiRacing.Core.Domain.Commands.Example;

public static class ValidationStartup
{
    public static IServiceCollection AddCustomValidation(this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining<CreateExample.Validator>();

        return services;
    }
}