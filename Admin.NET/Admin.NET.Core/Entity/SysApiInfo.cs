// Admin.NET 项目的版权、商标、专利和其他相关权利均受相应法律法规的保护。使用本项目应遵守相关法律法规和许可证的要求。
//
// 本项目主要遵循 MIT 许可证和 Apache 许可证（版本 2.0）进行分发和使用。许可证位于源代码树根目录中的 LICENSE-MIT 和 LICENSE-APACHE 文件。
//
// 不得利用本项目从事危害国家安全、扰乱社会秩序、侵犯他人合法权益等法律法规禁止的活动！任何基于本项目二次开发而产生的一切法律纠纷和责任，我们不承担任何责任！

namespace Admin.NET.Core;

/// <summary>
/// 系统接口信息表
/// </summary>
[SysTable]
[SugarTable(null, "系统接口信息表")]
public partial class SysApiInfo : EntityBaseId
{
    /// <summary>
    /// 组名
    /// </summary>
    [SugarColumn(ColumnDescription = "组名", Length = 64)]
    public string? GroupName { get; set; }

    /// <summary>
    /// 路由名
    /// </summary>
    [SugarColumn(ColumnDescription = "路由名", Length = 64)]
    public string? Name { get; set; }

    /// <summary>
    /// 描述
    /// </summary>
    [SugarColumn(ColumnDescription = "描述", Length = 64)]
    public string? Desc { get; set; }

    /// <summary>
    /// 路由
    /// </summary>
    [SugarColumn(ColumnDescription = "路由", Length = 64)]
    public string Route { get; set; }

    /// <summary>
    /// 控制器名称
    /// </summary>
    [SugarColumn(ColumnDescription = "控制器名称", Length = 64)]
    public string Action { get; set; }

    /// <summary>
    /// 请求方式
    /// </summary>
    [SugarColumn(ColumnDescription = "请求方式", Length = 16)]
    public string HttpMethod { get; set; }

    /// <summary>
    /// 是否移动端接口
    /// </summary>
    [SugarColumn(ColumnDescription = "是否移动端接口")]
    public bool IsAppApi { get; set; }

    /// <summary>
    /// 排序
    /// </summary>
    [SugarColumn(ColumnDescription = "排序")]
    public int Order { get; set; } = 100;
}