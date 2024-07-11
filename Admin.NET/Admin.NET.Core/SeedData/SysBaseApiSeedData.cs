// Admin.NET 项目的版权、商标、专利和其他相关权利均受相应法律法规的保护。使用本项目应遵守相关法律法规和许可证的要求。
//
// 本项目主要遵循 MIT 许可证和 Apache 许可证（版本 2.0）进行分发和使用。许可证位于源代码树根目录中的 LICENSE-MIT 和 LICENSE-APACHE 文件。
//
// 不得利用本项目从事危害国家安全、扰乱社会秩序、侵犯他人合法权益等法律法规禁止的活动！任何基于本项目二次开发而产生的一切法律纠纷和责任，我们不承担任何责任！

namespace Admin.NET.Core;

/// <summary>
/// 系统基础接口资源表种子数据
/// </summary>
public class SysBaseApiSeedData : ISqlSugarEntitySeedData<SysBaseApi>
{
    /// <summary>
    /// 种子数据
    /// </summary>
    /// <returns></returns>
    public IEnumerable<SysBaseApi> HasData()
    {
        return new[]
        {
            new SysBaseApi { Id = 1300000000010, Route = "sysAuth/login" },
            new SysBaseApi { Id = 1300000000020, Route = "sysAuth/unLockScreen" },
            new SysBaseApi { Id = 1300000000030, Route = "sysAuth/userInfo" },
            new SysBaseApi { Id = 1300000000040, Route = "sysAuth/refreshToken" },
            new SysBaseApi { Id = 1300000000050, Route = "sysAuth/loginConfig" },
            new SysBaseApi { Id = 1300000000060, Route = "sysAuth/watermarkConfig" },
            new SysBaseApi { Id = 1300000000070, Route = "sysAuth/captcha" },
            new SysBaseApi { Id = 1300000000080, Route = "sysAuth/logout" },
            new SysBaseApi { Id = 1300000000090, Route = "sysMenu/loginMenuTree" },
            new SysBaseApi { Id = 1300000000100, Route = "sysOAuth/signIn" },
            new SysBaseApi { Id = 1300000000110, Route = "sysOAuth/signInCallback" },
            new SysBaseApi { Id = 1300000000120, Route = "sysOnlineUser/page" },
            new SysBaseApi { Id = 1300000000130, Route = "sysOrg/list" },
            new SysBaseApi { Id = 1300000000140, Route = "sysPos/list" },
            new SysBaseApi { Id = 1300000000150, Route = "sysRole/page" },
            new SysBaseApi { Id = 1300000000160, Route = "sysRole/list" },
            new SysBaseApi { Id = 1300000000170, Route = "sysFile/uploadAvatar" },
            new SysBaseApi { Id = 1300000000180, Route = "sysFile/uploadSignature" },
            new SysBaseApi { Id = 1300000000190, Route = "sysUser/baseInfo" },
            new SysBaseApi { Id = 1300000000200, Route = "sysUser/changePwd" },
            new SysBaseApi { Id = 1300000000210, Route = "sysNotice/page" },
            new SysBaseApi { Id = 1300000000220, Route = "sysNotice/add" },
            new SysBaseApi { Id = 1300000000230, Route = "sysNotice/update" },
            new SysBaseApi { Id = 1300000000240, Route = "sysNotice/delete" },
            new SysBaseApi { Id = 1300000000250, Route = "sysNotice/public" },
            new SysBaseApi { Id = 1300000000260, Route = "sysNotice/setRead" },
            new SysBaseApi { Id = 1300000000270, Route = "sysNotice/pageReceived" },
            new SysBaseApi { Id = 1300000000280, Route = "sysNotice/unReadList" },
        };
    }
}