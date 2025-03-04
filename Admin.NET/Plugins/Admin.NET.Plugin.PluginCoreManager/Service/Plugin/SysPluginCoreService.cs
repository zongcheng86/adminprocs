// 麻省理工学院许可证
//
// 版权所有 (c) 2021-2023 zuohuaijun，大名科技（天津）有限公司  联系电话/微信：18020030720  QQ：515096995
//
// 特此免费授予获得本软件的任何人以处理本软件的权利，但须遵守以下条件：在所有副本或重要部分的软件中必须包括上述版权声明和本许可声明。
//
// 软件按“原样”提供，不提供任何形式的明示或暗示的保证，包括但不限于对适销性、适用性和非侵权的保证。
// 在任何情况下，作者或版权持有人均不对任何索赔、损害或其他责任负责，无论是因合同、侵权或其他方式引起的，与软件或其使用或其他交易有关。

using Admin.NET.Core;
using Admin.NET.Plugin.PluginCoreManager.Service.Plugin.Dto;
using Furion.VirtualFileServer;
using Minio;
using OnceMi.AspNetCore.OSS;
using Org.BouncyCastle.Asn1.Ocsp;
using PluginCore;
using PluginCore.AspNetCore.Interfaces;
using PluginCore.AspNetCore.ResponseModel;
using PluginCore.Infrastructure;
using PluginCore.Interfaces;
using PluginCore.IPlugins;
using PluginCore.Models;  

namespace Admin.NET.Plugin.PluginCoreManager.Service.Plugin;

/// <summary>
/// 系统动态插件服务
/// </summary>
[ApiDescriptionSettings(Order = 245)]
public class SysPluginCoreService : IDynamicApiController, ITransient
{
    #region Fields
    private readonly IPluginManager _pluginManager;
    private readonly IPluginFinder _pluginFinder;
    private readonly IPluginApplicationBuilderManager _pluginApplicationBuilderManager;
    #endregion
    private readonly IDynamicApiRuntimeChangeProvider _provider;
    private readonly SqlSugarRepository<SysPluginCore> _sysPluginRep;

    public SysPluginCoreService(IPluginManager pluginManager, IPluginFinder pluginFinder, IPluginApplicationBuilderManager pluginApplicationBuilderManager, IDynamicApiRuntimeChangeProvider provider,
        SqlSugarRepository<SysPluginCore> sysPluginRep)
    {
        _pluginManager = pluginManager;
        _pluginFinder = pluginFinder;
        _pluginApplicationBuilderManager = pluginApplicationBuilderManager;
        _provider = provider;
        _sysPluginRep = sysPluginRep;
    }

    /// <summary>
    /// 获取动态插件列表
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [DisplayName("获取动态插件列表")]
    public async Task<SqlSugarPagedList<SysPluginCore>> Page(PagePluginInput input)
    {
        return await _sysPluginRep.AsQueryable()
            .WhereIF(!string.IsNullOrWhiteSpace(input.Name), u => u.DisplayName.Contains(input.Name))
            .OrderBy(u => u.OrderNo)
            .ToPagedListAsync(input.Page, input.PageSize);
    }

    
    /// <summary>
    /// 查看详细
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [ApiDescriptionSettings(Name = "Details"), HttpGet]
    [DisplayName("查看详细")]
    public async Task<PluginInfoResponseModel> Details(long id)
    {
        var pluginCore = await _sysPluginRep.GetByIdAsync(id);
        if (pluginCore == null) throw Oops.Oh("查询插件ID失败"); ;

        // 先移除再添加动态程序集/接口

        try
        {
            #region 效验
            var pluginId = pluginCore.PluginId;
            var pluginConfigModel = PluginConfigModelFactory.Create();
            string[] localPluginIds = PluginPathProvider.AllPluginFolderName().ToArray();

            if (!localPluginIds.Contains(pluginId))
            {
                throw Oops.Oh($"查看详细失败: 不存在 {pluginId} 插件");

            }

            #endregion

            PluginInfoModel pluginInfoModel = PluginInfoModelFactory.Create(pluginId);
            string[] enablePluginIds = _pluginFinder.EnablePluginIds().ToArray();
            PluginInfoResponseModel pluginInfoResponseModel = PluginInfoModelToResponseModel(new List<PluginInfoModel>() { pluginInfoModel }, pluginConfigModel, enablePluginIds).FirstOrDefault();


            return pluginInfoResponseModel;
        }
        catch (Exception ex)
        {
            throw Oops.Oh("查看详细失败: " + ex.Message);

        }

    }

