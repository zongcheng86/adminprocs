// Admin.NET 项目的版权、商标、专利和其他相关权利均受相应法律法规的保护。使用本项目应遵守相关法律法规和许可证的要求。
//
// 本项目主要遵循 MIT 许可证和 Apache 许可证（版本 2.0）进行分发和使用。许可证位于源代码树根目录中的 LICENSE-MIT 和 LICENSE-APACHE 文件。
//
// 不得利用本项目从事危害国家安全、扰乱社会秩序、侵犯他人合法权益等法律法规禁止的活动！任何基于本项目二次开发而产生的一切法律纠纷和责任，我们不承担任何责任！

namespace Admin.NET.Core;

/// <summary>
/// 系统权限标识视图
/// </summary>
[SugarTable(null, "系统权限标识视图"), IgnoreTable]
public class VSysPermissions : ISqlSugarView
{
    /// <summary>
    /// 来自菜单标识
    /// </summary>
    [SugarColumn(ColumnDescription = "来自菜单标识")]
    public long MenuId { get; set; }

    /// <summary>
    /// 状态
    /// </summary>
    [SugarColumn(ColumnDescription = "状态")]
    public StatusEnum Status { get; set; }

    /// <summary>
    /// 权限标识
    /// </summary>
    [SugarColumn(ColumnDescription = "权限标识", IsPrimaryKey = true)]
    public string Permission { get; set; }

    /// <summary>
    /// 视图语句
    /// </summary>
    public string GetQueryableSqlString(SqlSugarScopeProvider db)
    {
        return db.Union(
            db.Queryable<SysMenu>()
            .Where(u => u.Type == MenuTypeEnum.Btn && u.Status == StatusEnum.Enable && !string.IsNullOrWhiteSpace(u.Permission))
            .Select(u => new VSysPermissions
            {
                MenuId = u.Id,
                Status = u.Status,
                Permission = u.Permission
            }),
            db.Queryable<SysApiInfo>()
                .Where(u => !string.IsNullOrWhiteSpace(u.Route) && SqlFunc.Subqueryable<SysMenu>().Where(z => z.Permission == u.Route).NotAny())
                .Select(u => new VSysPermissions
                {
                    MenuId = 0,
                    Status = StatusEnum.Enable,
                    Permission = u.Route,
                }).Distinct())
            .OrderBy(u => u.Permission)
            .ToMappedSqlString();
    }
}