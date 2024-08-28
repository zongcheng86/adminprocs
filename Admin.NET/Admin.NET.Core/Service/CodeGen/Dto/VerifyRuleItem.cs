namespace Admin.NET.Core.Service;

/// <summary>
/// 验证规则选项
/// </summary>
public class VerifyRuleItem
{
    /// <summary>
    /// 编码
    /// </summary>
    public long Key { get; set; }

    /// <summary>
    /// 验证类型
    /// </summary>
    public string Type { get; set; }

    /// <summary>
    /// 验证错误消息
    /// </summary>
    public string Message { get; set; }

    /// <summary>
    /// 最小值
    /// </summary>
    public string Min { get; set; }

    /// <summary>
    /// 最大值
    /// </summary>
    public string Max { get; set; }

    /// <summary>
    /// 正则表达式
    /// </summary>
    public string Pattern { get; set; }

    /// <summary>
    /// 数据类型(搭配正则)
    /// </summary>
    public string DataType { get; set; }
}