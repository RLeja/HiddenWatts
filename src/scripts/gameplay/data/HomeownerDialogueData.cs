using System.Collections.Generic;

namespace HiddenWatts.Scripts.Gameplay.Data;

public sealed class HomeownerDialogueData
{
    public string Question { get; init; } = "";
    public string Reply { get; init; } = "";
    public List<FollowUpQuestionData> FollowUps { get; init; } = new();
}
