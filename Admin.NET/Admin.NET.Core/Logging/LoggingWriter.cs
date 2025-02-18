// Admin.NET 项目的版权、商标、专利和其他相关权利均受相应法律法规的保护。使用本项目应遵守相关法律法规和许可证的要求。
//
// 本项目主要遵循 MIT 许可证和 Apache 许可证（版本 2.0）进行分发和使用。许可证位于源代码树根目录中的 LICENSE-MIT 和 LICENSE-APACHE 文件。
//
// 不得利用本项目从事危害国家安全、扰乱社会秩序、侵犯他人合法权益等法律法规禁止的活动！任何基于本项目二次开发而产生的一切法律纠纷和责任，我们不承担任何责任！

namespace Admin.NET.Core.Service;

/// <summary>
/// 系统日志写入器
/// </summary>
public static class LoggingWriter
{
    private static readonly ILogger _logger = Log.CreateLoggerFactory().CreateLogger(CommonConst.SysLogCategoryName);

    /// <summary>
    /// 记录系统消息日志
    /// </summary>
    /// <param name="message"></param>
    public static void LogInformation(string message)
    {
        var originColor = Console.ForegroundColor;
        Console.ForegroundColor = ConsoleColor.Green;

        Console.WriteLine(message);
        _logger.LogInformation(message);

        Console.ForegroundColor = originColor;
    }

    /// <summary>
    /// 记录系统警告日志
    /// </summary>
    /// <param name="message"></param>
    public static void LogWarning(string message)
    {
        var originColor = Console.ForegroundColor;
        Console.ForegroundColor = ConsoleColor.Yellow;

        Console.WriteLine(message);
        _logger.LogWarning(message);

        Console.ForegroundColor = originColor;
    }

    /// <summary>
    /// 记录系统错误日志
    /// </summary>
    /// <param name="message"></param>
    public static void LogError(string message)
    {
        var originColor = Console.ForegroundColor;
        Console.ForegroundColor = ConsoleColor.Red;

        Console.WriteLine(message);
        _logger.LogWarning(message);

        Console.ForegroundColor = originColor;
    }
}