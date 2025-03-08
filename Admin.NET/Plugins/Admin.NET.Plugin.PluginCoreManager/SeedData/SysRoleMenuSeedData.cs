// 麻省理工学院许可证
//
// 版权所有 (c) 2021-2023 zuohuaijun，大名科技（天津）有限公司  联系电话/微信：18020030720  QQ：515096995
//
// 特此免费授予获得本软件的任何人以处理本软件的权利，但须遵守以下条件：在所有副本或重要部分的软件中必须包括上述版权声明和本许可声明。
//
// 软件按“原样”提供，不提供任何形式的明示或暗示的保证，包括但不限于对适销性、适用性和非侵权的保证。
// 在任何情况下，作者或版权持有人均不对任何索赔、损害或其他责任负责，无论是因合同、侵权或其他方式引起的，与软件或其使用或其他交易有关。

namespace Admin.NET.Core;

/// <summary>
/// 系统角色菜单表种子数据
/// </summary>
[IncreSeed]
public class SysRoleMenu_PluginCore_SeedData : ISqlSugarEntitySeedData<SysRoleMenu>
{
    /// <summary>
    /// 种子数据
    /// </summary>
    /// <returns></returns>
    public IEnumerable<SysRoleMenu> HasData()
    {
        return new[]
        {
           
            // 应用插件
     
            new SysRoleMenu{ Id=1300000000831, RoleId=1300000000101, MenuId=1310000000802 },
            new SysRoleMenu{ Id=1300000000832, RoleId=1300000000101, MenuId=1310000000803 },
            new SysRoleMenu{ Id=1300000000833, RoleId=1300000000101, MenuId=1310000000803 },
            new SysRoleMenu{ Id=1300000000834, RoleId=1300000000101, MenuId=1310000000804 },
            new SysRoleMenu{ Id=1300000000835, RoleId=1300000000101, MenuId=1310000000805 },
            new SysRoleMenu{ Id=1300000000836, RoleId=1300000000101, MenuId=1310000000806 },
            new SysRoleMenu{ Id=1300000000837, RoleId=1300000000101, MenuId=1310000000807 },
            new SysRoleMenu{ Id=1300000000830, RoleId=1300000000101, MenuId=1310000000808 },
        };
    }
}