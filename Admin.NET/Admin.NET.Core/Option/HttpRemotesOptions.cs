// Admin.NET 项目的版权、商标、专利和其他相关权利均受相应法律法规的保护。使用本项目应遵守相关法律法规和许可证的要求。
//
// 本项目主要遵循 MIT 许可证和 Apache 许可证（版本 2.0）进行分发和使用。许可证位于源代码树根目录中的 LICENSE-MIT 和 LICENSE-APACHE 文件。
//
// 不得利用本项目从事危害国家安全、扰乱社会秩序、侵犯他人合法权益等法律法规禁止的活动！任何基于本项目二次开发而产生的一切法律纠纷和责任，我们不承担任何责任！

namespace Admin.NET.Core;

/// <summary>
/// 远程请求配置
/// </summary>
public sealed class HttpRemotesOptions : IConfigurableOptions
{
    /// <summary>
    /// 代理配置
    /// </summary>
    public HttpProxyOption Proxy { get; set; }

    /// <summary>
    /// 获取Ip地址接口
    /// </summary>
    public HttpRemoteItem HttpBin { get; set; }

    /// <summary>
    /// 企业微信接口配置
    /// </summary>
    public HttpRemoteItem WorkWeixin { get; set; }
}

/// <summary>
/// 代理配置
/// </summary>
public class HttpProxyOption
{
    /// <summary>
    /// 是否加密
    /// </summary>
    public bool Encrypt { get; set; }

    /// <summary>
    /// 最大重试次数
    /// </summary>
    public string MaxRetries { get; set; }

    /// <summary>
    /// 代理服务器地址
    /// </summary>
    public string Address { get; set; }

    /// <summary>
    /// 代理服务器认证账号
    /// </summary>
    public string Account { get; set; }

    /// <summary>
    /// 代理服务器认证账号密码
    /// </summary>
    public string Password { get; set; }
}

/// <summary>
/// 远程请求配置项
/// </summary>
public sealed class HttpRemoteItem
{
    /// <summary>
    /// 是否启用日志
    /// </summary>
    public bool EnabledLog { get; set; }

    /// <summary>
    /// 是否启用代理
    /// </summary>
    public bool EnabledProxy { get; set; }

    /// <summary>
    /// 服务名称
    /// </summary>
    public string HttpName { get; set; }

    /// <summary>
    /// 服务地址
    /// </summary>
    public string BaseAddress { get; set; }

    /// <summary>
    /// 请求超时时间
    /// </summary>
    public int Timeout { get; set; }

    /// <summary>
    /// 是否自动处理Cookie
    /// </summary>
    public bool UseCookies { get; set; }

    /// <summary>
    /// 请求头
    /// </summary>
    public Dictionary<string, string> Headers { get; set; }
}