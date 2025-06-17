namespace Admin.NET.Core.Ai.Services.Chat.Dto;

/// <summary>
/// 模型列表输出
/// </summary>
public class ModelListOutput
{
    /// <summary>
    /// 模型列表
    /// </summary>
    public List<ModelListOutputItem> Models { get; set; }

    /// <summary>
    /// 厂商名称
    /// </summary>
    public string ProviderName { get; set; }

    /// <summary>
    /// 当前模型
    /// </summary>
    public string CurrentModel { get; set; }

    /// <summary>
    /// 用户是否可以切换模型
    /// </summary>
    public bool UserCanSwitchLLM { get; set; }
}

public class ModelListOutputItem
{
    /// <summary>
    /// 厂商名称
    /// </summary>
    public string ProviderName { get; set; }


    /// <summary>
    /// 模型名称
    /// </summary>
    public string ModelName { get; set; }


}
