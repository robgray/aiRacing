namespace Ragged.AiRacing.Api.Infrastructure.User;

using Ragged.AiRacing.Core.Infrastructure.User;

public class SystemContext : IUserContext
{
    public string Name => "System";
    public string Id => "System";
    
    public void Reset()
    {
    }
}