    #region 查看文档
    /// <summary>
    /// 查看文档
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [ApiDescriptionSettings(Name = "Readme"), HttpGet]
    [DisplayName("查看文档")]
    public async Task<PluginReadmeResponseModel> Readme(long id)
    {
        var pluginCore = await _sysPluginRep.GetByIdAsync(id);
        if (pluginCore == null) throw Oops.Oh("查询插件ID失败"); ;


        try
        {
            #region 效验
            var pluginId = pluginCore.PluginId;
            var pluginConfigModel = PluginConfigModelFactory.Create();
            string[] localPluginIds = PluginPathProvider.AllPluginFolderName().ToArray();

            if (!localPluginIds.Contains(pluginId))
            {
                throw Oops.Oh($"查看详细失败: 不存在 {pluginId} 插件");

            }

            #endregion

            PluginReadmeModel readmeModel = PluginReadmeModelFactory.Create(pluginId);
            PluginReadmeResponseModel readmeResponseModel = new PluginReadmeResponseModel();
            readmeResponseModel.Content = readmeModel?.Content ?? "";
            readmeResponseModel.PluginId = pluginId;


            return readmeResponseModel;

        }
        catch (Exception ex)
        {
            throw Oops.Oh("查看详细失败: " + ex.Message);

        }


    }
    #endregion

    /// <summary>
    /// 卸载动态插件
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [ApiDescriptionSettings(Name = "Uninstall"), HttpPost]
    [DisplayName("卸载动态插件")]
    public async Task Uninstall(DeletePluginCoreInput input)
    {
        var pluginCore = await _sysPluginRep.GetByIdAsync(input.Id);
        if (pluginCore == null) throw Oops.Oh("查询插件ID失败");



        // 卸载插件 必须 先禁用插件
        #region 效验
        var pluginId = pluginCore.PluginId;
        var pluginConfigModel = PluginConfigModelFactory.Create();
        if (pluginConfigModel.EnabledPlugins.Contains(pluginId))
        {

            throw Oops.Oh("卸载失败: 请先禁用此插件");
        }
        string pluginDirStr = Path.Combine(PluginPathProvider.PluginsRootPath(), pluginId);
        string pluginWwwrootDirStr = Path.Combine(PluginPathProvider.PluginsWwwRootDir(), pluginId);
        if (!Directory.Exists(pluginDirStr) && !Directory.Exists(pluginWwwrootDirStr))
        {

            throw Oops.Oh("卸载失败: 此插件不存在");
        }
        #endregion

        try
        {
            // PS:卸载插件必须先禁用插件，所以此时插件LoadContext已被移除释放(插件Assemblies已被释放), 此处不需移除LoadContext

            // 1.删除物理文件
            var pluginDir = new DirectoryInfo(pluginDirStr);
            if (pluginDir.Exists)
            {
                pluginDir.Delete(true);
            }
            // 虽然 已禁用 时 pluginWwwrootDirStr/pluginId 已删除, 但为确保, 还是再删除一次
            var pluginWwwrootDir = new DirectoryInfo(pluginWwwrootDirStr);
            if (pluginWwwrootDir.Exists)
            {
                pluginWwwrootDir.Delete(true);
            }

            await _sysPluginRep.DeleteAsync(u => u.Id == input.Id);
        }
        catch (Exception ex)
        {

            throw Oops.Oh("卸载失败: " + ex.Message);
        }



    }

