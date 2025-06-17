namespace Admin.NET.Core.Ai.Enums;

/// <summary>
/// 保存数据库的动作枚举
/// </summary>
public enum ChatActionEnums
{
    /// <summary>
    /// 无
    /// </summary>
    None = 0,
    /// <summary>
    /// 追加
    /// </summary>
    Append,
    /// <summary>
    /// 追加明细
    /// </summary>
    AppendItem,
    /// <summary>
    /// 删除所有
    /// </summary>
    DeleteAll,
    /// <summary>
    /// 删除指定明细
    /// </summary>
    DeleteItem, 
    /// <summary>
    /// 重命名摘要
    /// </summary>
    RenameSummary,
}