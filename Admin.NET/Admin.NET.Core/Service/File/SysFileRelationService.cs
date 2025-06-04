// Admin.NET 项目的版权、商标、专利和其他相关权利均受相应法律法规的保护。使用本项目应遵守相关法律法规和许可证的要求。
//
// 本项目主要遵循 MIT 许可证和 Apache 许可证（版本 2.0）进行分发和使用。许可证位于源代码树根目录中的 LICENSE-MIT 和 LICENSE-APACHE 文件。
//
// 不得利用本项目从事危害国家安全、扰乱社会秩序、侵犯他人合法权益等法律法规禁止的活动！任何基于本项目二次开发而产生的一切法律纠纷和责任，我们不承担任何责任！

namespace Admin.NET.Core.Service;

/// <summary>
/// 系统文件关联服务
/// </summary>
public class SysFileRelationService : ITransient
{
    private readonly SqlSugarRepository<SysFileRelation> _sysFileRelationRep;

    public SysFileRelationService(SqlSugarRepository<SysFileRelation> sysFileRelationRep)
    {
        _sysFileRelationRep = sysFileRelationRep;
    }

    /// <summary>
    /// 获取文件关联列表
    /// </summary>
    /// <param name="dataId"></param>
    /// <returns></returns>
    public async Task<List<SysFileRelation>> GetList(long dataId)
    {
        return await _sysFileRelationRep.AsQueryable()
            .WhereIF(dataId > 0, u => u.DataId == dataId)
            .ToListAsync();
    }

    /// <summary>
    /// 增加文件关联
    /// </summary>
    /// <param name="dataId"></param>
    /// <param name="fileIds"></param>
    /// <returns></returns>
    public async Task AddFileRelation(long dataId, List<SysFileRelation> fileIds)
    {
        var fileRelations = fileIds.Select(u => new SysFileRelation
        {
            DataId = dataId,
            FileId = u.FileId
        }).ToList();
        await _sysFileRelationRep.InsertRangeAsync(fileRelations);
    }

    /// <summary>
    /// 更新文件关联
    /// </summary>
    /// <param name="dataId"></param>
    /// <param name="fileIds"></param>
    /// <returns></returns>
    public async Task UpdateFileRelation(long dataId, List<SysFileRelation> fileIds)
    {
        await _sysFileRelationRep.DeleteAsync(u => u.DataId == dataId);

        var fileRelations = fileIds.Select(u => new SysFileRelation
        {
            DataId = dataId,
            FileId = u.FileId
        }).ToList();
        await _sysFileRelationRep.InsertRangeAsync(fileRelations);
    }

    /// <summary>
    /// 删除文件关联
    /// </summary>
    /// <param name="dataId"></param>
    /// <returns></returns>
    public async Task DeleteFileRelation(long dataId)
    {
        await _sysFileRelationRep.DeleteAsync(u => u.DataId == dataId);
    }
}