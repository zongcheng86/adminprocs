namespace Admin.NET.Core.Ai.Models;

/// <summary>
/// LLM请求体
/// </summary>
public class LLMInputBody {
    public string Model { get; set; }
    public List<LLMInputMessage> Messages { get; set; }
}

/// <summary>
/// LLM请求体消息
/// </summary>
public class LLMInputMessage {
    /// <summary>
    /// 角色，system、user、assistant
    /// </summary>
    public string Role { get; set; }
    /// <summary>
    /// 内容
    /// </summary>
    public string Content { get; set; }
}


