// Admin.NET 项目的版权、商标、专利和其他相关权利均受相应法律法规的保护。使用本项目应遵守相关法律法规和许可证的要求。
//
// 本项目主要遵循 MIT 许可证和 Apache 许可证（版本 2.0）进行分发和使用。许可证位于源代码树根目录中的 LICENSE-MIT 和 LICENSE-APACHE 文件。
//
// 不得利用本项目从事危害国家安全、扰乱社会秩序、侵犯他人合法权益等法律法规禁止的活动！任何基于本项目二次开发而产生的一切法律纠纷和责任，我们不承担任何责任！

namespace Admin.NET.Core;

/// <summary>
/// 用户会话信息
/// </summary>
public class UserManagerDao
{
    /// <summary>
    /// 用户Id
    /// </summary>
    public virtual long UserId { get; set; }

    /// <summary>
    /// token版本
    /// </summary>
    [System.Text.Json.Serialization.JsonIgnore]
    [Newtonsoft.Json.JsonIgnore]
    public virtual int TokenVersion { get; set; }

    /// <summary>
    /// 平台应用Id
    /// </summary>
    public virtual long? AppId { get; set; }

    /// <summary>
    /// 租户Id
    /// </summary>
    public virtual long? TenantId { get; set; }

    /// <summary>
    /// 账号
    /// </summary>
    public virtual string Account { get; set; }

    /// <summary>
    /// 真实姓名
    /// </summary>
    public virtual string RealName { get; set; }

    /// <summary>
    /// 昵称
    /// </summary>
    public virtual string NickName { get; set; }

    /// <summary>
    /// 账户类型
    /// </summary>
    public virtual AccountTypeEnum? AccountType { get; set; }

    /// <summary>
    /// 是否超级管理员
    /// </summary>
    [System.Text.Json.Serialization.JsonIgnore]
    [Newtonsoft.Json.JsonIgnore]
    public bool SuperAdmin => AccountType == AccountTypeEnum.SuperAdmin;

    /// <summary>
    /// 是否系统管理员
    /// </summary>
    [System.Text.Json.Serialization.JsonIgnore]
    [Newtonsoft.Json.JsonIgnore]
    public bool SysAdmin => AccountType == AccountTypeEnum.SysAdmin;

    /// <summary>
    /// 数据范围权限列表
    /// </summary>
    public virtual List<DataScopeEnum> DataScopeList { get; set; }

    /// <summary>
    /// 最大数据范围权限
    /// </summary>
    public DataScopeEnum MaxDataScope => DataScopeList.Any(u => u == DataScopeEnum.All) ? DataScopeEnum.All : DataScopeList.Any(u => u == DataScopeEnum.Define) ? DataScopeEnum.Define : DataScopeList.Min();

    /// <summary>
    /// 组织机构Id
    /// </summary>
    public virtual long OrgId { get; set; }

    /// <summary>
    /// 组织机构编码
    /// </summary>
    public virtual string OrgCode { get; set; }

    /// <summary>
    /// 组织机构名称
    /// </summary>
    public virtual string OrgName { get; set; }

    /// <summary>
    /// 组织机构类型
    /// </summary>
    public virtual string OrgType { get; set; }

    /// <summary>
    /// 组织机构级别
    /// </summary>
    public virtual int? OrgLevel { get; set; }

    /// <summary>
    /// 职位Id
    /// </summary>
    public virtual long? PosId { get; set; }

    /// <summary>
    /// 职位名称
    /// </summary>
    public virtual string PosName { get; set; }

    /// <summary>
    /// 职位编码
    /// </summary>
    public virtual string PosCode { get; set; }

    /// <summary>
    /// 角色Id集
    /// </summary>
    public virtual List<long> RoleIds { get; set; }

    /// <summary>
    /// 机构Id集
    /// </summary>
    public virtual List<long> OrgIds { get; set; }

    /// <summary>
    /// 职位Id集
    /// </summary>
    public virtual List<long> PosIds { get; set; }

    /// <summary>
    /// 菜单Id集
    /// </summary>
    public virtual List<long> MenuIds { get; set; }

    /// <summary>
    /// 移动端权限集
    /// </summary>
    public virtual List<string> AppPermissions { get; set; }

    /// <summary>
    /// 权限集
    /// </summary>
    public virtual List<string> Permissions { get; set; }

    /// <summary>
    /// 无权-权限集
    /// </summary>
    public virtual List<string> UnauthorizedPermissions { get; set; }

    /// <summary>
    /// 登录模式
    /// </summary>
    public virtual LoginModeEnum? LoginMode { get; set; }

    /// <summary>
    /// 微信OpenId
    /// </summary>
    public virtual string OpenId { get; set; }

    /// <summary>
    /// 扩展属性
    /// </summary>
    public virtual Dictionary<string, object> ExtProps { get; set; }
}