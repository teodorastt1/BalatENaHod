using System.Diagnostics;
using BalatENaHod.Helpers;
using BalatENaHod.Models;
using Microsoft.AspNetCore.Mvc;

namespace BalatENaHod.Controllers;

public class HomeController : Controller
{
    // =========================
    // Question bank (Kahoot-style)
    // =========================
    private sealed record Q(string Text, (string Key, string Text)[] Options);


    private static readonly Dictionary<int, List<Q>> Bank = new()
    {
        [1] = new()
    {
        new Q(
            "Какво прави класът през първите 2 минути на часа?",
            [
                ("A", "Вади тетрадки"),
                ("B", "Седи мирно"),
                ("C", "Говори за всичко друго"),
                ("D", "Решава задачи"),
            ]),

        new Q(
            "Кое е най-трудното нещо за нашия клас?",
            [
                ("A", "Контролно"),
                ("B", "Ставане рано"),
                ("C", "Всичко"),
                ("D", "Домашните"),
            ]),

        new Q(
            "В кой час класът е най-тих?",
            [
                ("A", "Първи час"),
                ("B", "Контролно"),
                ("C", "Когато го няма"),
                ("D", "Само когато влезе класният"),
            ]),
    },

        [2] = new()
    {
        new Q(
            "Кой най-често казва „Не чухме“?",
            [
                ("A", "Първия чин"),
                ("B", "Последния чин"),
                ("C", "Учителят"),
                ("D", "Всички едновременно"),
            ]),

        new Q(
            "Как започват повечето часове?",
            [
                ("A", "С тишина"),
                ("B", "С мотивация"),
                ("C", "С „Айде, седнете!“"),
                ("D", "С тест"),
            ]),

        new Q(
            "Кое е НАЙ-честото извинение за закъснение?",
            [
                ("A", "Ходихме да ядем"),
                ("B", "Алармата"),
                ("C", "„Не можах да намеря място за паркиране“"),
                ("D", "Всичките по ред"),
            ]),
    },

        [3] = new()
    {
        new Q(
            "Кой е най-вероятно да влезе без тетрадка?",
            [
                ("A", "Отличникът"),
                ("B", "Онзи, дето „всичко знае“"),
                ("C", "Новият ученик"),
                ("D", "Никой (лъжа)"),
            ]),

        new Q(
            "Как реагира класът при контролно?",
            [
                ("A", "Радост"),
                ("B", "Тишина"),
                ("C", "Колективен стрес"),
                ("D", "Бягство"),
            ]),

        new Q(
            "Кой най-често казва „Спокойно, лесно е“?",
            [
                ("A", "Учителят"),
                ("B", "Някой, който вече е преписал"),
                ("C", "Най-умният"),
                ("D", "Никой"),
            ]),

        new Q(
            "Как бихме описали този клас с една дума?",
            [
                ("A", "Тих"),
                ("B", "Обикновен"),
                ("C", "Незабравим"),
                ("D", "Скучен"),
            ]),

    },
        [4] = new()
{
    new Q(
        "Какво прави програмистът първо, когато кодът не работи?",
        [
            ("A", "Проверява логиката"),
            ("B", "Чете грешката"),
            ("C", "Рестартира Visual Studio"),
            ("D", "Търси в StackOverflow"),
        ]),

    new Q(
        "Какво означава 'Ще го оправя за 5 минути'?",
        [
            ("A", "5 минути"),
            ("B", "30 минути"),
            ("C", "2 часа"),
            ("D", "Утре"),
        ]),

    new Q(
        "Кое е най-страшното нещо за програмист?",
        [
            ("A", "Bug"),
            ("B", "Deadline"),
            ("C", "Merge conflict"),
            ("D", "Работи на моя компютър"),
        ]),

    new Q(
        "В кой месец е роден нашият класен?",
        [
            ("A", "Май"),
            ("B", "Юни"),
            ("C", "Юли"),
            ("D", "Август"),
        ]),

    new Q(
        "Къде е направена тази снимка?",
        [
            ("A", "На Витоша"),
            ("B", "На Пчелина"),
            ("C", "На морето"),
            ("D", "В училище"),
        ]),
},
    };

    // =========================
    // BASIC PAGES
    // =========================
    public IActionResult Index()
    {
        return View("Danger");
    }

