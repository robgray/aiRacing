namespace Ragged.AiRacing.Db;

using DbUp.Engine;

public interface IDbUpgradeEngineFactory
{
    UpgradeEngine Get();
}