    #region 设置
    /// <summary>
    /// 插件设置设置
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [ApiDescriptionSettings(Name = "Settings"), HttpGet]
    [DisplayName("插件设置设置")]
    public async Task<string> Settings(long id)
    {
        var pluginCore = await _sysPluginRep.GetByIdAsync(id);
        if (pluginCore == null) throw Oops.Oh("查询插件ID失败"); ;

        try
        {
            #region 效验
            var pluginId = pluginCore.PluginId;
            var pluginConfigModel = PluginConfigModelFactory.Create();
            string[] localPluginIds = PluginPathProvider.AllPluginFolderName().ToArray();

            if (!localPluginIds.Contains(pluginId))
            {
                throw Oops.Oh($"查看详细失败: 不存在 {pluginId} 插件");

            }

            #endregion

            string settingsJsonStr = PluginSettingsModelFactory.Create(pluginId);



            return settingsJsonStr ?? "无设置项";
        }
        catch (Exception ex)
        {
            throw Oops.Oh("查看设置失败: " + ex.Message);

        }

    }
    /// <summary>
    /// 插件设置设置
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [ApiDescriptionSettings(Name = "Settings"), HttpPost]
    [DisplayName("插件设置设置")]
    public async Task Settings(UpdatePluginCoreSettingInput input)
    {
        var pluginCore = await _sysPluginRep.GetByIdAsync(input.Id);
        if (pluginCore == null) throw Oops.Oh("查询插件ID失败"); ;

        try
        {
            #region 效验
            var pluginId = pluginCore.PluginId;
            var pluginConfigModel = PluginConfigModelFactory.Create();
            string[] localPluginIds = PluginPathProvider.AllPluginFolderName().ToArray();

            if (!localPluginIds.Contains(pluginId))
            {
                throw Oops.Oh($"查看详细失败: 不存在 {pluginId} 插件");

            }

            #endregion

            input.Data = input.Data ?? "";
            PluginSettingsModelFactory.Save(pluginSettingsJsonStr: input.Data, pluginId: pluginCore.PluginId);



        }
        catch (Exception ex)
        {
            throw Oops.Oh("设置失败: " + ex.Message);


        }


    }
    #endregion


