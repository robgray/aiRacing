namespace Ragged.AiRacing.Core.Domain.Commands.Example;

using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Ragged.AiRacing.Core.Infrastructure.Database;
using Ragged.AiRacing.Core.Infrastructure.Mediator;

public static class DeleteExample
{
    public class Command : IAsyncCommand
    {
        public Guid ExampleId { get; set; }
    }
    
    public class Handler(DataContext context) : IAsyncCommandHandler<Command>
    {
        public async Task<Result> Handle(Command command, CancellationToken cancellationToken)
        {
            var example = await context.Examples.SingleOrDefaultAsync(x => x.Id == command.ExampleId, cancellationToken);
            if (example is not null)
            {
                context.Examples.Remove(example);
                await context.SaveChangesAsync(cancellationToken);
            }
                
            return Result.NoContent();
        }
    }
}

