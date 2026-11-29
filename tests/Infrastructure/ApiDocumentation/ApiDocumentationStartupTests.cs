namespace Ragged.AiRacing.Tests.Infrastructure.ApiDocumentation;

using System;
using System.Linq;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;
using FluentAssertions;
using Ragged.AiRacing.Tests.Plumbing;
using Xunit;
using Xunit.Abstractions;

public class ApiDocumentationStartupTests(ITestOutputHelper testOutputHelper)
    : ApiFactory(testOutputHelper)
{
    [Fact]
    public async Task ScalarReference_IsServedAtRoot()
    {
        using var response = await Server.CreateClient().GetAsync("/");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.Content.Headers.ContentType?.MediaType.Should().Be("text/html");
        var html = await response.Content.ReadAsStringAsync();
        html.Should().Contain("scalar");
        html.Should().Contain("openapi/v1.json");
    }

    [Fact]
    public async Task OpenApiDocument_ContainsControllerPathsAndBearerSecurity()
    {
        using var response = await Server.CreateClient().GetAsync("/openapi/v1.json");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var root = document.RootElement;
        var paths = root.GetProperty("paths");

        paths.EnumerateObject()
            .Any(path => path.Name.Equals("/v1/examples", StringComparison.OrdinalIgnoreCase))
            .Should()
            .BeTrue();

        var securityScheme = root.GetProperty("components")
            .GetProperty("securitySchemes")
            .GetProperty("Bearer");
        securityScheme.GetProperty("type").GetString().Should().Be("http");
        securityScheme.GetProperty("scheme").GetString().Should().Be("bearer");

        root.GetProperty("security")[0].TryGetProperty("Bearer", out _).Should().BeTrue();
    }
}

public class ApiDocumentationProductionTests(ITestOutputHelper testOutputHelper)
    : ApiFactory(testOutputHelper)
{
    protected override string EnvironmentName => "Production";

    [Theory]
    [InlineData("/")]
    [InlineData("/openapi/v1.json")]
    public async Task DocumentationEndpoints_AreNotAvailable(string path)
    {
        using var response = await Server.CreateClient().GetAsync(path);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}