    /// <summary>
    /// 启用插件
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [ApiDescriptionSettings(Name = "Enable"), HttpPost]
    [DisplayName("启用插件")]
    public async Task Enable(EnablePluginCoreInput input)
    {
        var pluginCore = await _sysPluginRep.GetByIdAsync(input.Id);
        if (pluginCore == null) return;

        // 移除动态程序集/接口
        var pluginConfigModel = PluginConfigModelFactory.Create();
        // 效验是否存在于 已禁用插件列表
        #region 效验
        var pluginId = pluginCore.PluginId;
        var pluginDir = new DirectoryInfo(Path.Combine(PluginPathProvider.PluginsRootPath(), pluginId));
        if (pluginDir != null && !pluginDir.Exists)
        {
            throw Oops.Oh("启用失败: 此插件不存在");

        }
        string[] enablePluginIds = _pluginFinder.EnablePluginIds().ToArray();
        if (enablePluginIds.Contains(pluginId))
        {
            throw Oops.Oh("启用失败: 此插件已启用");

        }
        #endregion

        try
        {
            // 1. 创建插件程序集加载上下文, 添加到 PluginsLoadContexts
            _pluginManager.LoadPlugin(pluginId);
            // 2. 添加到 pluginConfigModel.EnabledPlugins
            pluginConfigModel.EnabledPlugins.Add(pluginId);
            // 4.保存到 plugin.config.json
            PluginConfigModelFactory.Save(pluginConfigModel);

            // 5. 找到此插件实例
            IPlugin plugin = _pluginFinder.Plugin(pluginId);
            if (plugin == null)
            {
                // 7.启用不成功, 回滚插件状态: (1)释放插件上下文 (2)更新 plugin.config.json
                try
                {
                    _pluginManager.UnloadPlugin(pluginId);
                }
                catch (Exception ex)
                { }

                // 从 pluginConfigModel.EnabledPlugins 移除
                pluginConfigModel.EnabledPlugins.Remove(pluginId);
                // 保存到 plugin.config.json
                PluginConfigModelFactory.Save(pluginConfigModel);

                throw Oops.Oh("启用失败: 此插件不存在");


            }
            // 6.调取插件的 AfterEnable(), 插件开发者可在此回收资源
            var pluginEnableResult = plugin.AfterEnable();
            if (!pluginEnableResult.IsSuccess)
            {
                // 7.启用不成功, 回滚插件状态: (1)释放插件上下文 (2)更新 plugin.config.json
                try
                {
                    _pluginManager.UnloadPlugin(pluginId);
                }
                catch (Exception ex)
                { }

                // 从 pluginConfigModel.EnabledPlugins 移除
                pluginConfigModel.EnabledPlugins.Remove(pluginId);
                // 保存到 plugin.config.json
                PluginConfigModelFactory.Save(pluginConfigModel);
                throw Oops.Oh("启用失败: 来自插件的错误信息: " + pluginEnableResult.Message);


            }

            // 7. ReBuild
            this._pluginApplicationBuilderManager.ReBuild();

            // 8. 尝试复制 插件下的 wwwroot 到 Plugins_wwwroot
            string wwwRootDir = PluginPathProvider.WwwRootDir(pluginId);
            if (Directory.Exists(wwwRootDir))
            {
                string targetDir = PluginPathProvider.PluginWwwRootDir(pluginId);
                PluginCore.Utils.FileUtil.CopyFolder(wwwRootDir, targetDir);
            }

            //9.载入Furion动态插件
            var pluginMainAssembly = _pluginManager.GetPluginAssembly(pluginId);
            // 将程序集添加进动态 WebAPI 应用部件
            _provider.AddAssembliesWithNotifyChanges(pluginMainAssembly);

            await _sysPluginRep.UpdateAsync(u => new SysPluginCore() { Status = StatusEnum.Enable }, u => u.Id == input.Id);
        }
        catch (Exception ex)
        {
            throw Oops.Oh("启用失败:  " + ex.Message);

        }


    }
    /// <summary>
    /// 禁用插件
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [ApiDescriptionSettings(Name = "Disable"), HttpPost]
    [DisplayName("禁用插件")]
    public async Task Disable(EnablePluginCoreInput input)
    {
        var pluginCore = await _sysPluginRep.GetByIdAsync(input.Id);
        if (pluginCore == null) return;

        // 移除动态程序集/
        #region 效验
        var pluginId = pluginCore.PluginId;
        var pluginConfigModel = PluginConfigModelFactory.Create();
        // string[] enablePluginIds = _pluginFinder.EnablePluginIds().ToArray();
        // // 效验是否存在于 已启用插件列表
        // if (!enablePluginIds.Contains(pluginId))
        // {
        //     responseData.Code = -1;
        //     responseData.Message = "禁用失败: 此插件不存在, 或未启用";
        //     return await Task.FromResult(responseData);
        // }
        #endregion

        try
        {
            // 1. 找到此插件实例
            IPlugin plugin = _pluginFinder.Plugin(pluginId);
            if (plugin == null)
            {

                throw Oops.Oh("禁用失败: 此插件不存在, 或未启用");
            }
            try
            {
                // 2.调取插件的 BeforeDisable(), 插件开发者可在此回收资源
                var pluginDisableResult = plugin.BeforeDisable();
                if (!pluginDisableResult.IsSuccess)
                {
                    throw Oops.Oh("禁用失败: 来自插件的错误信息: " + pluginDisableResult.Message);

                }
                // 3.移除插件对应的程序集加载上下文
                _pluginManager.UnloadPlugin(pluginId);
                // 3.1. ReBuild
                this._pluginApplicationBuilderManager.ReBuild();
                if (pluginConfigModel.EnabledPlugins.Contains(pluginId))
                {
                    // 4.从 pluginConfigModel.EnabledPlugins 移除
                    pluginConfigModel.EnabledPlugins.Remove(pluginId);
                    // 5.保存到 plugin.config.json
                    PluginConfigModelFactory.Save(pluginConfigModel);
                }
            }
            catch (Exception ex)
            {
                PluginCore.Utils.LogUtil.Error<SysPluginCoreService>(ex.ToString());
                throw Oops.Oh("禁用失败: 此插件不存在, 或未启用");

            }

            // 7. 尝试移除 Plugins_wwwroot/PluginId
            string pluginWwwRootDir = PluginPathProvider.PluginWwwRootDir(pluginId);
            if (Directory.Exists(pluginWwwRootDir))
            {
                Directory.Delete(pluginWwwRootDir, true);
            }
            //8.移除Furion动态插件

            //9.载入Furion动态插件
            var pluginMainAssembly = _pluginManager.GetPluginAssembly(pluginId);
            // 将程序集添加进动态 WebAPI 应用部件
            _provider.RemoveAssembliesWithNotifyChanges(pluginMainAssembly);


            await _sysPluginRep.UpdateAsync(u => new SysPluginCore() { Status = StatusEnum.Disable }, u => u.Id == input.Id);
        }
        catch (Exception ex)
        {
            throw Oops.Oh("禁用失败: " + ex.Message);

        }


    }
    /// <summary>
    /// 上传文件
    /// </summary>
    /// <param name="file"></param>
    /// <param name="path"></param>
    /// <returns></returns>
    [DisplayName("上传文件")]
    public async Task  UploadFile([Required] IFormFile file, [FromQuery] string? path)
    {
        var sysFile = await HandleUploadFile(file, path);
        //return new FileOutput
        //{

        //};
    }

