namespace Ragged.AiRacing.Core.Domain.Commands.Example;

using System;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Ragged.AiRacing.Core.Domain.Models;
using Ragged.AiRacing.Core.Infrastructure.Database;
using Ragged.AiRacing.Core.Infrastructure.Mediator;

public static class UpdateExample
{
    public class Command : ICommand<Example>
    {
        public Guid ExampleId { get; set; }
        public string? Name { get; set; }
    }
    
    public class Validator : AbstractValidator<Command>
    {
        public Validator()
        {
            RuleFor(x => x.Name).NotEmpty();
        }
    }

    public class Handler(DataContext context) : ICommandHandler<Command, Example>
    { 
        public async Task<Result<Example>> Handle(Command command, CancellationToken cancellationToken)
        {
            var example = await context.Examples.SingleOrDefaultAsync(x => x.Id == command.ExampleId, cancellationToken);
            if (example is null)
            {
                return Result.NotFound();
            }

            example.Name = command.Name;
            
            return Result<Example>.Success(example);
        }
    }
}
