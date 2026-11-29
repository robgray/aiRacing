namespace Ragged.AiRacing.Core.Infrastructure.MappingLibrary;

using System;
using System.Linq;
using Microsoft.Extensions.DependencyInjection;
using Ragged.AiRacing.Core.Domain.Models;

public static class MappingLibraryStartup
{
    public static IServiceCollection AddCustomMappingLibrary(this IServiceCollection services, params Type[] types)
    {
        services.AddAutoMapper(_ => { }, types.Concat(new[] { typeof(Example) }).ToArray());
        
        return services;
    }
}