    /// <summary>
    /// 上传文件
    /// </summary>
    /// <param name="file">文件</param>
    /// <param name="savePath">路径</param>
    /// <returns></returns>
    [NonAction]
    private async Task<BaseResponseModel> HandleUploadFile(IFormFile file, string savePath)
    {
        if (file == null) throw Oops.Oh(ErrorCodeEnum.D8000);

        var path = savePath;

        BaseResponseModel responseData = new BaseResponseModel();

        #region 效验
        if (file == null)
        {
            throw Oops.Oh("上传的文件不能为空");
            //responseData.Code = -1;
            //responseData.Message = "上传的文件不能为空";
            //return responseData;
        }
        //文件后缀
        string fileExtension = Path.GetExtension(file.FileName);//获取文件格式，拓展名
                                                                // 类型标记
        UploadFileType uploadFileType = UploadFileType.NoAllowedType;
        switch (fileExtension)
        {
            case ".zip":
                uploadFileType = UploadFileType.Zip;
                break;
            case ".nupkg":
                uploadFileType = UploadFileType.Nupkg;
                break;
        }

        if (fileExtension != ".zip" && fileExtension != ".nupkg")
        {
            throw Oops.Oh("只能上传 zip 或 nupkg 格式文件");
            //responseData.Code = -1;
            //// nupkg 其实就是 zip
            //responseData.Message = "只能上传 zip 或 nupkg 格式文件";
            //return responseData;
        }
        // PluginCore.AspNetCore-v1.0.2 起 不再限制插件上传大小
        //判断文件大小
        //var fileSize = file.Length;
        //if (fileSize > 1024 * 1024 * 5) // 5M
        //{
        //    responseData.Code = -1;
        //    responseData.Message = "上传的文件不能大于5MB";
        //    return responseData;
        //}
        #endregion

        try
        {
            // 1.先上传到 临时插件上传目录, 用Guid.zip作为保存文件名
            string tempZipFilePath = Path.Combine(PluginPathProvider.TempPluginUploadDir(), Guid.NewGuid() + ".zip");
            using (var fs = System.IO.File.Create(tempZipFilePath))
            {
                file.CopyTo(fs); //将上传的文件文件流，复制到fs中
                fs.Flush();//清空文件流
            }
            // 2.解压
            bool isDecomparessSuccess = false;
            if (uploadFileType == UploadFileType.Zip)
            {
                isDecomparessSuccess = PluginCore.Utils.ZipHelper.DecomparessFile(tempZipFilePath, tempZipFilePath.Replace(".zip", ""));
            }
            else if (uploadFileType == UploadFileType.Nupkg)
            {
                isDecomparessSuccess = NupkgService.DecomparessFile(tempZipFilePath, tempZipFilePath.Replace(".zip", ""));
            }

            // 3.删除原压缩包
            System.IO.File.Delete(tempZipFilePath);
            if (!isDecomparessSuccess)
            {
                throw Oops.Oh("解压插件压缩包失败");

                //responseData.Code = -1;
                //responseData.Message = "解压插件压缩包失败";
                //return responseData;
            }
            // 4.读取其中的info.json, 获取 PluginId 值
            PluginInfoModel pluginInfoModel = PluginInfoModelFactory.ReadPluginDir(tempZipFilePath.Replace(".zip", ""));
            if (pluginInfoModel == null || string.IsNullOrEmpty(pluginInfoModel.PluginId))
            {
                // 记得删除已不再需要的临时插件文件夹
                Directory.Delete(tempZipFilePath.Replace(".zip", ""), true);
                throw Oops.Oh("不合法的插件");

                //responseData.Code = -1;
                //responseData.Message = "不合法的插件";
                //return responseData;
            }
            string pluginId = pluginInfoModel.PluginId;
            // 5.检索 此 PluginId 是否本地插件已存在
            var pluginConfigModel = PluginConfigModelFactory.Create();
            // 本地已经存在的 PluginId
            IList<string> localExistPluginIds = PluginPathProvider.AllPluginFolderName();
            if (localExistPluginIds.Contains(pluginId))
            {
                // 记得删除已不再需要的临时插件文件夹
                Directory.Delete(tempZipFilePath.Replace(".zip", ""), true);
                throw Oops.Oh($"本地已有此插件 (PluginId: {pluginId}), 请前往插件列表删除后, 再上传");

                //responseData.Code = -1;
                //responseData.Message = $"本地已有此插件 (PluginId: {pluginId}), 请前往插件列表删除后, 再上传";
                //return responseData;
            }
            // 6.本地无此插件 -> 移动插件文件夹到 Plugins 下, 并以 PluginId 为插件文件夹名
            string pluginsRootPath = PluginPathProvider.PluginsRootPath();
            string newPluginDir = Path.Combine(pluginsRootPath, pluginId);
            Directory.Move(tempZipFilePath.Replace(".zip", ""), newPluginDir);

            // 7. 放入 Plugins 中, 默认为 已禁用

            var pluginCore = new SysPluginCore();
            pluginCore.PluginId = pluginId;
            pluginCore.DisplayName = pluginInfoModel.DisplayName;
            pluginCore.Description = pluginInfoModel.Description;
            pluginCore.Author = pluginInfoModel.Author;
            pluginCore.Version = pluginInfoModel.Version;
            pluginCore.Status = StatusEnum.Disable;
            await _sysPluginRep.InsertAsync(pluginCore.Adapt<SysPluginCore>());


            responseData.Code = 1;
            responseData.Message = $"上传插件成功 (PluginId: {pluginId})";
        }
        catch (Exception ex)
        {
            throw Oops.Oh("上传插件失败: " + ex.Message);

            //responseData.Code = -1;
            //responseData.Message = "上传插件失败: " + ex.Message;
            //ex = ex.InnerException;
            //while (ex != null)
            //{
            //    responseData.Message += " - " + ex.InnerException.Message;
            //    ex = ex.InnerException;
            //}
        }



        return responseData;
    }


