namespace Ragged.AiRacing.Api.Features.Example.v1.Models;

using Ragged.AiRacing.Api.Features.Shared.Models;

public class ListExamplesRequest : PagedRequest
{
    public string? SearchText { get; set; }
}