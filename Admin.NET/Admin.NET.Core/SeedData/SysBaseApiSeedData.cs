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
            new SysBaseApi { Id = 1300000000001, Route = "sysAuth/login" },
            new SysBaseApi { Id = 1300000000002, Route = "sysAuth/unLockScreen" },
            new SysBaseApi { Id = 1300000000003, Route = "sysAuth/userInfo" },
            new SysBaseApi { Id = 1300000000004, Route = "sysAuth/refreshToken" },
            new SysBaseApi { Id = 1300000000005, Route = "sysAuth/loginConfig" },
            new SysBaseApi { Id = 1300000000006, Route = "sysAuth/watermarkConfig" },
            new SysBaseApi { Id = 1300000000007, Route = "sysAuth/captcha" },
            new SysBaseApi { Id = 1300000000008, Route = "sysMenu/loginMenuTree" },
            new SysBaseApi { Id = 1300000000009, Route = "sysOAuth/signIn" },
            new SysBaseApi { Id = 1300000000010, Route = "sysOAuth/signInCallback" },
            new SysBaseApi { Id = 1300000000011, Route = "sysOnlineUser/page" },
            new SysBaseApi { Id = 1300000000012, Route = "sysOrg/list" },
            new SysBaseApi { Id = 1300000000013, Route = "sysPos/list" },
            new SysBaseApi { Id = 1300000000014, Route = "sysRole/page" },
            new SysBaseApi { Id = 1300000000015, Route = "sysRole/list" },
            new SysBaseApi { Id = 1300000000016, Route = "sysFile/uploadAvatar" },
            new SysBaseApi { Id = 1300000000017, Route = "sysFile/uploadSignature" },
            new SysBaseApi { Id = 1300000000018, Route = "sysUser/baseInfo" },
            new SysBaseApi { Id = 1300000000019, Route = "sysUser/changePwd" },
            new SysBaseApi { Id = 1300000000020, Route = "sysNotice/page" },
            new SysBaseApi { Id = 1300000000021, Route = "sysNotice/add" },
            new SysBaseApi { Id = 1300000000022, Route = "sysNotice/update" },
            new SysBaseApi { Id = 1300000000023, Route = "sysNotice/delete" },
            new SysBaseApi { Id = 1300000000024, Route = "sysNotice/public" },
            new SysBaseApi { Id = 1300000000025, Route = "sysNotice/setRead" },
            new SysBaseApi { Id = 1300000000026, Route = "sysNotice/pageReceived" },
            new SysBaseApi { Id = 1300000000027, Route = "sysNotice/unReadList" },
        };
    }
}