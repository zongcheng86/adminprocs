namespace Admin.NET.Core.Ai.Services.Chat.Dto;

public class ChatOutput
{
    /// <summary>
    /// 唯一标识
    /// </summary>
    public string? UniqueToken { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string? Note { get; set; }

    /// <summary>
    /// 状态
    /// </summary>
    public bool State { get; set; } = true;

    /// <summary>
    /// 摘要
    /// </summary>
    public string? Summary { get; set; } = "";

    /// <summary>
    /// 摘要ID
    /// </summary>
    public long? SummaryId { get; set; }
}

