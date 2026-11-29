namespace Ragged.AiRacing.Api.Infrastructure.Mediator;

using System;
using System.Threading.Tasks;
using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Ragged.AiRacing.Core.Extensions;
using Ragged.AiRacing.Core.Infrastructure.Mediator;

public class MediatorController(ISender sender, IMapper mapper) : ControllerBase
{
    protected async Task<ActionResult<TMappedResult>> ExecuteQuery<TQuery, TData, TMappedResult>(params object[]? models) 
        where TQuery : IQuery<TData>, new()
        where TData : class, new()
    {
        return await ExecuteMediatorRequest<TQuery, TData, TMappedResult>(models);
    }
    
    protected async Task<ActionResult> ExecuteAsyncCommand<TCommand>(params object[]? models)
        where TCommand: IAsyncCommand, new()
    {
        var command = models is not null ? MapperExtensions.Map<TCommand>(mapper, models) : new TCommand();
        var result = (Result)await sender.Send(command);
        return result.ToActionResult(this);
    }
    
    protected async Task<ActionResult<TMappedResult>> ExecuteCommand<TCommand, TData, TMappedResult>(params object[]? models) 
        where TCommand : ICommand<TData>, new()
        where TData : new()
    {
        return await ExecuteMediatorRequest<TCommand, TData, TMappedResult>(models);
    }

    private async Task<ActionResult<TMappedResult>> ExecuteMediatorRequest<TRequest, TData, TMappedResult>(params object[]? models) 
        where TRequest : IRequest<Result<TData>>, new()
        where TData : new()
    {
        var command = models is not null && models.Length != 0 ? MapperExtensions.Map<TRequest>(mapper, models) : new TRequest();
        var response = await sender.Send(command);
        
        if (response is not Result<TData> result) throw new InvalidOperationException("Return type must be of type Result");
        
        return result.ToActionResult<TMappedResult, TData>(mapper, this);
    }
}