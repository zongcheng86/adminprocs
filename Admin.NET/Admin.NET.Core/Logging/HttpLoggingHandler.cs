////////////////////////////////////////////////////////////////////
// 作者：Ir0nMax
// 时间：2025/03/05
// 邮箱：ir0nmax@wogof.com
////////////////////////////////////////////////////////////////////

using System.Net.Http.Headers;

namespace Admin.NET.Core;

/// <summary>
/// http日志处理
/// </summary>
public class HttpLoggingHandler : DelegatingHandler, ITransient
{
    private static readonly string HttpNameKey = CommonConst.HttpRemoteHeaderKeyPrefix + "NAME__";
    private static readonly string ApiDescKey = CommonConst.HttpRemoteHeaderKeyPrefix + "API_DESC__";
    private static readonly string IgnoreLogKey = CommonConst.HttpRemoteHeaderKeyPrefix + "IGNORE_LOG__";

    private readonly Dictionary<string, bool> _enabledLogMap;
    private readonly SysConfigService _sysConfigService;
    private readonly IEventPublisher _eventPublisher;

    public HttpLoggingHandler(IEventPublisher eventPublisher, SysConfigService sysConfigService, IOptions<HttpRemotesOptions> options)
    {
        _eventPublisher = eventPublisher;
        HttpRemotesOptions httpRemotesOptions = options.Value;
        _sysConfigService = sysConfigService;
        _enabledLogMap = typeof(HttpRemotesOptions).GetProperties()
            .Where(u => u.PropertyType == typeof(HttpRemoteItem))
            .ToDictionary(u => u.GetValue(httpRemotesOptions) is HttpRemoteItem opt ? opt.HttpName : "",
                u => u.GetValue(httpRemotesOptions) is HttpRemoteItem { EnabledLog: true });
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        // 判断全局Http日志开关
        var enabledLog = await _sysConfigService.GetConfigValueByCode<bool>(ConfigConst.SysLogHttp);
        if (!enabledLog) return await base.SendAsync(request, cancellationToken);

        // 判断当前配置日志开关
        var attrInfo = GetRemoteApiAttrAndRemove(request.Headers);
        if (!string.IsNullOrWhiteSpace(attrInfo.HttpName)) enabledLog = _enabledLogMap.GetOrDefault(attrInfo.HttpName);
        if (!enabledLog || attrInfo.IgnoreLog) return await base.SendAsync(request, cancellationToken);

        var stopWatch = Stopwatch.StartNew();
        var sysLogHttp = new SysLogHttp
        {
            HttpApiDesc = attrInfo.ApiDesc,
            HttpClientName = attrInfo.HttpName,
            HttpMethod = request.Method.Method,
            RequestUrl = request.RequestUri?.ToString(),
            RequestHeaders = request.Headers.ToDictionary(u => u.Key, u => u.Value.Join(";")).ToJson()
        };
        if (request.Content != null) sysLogHttp.RequestBody = await request.Content.ReadAsStringAsync(cancellationToken);

        sysLogHttp.StartTime = DateTime.Now;
        try
        {
            var response = await base.SendAsync(request, cancellationToken);
            stopWatch.Stop();
            sysLogHttp.EndTime = DateTime.Now;
            sysLogHttp.StatusCode = response.StatusCode;
            sysLogHttp.ResponseHeaders = response.Headers.ToDictionary(u => u.Key, u => u.Value.Join(";")).ToJson();
            sysLogHttp.IsSuccessStatusCode = response.IsSuccessStatusCode ? YesNoEnum.Y : YesNoEnum.N;
            sysLogHttp.ResponseBody = await response.Content.ReadAsStringAsync(cancellationToken);
            return response;
        }
        catch (Exception ex)
        {
            stopWatch.Stop();
            sysLogHttp.EndTime = DateTime.Now;
            sysLogHttp.IsSuccessStatusCode = YesNoEnum.N;
            sysLogHttp.Exception = JSON.Serialize(SerializableException.FromException(ex));
            throw;
        }
        finally
        {
            sysLogHttp.Elapsed = stopWatch.ElapsedMilliseconds;
            await _eventPublisher.PublishAsync(nameof(AppEventSubscriber.CreateHttpLog), sysLogHttp, cancellationToken);
        }
    }

    /// <summary>
    /// 获取接口描述相关属性
    /// </summary>
    /// <param name="headers"></param>
    /// <returns></returns>
    private static HttpRemoteApiAttrDto GetRemoteApiAttrAndRemove(HttpRequestHeaders headers)
    {
        var result = new HttpRemoteApiAttrDto
        {
            HttpName = headers?.FirstOrDefault(u => u.Key == HttpNameKey).Value?.ToString(),
            ApiDesc = headers?.FirstOrDefault(u => u.Key == ApiDescKey).Value?.ToString(),
            IgnoreLog = headers?.FirstOrDefault(u => u.Key == IgnoreLogKey).Value?.ToBoolean() ?? false,
        };
        RemoveRemoteApiAttr(headers);
        return result;
    }

    /// <summary>
    /// 移除接口描述相关属性
    /// </summary>
    /// <param name="headers"></param>
    /// <returns></returns>
    private static void RemoveRemoteApiAttr(HttpRequestHeaders headers)
    {
        if (headers == null) return;
        foreach (var kv in headers.Where(kv => kv.Key.StartsWith(CommonConst.HttpRemoteHeaderKeyPrefix))) headers.Remove(kv.Key);
    }

    /// <summary>
    /// 设置接口描述相关属性
    /// </summary>
    /// <param name="builder"></param>
    /// <param name="httpName"></param>
    /// <param name="attr"></param>
    /// <returns></returns>
    public static HttpRequestBuilder SetRemoteApiAttr(HttpRequestBuilder builder, string httpName, HttpRemoteApiAttribute attr)
    {
        builder.WithHeader(IgnoreLogKey, attr.IgnoreLog, replace:true);
        builder.WithHeader(HttpNameKey, attr.Desc, replace:true);
        builder.SetHttpClientName(httpName);
        return builder;
    }
}

/// <summary>
/// 远程请求相关属性
/// </summary>
public class HttpRemoteApiAttrDto
{
    /// <summary>
    /// 客户端名称
    /// </summary>
    public string HttpName { get; set; }

    /// <summary>
    /// 接口描述
    /// </summary>
    public string ApiDesc { get; set; }

    /// <summary>
    /// 是否忽略日志
    /// </summary>
    public bool IgnoreLog { get; set; }
}