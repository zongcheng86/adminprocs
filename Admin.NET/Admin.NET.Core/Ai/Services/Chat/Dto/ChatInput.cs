namespace Admin.NET.Core.Ai.Services.Chat.Dto;

public class ChatInput
{
    /// <summary>
    /// 摘要id
    /// </summary>
    public long SummaryId { get; set; }
    /// <summary>
    /// 摘要
    /// </summary>
    public string? Summary { get; set; }
    /// <summary>
    /// 摘要唯一标识
    /// </summary>
    public string? UniqueToken { get; set; } = "";
    /// <summary>
    /// 消息
    /// </summary>
    public string Message { get; set; }

    /// <summary>
    /// 厂商名称
    /// </summary>
    public string ProviderName { get; set; }


    /// <summary>
    /// 模型id
    /// </summary>
    public string ModelId { get; set; }
    /// <summary>
    /// 深度思考
    /// </summary>
    public bool DeepThinking { get; set; } = false;
}

