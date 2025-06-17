using Admin.NET.Core.Ai.Entitys;
using Admin.NET.Core.Ai.Enums;

namespace Admin.NET.Core.Ai.Services.DataBase.Dto;

public class DataActionInput
{
    public ChatActionEnums ActionType { get; set; }
    public LLMChatSummaryHistory Item { get; set; }
}

