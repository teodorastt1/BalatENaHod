namespace BalatENaHod.Models;

public sealed class LevelVm
{
    public int Level { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public int RequiredPoints { get; set; }
    public int EarnedPoints { get; set; }
    public bool IsUnlocked { get; set; }
    public bool IsCompleted { get; set; }
}
