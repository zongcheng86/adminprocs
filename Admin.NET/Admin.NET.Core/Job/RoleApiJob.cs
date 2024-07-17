// Admin.NET 项目的版权、商标、专利和其他相关权利均受相应法律法规的保护。使用本项目应遵守相关法律法规和许可证的要求。
//
// 本项目主要遵循 MIT 许可证和 Apache 许可证（版本 2.0）进行分发和使用。许可证位于源代码树根目录中的 LICENSE-MIT 和 LICENSE-APACHE 文件。
//
// 不得利用本项目从事危害国家安全、扰乱社会秩序、侵犯他人合法权益等法律法规禁止的活动！任何基于本项目二次开发而产生的一切法律纠纷和责任，我们不承担任何责任！

using Furion.Logging.Extensions;

namespace Admin.NET.Core;

/// <summary>
/// 初始化管理员角色接口资源作业任务
/// </summary>
[JobDetail("job_roleApi", Description = "初始化管理员角色接口资源", GroupName = "default", Concurrent = false)]
[PeriodSeconds(1, TriggerId = "trigger_roleApi", Description = "初始化管理员角色接口资源", MaxNumberOfRuns = 1, RunOnStart = true)]
public class RoleApiJob : IJob
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger _logger;

    public RoleApiJob(IServiceScopeFactory scopeFactory, ILoggerFactory loggerFactory)
    {
        _scopeFactory = scopeFactory;
        _logger = loggerFactory.CreateLogger(CommonConst.SysLogCategoryName);
    }

    public async Task ExecuteAsync(JobExecutingContext context, CancellationToken stoppingToken)
    {
        using var serviceScope = _scopeFactory.CreateScope();

        // 获取所有接口列表-排除租户接口
        var apiList = App.GetRequiredService<SysCommonService>().GetApiList();

        var index = 0;
        var sysRoleApis = new List<SysRoleApi>();
        foreach (var baseApi in apiList)
        {
            foreach (var controller in baseApi.Children)
            {
                // 排除租户管理接口
                if (controller.Name == "sysTenant") continue;

                foreach (var api in controller.Children)
                {
                    // 为系统管理员分配接口
                    sysRoleApis.Add(new SysRoleApi { Id = 1400000000101 + index, RoleId = 1300000000101, Route = api.Route });
                    index++;
                }
            }
        }
        var db = serviceScope.ServiceProvider.GetRequiredService<ISqlSugarClient>();
        var storage = db.StorageableByObject(sysRoleApis).ToStorage();
        storage.AsInsertable.ExecuteCommand();
        storage.AsUpdateable.ExecuteCommand();

        var originColor = Console.ForegroundColor;
        Console.ForegroundColor = ConsoleColor.Blue;
        Console.WriteLine($"【{DateTime.UtcNow}】初始化管理员角色接口资源");
        Console.ForegroundColor = originColor;

        // 自定义日志
        _logger.LogInformation($"【{DateTime.UtcNow}】初始化管理员角色接口资源");

        await Task.CompletedTask;
    }
}