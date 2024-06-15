// Admin.NET 项目的版权、商标、专利和其他相关权利均受相应法律法规的保护。使用本项目应遵守相关法律法规和许可证的要求。
//
// 本项目主要遵循 MIT 许可证和 Apache 许可证（版本 2.0）进行分发和使用。许可证位于源代码树根目录中的 LICENSE-MIT 和 LICENSE-APACHE 文件。
//
// 不得利用本项目从事危害国家安全、扰乱社会秩序、侵犯他人合法权益等法律法规禁止的活动！任何基于本项目二次开发而产生的一切法律纠纷和责任，我们不承担任何责任！

namespace Admin.NET.Core;

/// <summary>
/// 系统角色接口资源表种子数据
/// </summary>
public class SysRoleApiSeedData : ISqlSugarEntitySeedData<SysRoleApi>
{
    /// <summary>
    /// 种子数据
    /// </summary>
    /// <returns></returns>
    public IEnumerable<SysRoleApi> HasData()
    {
        var index = 0;

        var sysRoleApis = new List<SysRoleApi>();
        foreach (var route in CommonConst.SysBaseRoutes)
        {
            var id = 1300000000101 + index * 4;

            // 本部门及以下数据
            sysRoleApis.Add(new SysRoleApi { Id = id + 1, RoleId = 1300000000102, Route = route });
            // 本部门数据
            sysRoleApis.Add(new SysRoleApi { Id = id + 2, RoleId = 1300000000103, Route = route });
            // 仅本人数据
            sysRoleApis.Add(new SysRoleApi { Id = id + 3, RoleId = 1300000000104, Route = route });
            // 自定义数据
            sysRoleApis.Add(new SysRoleApi { Id = id + 4, RoleId = 1300000000105, Route = route });

            index++;
        }

        return sysRoleApis;
    }
}