namespace KBSoftware.Services;

public class CommsLogger(LogLevel minLevel = LogLevel.Info) : ILogger
{
    private readonly Lock _lock = new();

    public void Log(LogLevel level, string message, Exception? ex = null)
    {
        if (level < minLevel) return;

        lock (_lock)
        {
            var originalColor = Console.ForegroundColor;
            Console.ForegroundColor = level switch
            {
                LogLevel.Trace => ConsoleColor.Gray,
                LogLevel.Debug => ConsoleColor.Cyan,
                LogLevel.Info  => ConsoleColor.Green,
                LogLevel.Warn  => ConsoleColor.Yellow,
                LogLevel.Error => ConsoleColor.Red,
                LogLevel.Fatal => ConsoleColor.Magenta,
                _ => ConsoleColor.White
            };

            Console.WriteLine(
                $"[{DateTime.Now:HH:mm:ss}] [{level}] {message} {ex?.Message}"
            );
            if (ex != null)
            {
                Console.WriteLine(ex.StackTrace);
            }

            Console.ForegroundColor = originalColor;
        }
    }
}

public interface ILogger
{
    void Log(LogLevel level, string message, Exception? ex = null);
    void Trace(string message) => Log(LogLevel.Trace, message);
    void Debug(string message) => Log(LogLevel.Debug, message);
    void Info(string message)  => Log(LogLevel.Info, message);
    void Warn(string message)  => Log(LogLevel.Warn, message);
    void Error(string message, Exception? ex = null) => Log(LogLevel.Error, message, ex);
    void Fatal(string message, Exception? ex = null) => Log(LogLevel.Fatal, message, ex);
}

public enum LogLevel
{
    Trace,
    Debug,
    Info,
    Warn,
    Error,
    Fatal
}