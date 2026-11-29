namespace Ragged.AiRacing.Core.Infrastructure.Messaging;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Ragged.AiRacing.Core.Messaging;

public static class MessagingStartup
{
    public static IServiceCollection AddCustomMessaging(this IServiceCollection services)
    {
        services.AddTransient<IQueueSender, QueueSender>(provider =>
        {
            var config = provider.GetRequiredService<IConfiguration>();
            return new QueueSender(config.GetConnectionString("AzureStorage")!);
        });

        return services;
    }
}