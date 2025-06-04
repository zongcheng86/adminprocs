// Admin.NET 项目的版权、商标、专利和其他相关权利均受相应法律法规的保护。使用本项目应遵守相关法律法规和许可证的要求。
//
// 本项目主要遵循 MIT 许可证和 Apache 许可证（版本 2.0）进行分发和使用。许可证位于源代码树根目录中的 LICENSE-MIT 和 LICENSE-APACHE 文件。
//
// 不得利用本项目从事危害国家安全、扰乱社会秩序、侵犯他人合法权益等法律法规禁止的活动！任何基于本项目二次开发而产生的一切法律纠纷和责任，我们不承担任何责任！

using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;

namespace Admin.NET.Core.Service;

/// <summary>
/// 系统表和种子数据初始化服务 🧩
/// </summary>
[ApiDescriptionSettings(Order = 250, Description = "系统表和种子数据初始化服务")]
public class SysDataInitService : IDynamicApiController, ITransient
{
    private readonly UserManager userManager;

    public SysDataInitService(UserManager userManager)
    {
        this.userManager = userManager;
    }

    /// <summary>
    /// 获取实体类列表 🔖
    /// </summary>
    /// <returns></returns>
    [DisplayName("获取实体类列表")]
    public List<DataInitItemOutput> GetClassList(string configId)
    {        
        var totalWatch = Stopwatch.StartNew(); // 开始总计时
        Log.Information($"获取实体类列表");
        var entityTypes = App.EffectiveTypes.Where(u => !u.IsInterface && !u.IsAbstract && u.IsClass && u.IsDefined(typeof(SugarTable), false))
            .Where(u => !u.GetCustomAttributes<IgnoreTableAttribute>().Any())
            //.WhereIF(config.TableSettings.EnableIncreTable, u => u.IsDefined(typeof(IncreTableAttribute), false))
            .ToList();

        if (configId == SqlSugarConst.MainConfigId) // 默认库（有系统表特性、没有日志表和租户表特性）
            entityTypes = entityTypes.Where(u => u.GetCustomAttributes<SysTableAttribute>().Any() || (!u.GetCustomAttributes<LogTableAttribute>().Any() && !u.GetCustomAttributes<TenantAttribute>().Any())).ToList();
        else if (configId == SqlSugarConst.LogConfigId) // 日志库
            entityTypes = entityTypes.Where(u => u.GetCustomAttributes<LogTableAttribute>().Any()).ToList();
        else
            entityTypes = entityTypes.Where(u => u.GetCustomAttribute<TenantAttribute>()?.configId.ToString() == configId).ToList(); // 自定义的库

        List<DataInitItemOutput> outputList = new List<DataInitItemOutput>();
        foreach (var entityType in entityTypes)
        {
            outputList.Add(new DataInitItemOutput() { Name = entityType.Name, AssemblyName = entityType.Assembly.ManifestModule.Name, Description = entityType.GetCustomAttribute<SugarTable>().TableDescription });
        }
        return outputList;
    }

    /// <summary>
    /// 获取种子数据列表 🔖
    /// </summary>
    /// <returns></returns>
    [DisplayName("获取种子数据列表")]
    public List<DataInitItemOutput> GetSeedDataList(string configId)
    {
        bool enableIncreSeed = false; // 是否启用增量种子数据TODO
        Log.Information($"初始化种子数据");
        var seedDataTypes = App.EffectiveTypes.Where(u => !u.IsInterface && !u.IsAbstract && u.IsClass && u.GetInterfaces().Any(i => i.HasImplementedRawGeneric(typeof(ISqlSugarEntitySeedData<>))))
            .Where(u => !u.IsDefined(typeof(TenantSeedAttribute), false))
            .WhereIF(enableIncreSeed, u => u.IsDefined(typeof(IncreSeedAttribute), false))
            .OrderBy(u => u.GetCustomAttributes(typeof(SeedDataAttribute), false).Length > 0 ? ((SeedDataAttribute)u.GetCustomAttributes(typeof(SeedDataAttribute), false)[0]).Order : 0).ToList();
        
        List<DataInitItemOutput> outputList = new List<DataInitItemOutput>();
        foreach (var seedDataType in seedDataTypes)
        {            
            var entityType = seedDataType.GetInterfaces().First().GetGenericArguments().First();
            outputList.Add(new DataInitItemOutput() { Name = seedDataType.Name, AssemblyName = seedDataType.Assembly.ManifestModule.Name, Description = entityType.GetCustomAttribute<SugarTable>().TableDescription + "种子数据" });
        }
        return outputList;
    }     

    /// <summary>
    /// 初始化表结构 🔖
    /// </summary>
    /// <param name="input"></param>
    [ApiDescriptionSettings(Name = "InitTable"), HttpPost]
    [DisplayName("初始化表结构")]
    public void InitializeTable(DataInitInput input)
    {
        if (!userManager.SuperAdmin)
            throw Oops.Oh("无权限操作！");

        SqlSugarSetup.InitTables(input.ConfigId, input.EntityNames);
    }

    /// <summary>
    /// 初始化种子数据 🔖
    /// </summary>
    /// <param name="input"></param>
    [ApiDescriptionSettings(Name = "InitSeedData"), HttpPost]
    [DisplayName("初始化种子数据")]
    public void InitializeSeedData(DataInitInput input)
    {
        if (!userManager.SuperAdmin)
            throw Oops.Oh("无权限操作！");

        SqlSugarSetup.InitSeedData(input.ConfigId, input.EntityNames);
    }  
}