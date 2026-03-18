using System.ComponentModel.DataAnnotations;

namespace BalatENaHod.Models;

public sealed class QuizVm
{
    public int Level { get; set; }

    // Kahoot-style
    public int QuestionIndex { get; set; } // 0-based
    public int TotalQuestions { get; set; }
    public int Seconds { get; set; } = 60;

    public int CorrectSoFar { get; set; }
    public bool IsFinished { get; set; }

    [Required(ErrorMessage = "Избери отговор.")]
    public string Answer { get; set; } = "";

    public string Question { get; set; } = "";

    // Exactly 4 options like Kahoot
    public List<(string Key, string Text)> Options { get; set; } = new();

    public string? Feedback { get; set; }
}