    [HttpPost]
    public IActionResult Reset()
    {
        SessionGameState.Reset(HttpContext);
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Levels()
    {
        var state = SessionGameState.Get(HttpContext);
        var levels = BuildLevels(state);
        ViewBag.State = state;
        return View(levels);
    }

    // =========================
    // KAHOOT-STYLE LEVEL
    // =========================
    public IActionResult Level(int id)
    {
        var state = SessionGameState.Get(HttpContext);

        if (id < 1 || id > 4)
            return RedirectToAction(nameof(Levels));

        if (id > state.MaxUnlockedLevel)
        {
            TempData["Toast"] = "🔒 Това ниво още е заключено.";
            return RedirectToAction(nameof(Levels));
        }

        var vm = BuildQuizVm(id, state);
        ViewBag.State = state;
        return View(vm);
    }
    [HttpPost]
    public IActionResult Level(QuizVm posted)
    {
        var state = SessionGameState.Get(HttpContext);

        var level = posted.Level;

        // валиден ли е level
        if (!Bank.ContainsKey(level))
            return RedirectToAction(nameof(Levels));

        var total = Bank[level].Count;

        // взимаме текущия индекс от session state (НЕ от posted)
        var qIndex = GetQIndex(state, level);

        // ако е извън диапазон -> обратно към Levels
        if (qIndex < 0) qIndex = 0;
        if (qIndex >= total)
            return RedirectToAction(nameof(Levels));

        // НЯМА вярно/грешно, НЯМА точки -> просто минаваме нататък
        SetQIndex(state, level, qIndex + 1);
        SessionGameState.Set(HttpContext, state);

        // ако е бил последният въпрос -> приключваме нивото и отключваме следващото
        if (qIndex + 1 >= total)
        {
            state.CurrentLevel = level;
            state.MaxUnlockedLevel = Math.Max(state.MaxUnlockedLevel, level);

            if (level < 4)
                state.MaxUnlockedLevel = Math.Max(state.MaxUnlockedLevel, level + 1);

            SessionGameState.Set(HttpContext, state);

            // финал след ниво 4
            if (level == 4)
                return RedirectToAction(nameof(ReadyForProm));

            return RedirectToAction(nameof(Levels));
        }

        // иначе -> следващ въпрос в същото ниво
        return RedirectToAction(nameof(Level), new { id = level });
    }

    // =========================
    // FINAL SCREENS
    // =========================
    public IActionResult ReadyForProm()
    {
        var state = SessionGameState.Get(HttpContext);

        if (state.MaxUnlockedLevel < 4)
            return RedirectToAction(nameof(Levels));

        ViewBag.State = state;
        return View();
    }

    public IActionResult GoOutside()
    {
        var state = SessionGameState.Get(HttpContext);

        if (state.MaxUnlockedLevel < 3)
            return RedirectToAction(nameof(Levels));

        ViewBag.State = state;
        return View();
    }

    // Kept for optional printing, but not in the main flow anymore
    public IActionResult Invitation()
    {
        var state = SessionGameState.Get(HttpContext);

        if (state.MaxUnlockedLevel < 4)
        {
            TempData["Toast"] = "Още не си победил финалния бос 🙂";
            return RedirectToAction(nameof(Levels));
        }

        ViewBag.State = state;
        return View();
    }

    // =========================
    // SETTINGS
    // =========================
    public IActionResult Settings()
    {
        var state = SessionGameState.Get(HttpContext);
        ViewBag.State = state;
        return View(state);
    }

    [HttpPost]
    public IActionResult Settings(GameState input)
    {
        var state = SessionGameState.Get(HttpContext);

        // keep gameplay fields
        state.ClassName = string.IsNullOrWhiteSpace(input.ClassName) ? state.ClassName : input.ClassName.Trim();
        state.TeacherName = string.IsNullOrWhiteSpace(input.TeacherName) ? state.TeacherName : input.TeacherName.Trim();
        state.PromPlace = string.IsNullOrWhiteSpace(input.PromPlace) ? state.PromPlace : input.PromPlace.Trim();
        state.Motto = string.IsNullOrWhiteSpace(input.Motto) ? state.Motto : input.Motto.Trim();
        state.PromDate = input.PromDate;

        SessionGameState.Set(HttpContext, state);
        TempData["Toast"] = "✅ Запазено.";
        return RedirectToAction(nameof(Levels));
    }

    // =========================
    // ERROR
    // =========================
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    // =========================
    // Helpers
    // =========================
    private static List<LevelVm> BuildLevels(GameState state)
    {
        var definitions = new List<LevelVm>
        {
            new() { Level = 1, Title = "Ниво 1: Първа година", Description = "Kahoot загрявка: срокове, кафета и първи runtime errors.", RequiredPoints = 0 },
            new() { Level = 2, Title = "Ниво 2: Изпити", Description = "Бързи въпроси, бързи решения.", RequiredPoints = 0 },
            new() { Level = 3, Title = "Ниво 3: Финален бос", Description = "Последният рунд преди големия момент.", RequiredPoints = 0 },
            new() { Level = 4, Title = "Ниво 4: Програмистки мемета", Description = "Debug, StackOverflow и смешки + 2 снимки.", RequiredPoints = 0 },
        };

        foreach (var l in definitions)
        {
            l.IsUnlocked = l.Level <= state.MaxUnlockedLevel;
            l.IsCompleted = state.MaxUnlockedLevel > l.Level;
            l.EarnedPoints = state.Points;
        }

        return definitions;
    }

    private static QuizVm BuildQuizVm(int level, GameState state)
    {
        var qIndex = GetQIndex(state, level);
        var total = Bank[level].Count;

        if (qIndex >= total)
        {
            return new QuizVm
            {
                Level = level,
                QuestionIndex = total,
                TotalQuestions = total,
                IsFinished = true,
                CorrectSoFar = GetCorrect(state, level),
                Question = "Нивото е завършено!",
                Options = new()
            };
        }

        var q = Bank[level][qIndex];
        return new QuizVm
        {
            Level = level,
            QuestionIndex = qIndex,
            TotalQuestions = total,
            Seconds = 60,
            CorrectSoFar = GetCorrect(state, level),
            Question = q.Text,
            Options = q.Options.ToList(),
        };
    }

    private static int GetQIndex(GameState s, int level) => level switch
    {
        1 => s.L1Q,
        2 => s.L2Q,
        3 => s.L3Q,
        4 => s.L4Q,
        _ => 0
    };

    private static void SetQIndex(GameState s, int level, int value)
    {
        switch (level)
        {
            case 1: s.L1Q = value; break;
            case 2: s.L2Q = value; break;
            case 3: s.L3Q = value; break;
            case 4: s.L4Q = value; break;
        }
    }

    private static int GetCorrect(GameState s, int level) => level switch
    {
        1 => s.L1Correct,
        2 => s.L2Correct,
        3 => s.L3Correct,
        4 => s.L4Correct,
        _ => 0
    };

    private static void IncCorrect(GameState s, int level)
    {
        switch (level)
        {
            case 1: s.L1Correct++; break;
            case 2: s.L2Correct++; break;
            case 3: s.L3Correct++; break;
            case 4: s.L4Correct++; break;

        }
    }
}
