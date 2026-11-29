// ReSharper disable TemplateIsNotCompileTimeConstantProblem
namespace Ragged.AiRacing.Db;

using DbUp.Engine.Output;
using Serilog;

public class SerilogUpgradeLog : IUpgradeLog
{
    private readonly ILogger _logger;

    public SerilogUpgradeLog(ILogger logger)
    {
        _logger = logger;
    }

    public void WriteInformation(string format, params object[] args) => _logger.Information(format, args);

    public void WriteError(string format, params object[] args) => _logger.Error(format, args);

    public void WriteWarning(string format, params object[] args) => _logger.Warning(format, args);
    public void LogTrace(string format, params object[] args)
    {
        throw new NotImplementedException();
    }

    public void LogDebug(string format, params object[] args)
    {
        throw new NotImplementedException();
    }

    public void LogInformation(string format, params object[] args)
    {
        throw new NotImplementedException();
    }

    public void LogWarning(string format, params object[] args)
    {
        throw new NotImplementedException();
    }

    public void LogError(string format, params object[] args)
    {
        throw new NotImplementedException();
    }

    public void LogError(Exception ex, string format, params object[] args)
    {
        throw new NotImplementedException();
    }
}