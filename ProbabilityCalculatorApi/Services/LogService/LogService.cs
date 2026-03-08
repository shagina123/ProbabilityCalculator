using System.Text;
using Microsoft.Extensions.Configuration;

public class LogService : ILogService
{
    private readonly string _filePath;

    public LogService(IConfiguration configuration)
    {
        _filePath = configuration["LogSettings:LogFilePath"] + "probabilitylog.txt";
    }

    public void LogProbability(decimal first, decimal second, string type, decimal result)
    {
        var logLine = new StringBuilder();

        logLine.AppendLine(
            $"[{DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}] " +
            $"Type: {type}, " +
            $"FirstProbability: {first}, " +
        $"SecondProbability: {second}, " +
            $"Result: {result}" + _filePath
        );

        File.AppendAllText(_filePath, logLine.ToString());
    }
}