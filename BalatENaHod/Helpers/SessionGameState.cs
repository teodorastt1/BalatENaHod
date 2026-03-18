using System.Text.Json;
using BalatENaHod.Models;

namespace BalatENaHod.Helpers;

public static class SessionGameState
{
    private const string Key = "GAME_STATE";

    public static GameState Get(HttpContext ctx)
    {
        var json = ctx.Session.GetString(Key);
        if (string.IsNullOrWhiteSpace(json))
        {
            var created = GameState.NewDefault();
            Set(ctx, created);
            return created;
        }

        try
        {
            return JsonSerializer.Deserialize<GameState>(json) ?? GameState.NewDefault();
        }
        catch
        {
            var created = GameState.NewDefault();
            Set(ctx, created);
            return created;
        }
    }

    public static void Set(HttpContext ctx, GameState state)
    {
        var json = JsonSerializer.Serialize(state, new JsonSerializerOptions
        {
            WriteIndented = false
        });
        ctx.Session.SetString(Key, json);
    }

    public static void Reset(HttpContext ctx) => ctx.Session.Remove(Key);
}
