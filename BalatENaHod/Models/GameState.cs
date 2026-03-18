namespace BalatENaHod.Models;

public sealed class GameState
{
    // NOTE: No "bug / patch" intro. The game starts immediately.
    public int CurrentLevel { get; set; } = 0; // 0=start
    public int MaxUnlockedLevel { get; set; } = 1; // Level 1 unlocked by default
    public int Points { get; set; } = 0;

    // Kahoot-style progress per level (stored in Session; no DB)
    public int L1Q { get; set; } = 0;
    public int L2Q { get; set; } = 0;
    public int L3Q { get; set; } = 0;
    public int L4Q { get; set; }

    public int L1Correct { get; set; } = 0;
    public int L2Correct { get; set; } = 0;
    public int L3Correct { get; set; } = 0;
    public int L4Correct { get; set; } = 0;

    // Defaults (auto-filled)
    public string ClassName { get; set; } = "12 г (Програмисти)";
    public string TeacherName { get; set; } = "Турхан Сюлейманов";

    public DateOnly PromDate { get; set; } = new DateOnly(2026, 5, 25);
    public string PromPlace { get; set; } = "Хотела";

    public string Motto { get; set; } = "Балът е на ход!";

    public static GameState NewDefault() => new();
}
