namespace Ragged.AiRacing.Tests.Infrastructure.MappingLibrary;

using System;
using AutoMapper;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Ragged.AiRacing.Api;
using Ragged.AiRacing.Api.Features.Example.v1.Models;
using Ragged.AiRacing.Core.Domain.Models;
using Ragged.AiRacing.Core.Infrastructure.MappingLibrary;
using Xunit;

public class MappingLibraryStartupTests
{
    [Fact]
    public void AddCustomMappingLibrary_RegistersMapperAndDiscoversApiProfiles()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddCustomMappingLibrary(typeof(Startup));

        using var serviceProvider = services.BuildServiceProvider();
        var mapper = serviceProvider.GetRequiredService<IMapper>();
        var exampleId = Guid.NewGuid();

        var result = mapper.Map<ExampleModel>(new Example { Id = exampleId, Name = "Example" });

        result.ExampleId.Should().Be(exampleId);
        result.Name.Should().Be("Example");
    }
}