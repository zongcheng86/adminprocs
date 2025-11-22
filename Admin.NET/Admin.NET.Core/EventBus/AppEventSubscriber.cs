// Admin.NET 项目的版权、商标、专利和其他相关权利均受相应法律法规的保护。使用本项目应遵守相关法律法规和许可证的要求。
//
// 本项目主要遵循 MIT 许可证和 Apache 许可证（版本 2.0）进行分发和使用。许可证位于源代码树根目录中的 LICENSE-MIT 和 LICENSE-APACHE 文件。
//
// 不得利用本项目从事危害国家安全、扰乱社会秩序、侵犯他人合法权益等法律法规禁止的活动！任何基于本项目二次开发而产生的一切法律纠纷和责任，我们不承担任何责任！

namespace Admin.NET.Core;

/// <summary>
/// 事件订阅
/// </summary>
public class AppEventSubscriber : IEventSubscriber, ISingleton, IDisposable
{
    private readonly IServiceScope _serviceScope;
    private readonly WechatOptions _wechatOptions;
    private readonly IHttpRemoteService _httpRemoteService;

    public AppEventSubscriber(IServiceScopeFactory scopeFactory, IOptions<WechatOptions> wechatOptions, IHttpRemoteService httpRemoteService)
    {
        _serviceScope = scopeFactory.CreateScope();
        _wechatOptions = wechatOptions.Value;
        _httpRemoteService = httpRemoteService;
    }

    /// <summary>
    /// 增加Http日志
    /// </summary>
    /// <param name="context"></param>
    /// <returns></returns>
    [EventSubscribe(nameof(CreateHttpLog))]
    public async Task CreateHttpLog(EventHandlerExecutingContext context)
    {
        var db = SqlSugarSetup.ITenant.IsAnyConnection(SqlSugarConst.LogConfigId)
            ? SqlSugarSetup.ITenant.GetConnectionScope(SqlSugarConst.LogConfigId)
            : SqlSugarSetup.ITenant.GetConnectionScope(SqlSugarConst.MainConfigId);
        await db.CopyNew().Insertable(context.GetPayload<SysLogHttp>()).ExecuteCommandAsync();
    }

    /// <summary>
    /// 增加异常日志
    /// </summary>
    /// <param name="context"></param>
    /// <returns></returns>
    [EventSubscribe(CommonConst.AddExLog)]
    public async Task CreateExLog(EventHandlerExecutingContext context)
    {
        var db = SqlSugarSetup.ITenant.IsAnyConnection(SqlSugarConst.LogConfigId)
            ? SqlSugarSetup.ITenant.GetConnectionScope(SqlSugarConst.LogConfigId)
            : SqlSugarSetup.ITenant.GetConnectionScope(SqlSugarConst.MainConfigId);
        await db.CopyNew().Insertable(context.GetPayload<SysLogEx>()).ExecuteCommandAsync();
    }

    /// <summary>
    /// 增加消息日志
    /// </summary>
    /// <param name="context"></param>
    /// <returns></returns>
    [EventSubscribe(CommonConst.AddMsgLog)]
    public async Task CreateMsgLog(EventHandlerExecutingContext context)
    {
        var db = SqlSugarSetup.ITenant.IsAnyConnection(SqlSugarConst.LogConfigId)
            ? SqlSugarSetup.ITenant.GetConnectionScope(SqlSugarConst.LogConfigId)
            : SqlSugarSetup.ITenant.GetConnectionScope(SqlSugarConst.MainConfigId);
        await db.CopyNew().Insertable(context.GetPayload<SysLogMsg>()).ExecuteCommandAsync();
    }

    /// <summary>
    /// 发送异常邮件
    /// </summary>
    /// <param name="context"></param>
    /// <returns></returns>
    [EventSubscribe(CommonConst.SendErrorMail)]
    public async Task SendOrderErrorMail(EventHandlerExecutingContext context)
    {
        //var mailTempPath = Path.Combine(App.WebHostEnvironment.WebRootPath, "Temp", "ErrorMail.tp");
        //var mailTemp = File.ReadAllText(mailTempPath);
        //var mail = await _serviceScope.ServiceProvider.GetRequiredService<IViewEngine>().RunCompileFromCachedAsync(mailTemp, );

        var _sysConfigService = _serviceScope.ServiceProvider.GetRequiredService<SysConfigService>();
        if (!await _sysConfigService.GetConfigValueByCode<bool>(ConfigConst.SysErrorMail)) return;

        var webTitle = await _sysConfigService.GetConfigValueByCode<string>(ConfigConst.SysWebTitle);
        var title = $"{webTitle} 系统异常";
        await _serviceScope.ServiceProvider.GetRequiredService<SysEmailService>().SendEmail(JSON.Serialize(SerializableException.FromException(context.GetPayload<Exception>())), title);
    }

    /// <summary>
    /// 发送异常消息给企业微信
    /// </summary>
    /// <param name="context"></param>
    /// <returns></returns>
    [EventSubscribe(nameof(CommonConst.SendErrorWeCom))]
    public async Task SendErrorWechat(EventHandlerExecutingContext context)
    {
        if (_wechatOptions.WeComWebhookKeyList == null || _wechatOptions.WeComWebhookKeyList.Count == 0) return;

        var exception = context.GetPayload<Exception>();
        if (exception == null) return;

        var sysConfigService = _serviceScope.ServiceProvider.GetRequiredService<SysConfigService>();
        if (!await sysConfigService.GetConfigValueByCode<bool>(ConfigConst.SysErrorWeCom)) return;

        var content = $"### 系统异常\n" +
                      $"异常来源：{exception.Source}\n" +
                      $"异常类型：{exception.GetType().Name}\n" +
                      $"异常时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss}\n" +
                      $"异常位置：{exception.TargetSite}\n" +
                      $"异常消息：{exception.Message}\n" +
                      $"异常堆栈：{exception.StackTrace.Truncate(256).Trim()}";

        // 推送到企业微信群
        foreach (var key in _wechatOptions.WeComWebhookKeyList)
        {
            var resp = await _httpRemoteService.PostAsync($"https://qyapi.weixin.qq.com/cgi-bin/webhook/send?key={key}", builder =>
            builder.SetContent(new StringContent(new
            {
                msgtype = "markdown",
                markdown = new { content },
                mentioned_list = new List<string> { "@all" },
            }.ToJson(), Encoding.UTF8, "application/json")));
            var text = await resp.GetResponseBodyPlaintext();
            Console.WriteLine(text);
        }
    }

    /// <summary>
    /// 释放服务作用域
    /// </summary>
    public void Dispose()
    {
        _serviceScope.Dispose();
    }
}