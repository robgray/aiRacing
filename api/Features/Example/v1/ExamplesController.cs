namespace Ragged.AiRacing.Api.Features.Example.v1;

using System;
using System.Threading.Tasks;
using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Ragged.AiRacing.Api.Features.Example.v1.Models;
using Ragged.AiRacing.Api.Infrastructure.Mediator;
using Ragged.AiRacing.Core.Domain.Commands.Example;
using Ragged.AiRacing.Core.Domain.Models;
using Ragged.AiRacing.Core.Domain.Queries.Example;
using Ragged.AiRacing.Core.Domain.Queries.Shared;

[ApiController]
[Route("v1/[controller]")]
public class ExamplesController(ISender sender, IMapper mapper) : MediatorController(sender, mapper)
{
    [HttpGet("{exampleId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<ExampleModel>> Get([FromRoute] Guid exampleId)
    {
        return await ExecuteQuery<GetExampleById.Query, Example, ExampleModel>(exampleId);
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResults<ExampleModel>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResults<ExampleModel>>> List([FromQuery] ListExamplesRequest request)
    {
        return await ExecuteQuery<ListExamples.Query, PagedResults<Example>, PagedResults<ExampleModel>>(request);
    }

    [HttpPost]
    [ProducesResponseType(typeof(ExampleModel), StatusCodes.Status200OK)]
    public async Task<ActionResult<ExampleModel>> Create([FromBody] CreateExampleRequest request)
    {
        return await ExecuteCommand<CreateExample.Command, Example, ExampleModel>(request);
    }

    [HttpPut("{exampleId}")]
    [ProducesResponseType(typeof(ExampleModel), StatusCodes.Status200OK)]
    public async Task<ActionResult<ExampleModel>> Update(Guid exampleId, UpdateExampleRequest request)
    {
        return await ExecuteCommand<UpdateExample.Command, Example, ExampleModel>(exampleId, request);
    }

    [HttpDelete("{exampleId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult> Delete(Guid exampleId)
    {
        return await ExecuteAsyncCommand<DeleteExample.Command>(exampleId);
    }
}