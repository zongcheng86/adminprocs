// Admin.NET 项目的版权、商标、专利和其他相关权利均受相应法律法规的保护。使用本项目应遵守相关法律法规和许可证的要求。
//
// 本项目主要遵循 MIT 许可证和 Apache 许可证（版本 2.0）进行分发和使用。许可证位于源代码树根目录中的 LICENSE-MIT 和 LICENSE-APACHE 文件。
//
// 不得利用本项目从事危害国家安全、扰乱社会秩序、侵犯他人合法权益等法律法规禁止的活动！任何基于本项目二次开发而产生的一切法律纠纷和责任，我们不承担任何责任！

namespace Admin.NET.Core;

/// <summary>
/// 身份证号码合规性校验特性
/// </summary>
[SuppressSniffer]
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
public class IdCardNoAttribute : ValidationAttribute
{
    /// <summary>
    /// 是否允许空字符串
    /// </summary>
    [Obsolete("参数已废弃，逻辑已删除，请使用[Required]特性校验必填")]
    public bool AllowEmptyStrings { get; set; } = false;

    /// <summary>
    /// 允许空值，有值才验证，默认 false
    /// </summary>
    [Obsolete("参数已废弃，逻辑已删除，请使用[Required]特性校验必填")]
    public bool AllowNullValue { get; set; } = false;

    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        // 判断是否允许空值
        if (IsEmpty(value)) return ValidationResult.Success;
        string idCardNo = value?.ToString();

        if (!IdCardHelper.CheckIdCard(idCardNo))
            return new ValidationResult($"身份证号格式不正确");

        return ValidationResult.Success;
    }

    /// <summary>
    /// 判断值是否为空（null、空字符串、空集合）
    /// </summary>
    private static bool IsEmpty(object? value)
    {
        return value switch
        {
            null => true,
            string s => string.IsNullOrWhiteSpace(s),
            IList list => list.Count == 0,
            _ => false
        };
    }
}