    #region Helpers

    [NonAction]
    private IList<PluginInfoResponseModel> PluginInfoModelToResponseModel(IList<PluginInfoModel> pluginInfoModels, PluginConfigModel pluginConfigModel, string[] enablePluginIds)
    {
        // 获取 Plugins 下所有插件
        // DirectoryInfo pluginsDir = new DirectoryInfo(PluginPathProvider.PluginsRootPath());
        // List<string> pluginIds = pluginsDir?.GetDirectories()?.Select(m => m.Name)?.ToList() ?? new List<string>();

        IList<PluginInfoResponseModel> responseModels = new List<PluginInfoResponseModel>();
        #region 添加插件状态信息
        foreach (var model in pluginInfoModels)
        {
            PluginInfoResponseModel responseModel = new PluginInfoResponseModel();
            responseModel.Author = model.Author;
            responseModel.Description = model.Description;
            responseModel.DisplayName = model.DisplayName;
            responseModel.PluginId = model.PluginId;
            responseModel.SupportedVersions = model.SupportedVersions;
            responseModel.Version = model.Version;
            responseModel.DependPlugins = model.DependPlugins;

            if (pluginConfigModel.EnabledPlugins.Contains(model.PluginId) && !enablePluginIds.Contains(model.PluginId))
            {
                // 错误情况: 配置 标识 已启用, 但实际没有启用成功
                pluginConfigModel.EnabledPlugins.Remove(model.PluginId);
                PluginConfigModelFactory.Save(pluginConfigModel);

                responseModel.Status = PluginStatus.Disabled;
            }
            else if (!pluginConfigModel.EnabledPlugins.Contains(model.PluginId) && enablePluginIds.Contains(model.PluginId))
            {
                // 错误情况: 配置没有标识 已启用, 但实际 已启用
                pluginConfigModel.EnabledPlugins.Add(model.PluginId);
                PluginConfigModelFactory.Save(pluginConfigModel);

                responseModel.Status = PluginStatus.Enabled;
            }
            else if (pluginConfigModel.EnabledPlugins.Contains(model.PluginId) && enablePluginIds.Contains(model.PluginId))
            {
                responseModel.Status = PluginStatus.Enabled;
            }
            else
            {
                responseModel.Status = PluginStatus.Disabled;
            }
            responseModels.Add(responseModel);
        }
        #endregion

        return responseModels;
    }

    public enum UploadFileType
    {
        NoAllowedType = 0,
        Zip = 1,
        Nupkg = 2
    }

    #endregion
}