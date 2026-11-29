namespace Ragged.AiRacing.Db;

public interface IDbUpdater
{
    Task<int> PerformUpdate();
}