namespace KBSoftware.Services;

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
