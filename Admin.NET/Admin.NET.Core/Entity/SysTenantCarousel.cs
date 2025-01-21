//// Admin.NET 项目的版权、商标、专利和其他相关权利均受相应法律法规的保护。使用本项目应遵守相关法律法规和许可证的要求。
////
//// 本项目主要遵循 MIT 许可证和 Apache 许可证（版本 2.0）进行分发和使用。许可证位于源代码树根目录中的 LICENSE-MIT 和 LICENSE-APACHE 文件。
////
//// 不得利用本项目从事危害国家安全、扰乱社会秩序、侵犯他人合法权益等法律法规禁止的活动！任何基于本项目二次开发而产生的一切法律纠纷和责任，我们不承担任何责任！

//namespace Admin.NET.Core;

///// <summary>
///// 系统租户轮播图表
///// </summary>
//[SugarTable(null, "系统租户轮播图表")]
//[SysTable]
//public partial class SysTenantCarousel : EntityBaseId
//{
//    /// <summary>
//    /// 租户Id
//    /// </summary>
//    [SugarColumn(ColumnDescription = "租户Id")]
//    public long TenantId { get; set; }

//    ///// <summary>
//    ///// 文件Id
//    ///// </summary>
//    //[SugarColumn(ColumnDescription = "文件Id")]
//    //public long? FileId { get; set; }

//    /// <summary>
//    /// 文件名称
//    /// </summary>
//    [SugarColumn(ColumnDescription = "文件名称", Length = 64), MaxLength(64)]
//    public string? FileName { get; set; }

//    /// <summary>
//    /// 文件路径
//    /// </summary>
//    [SugarColumn(ColumnDescription = "文件路径", Length = 256), MaxLength(256)]
//    public string? FilePath { get; set; }

//    /// <summary>
//    /// 排序
//    /// </summary>
//    [SugarColumn(ColumnDescription = "排序", DefaultValue = "100")]
//    public int OrderNo { get; set; } = 100;
//}