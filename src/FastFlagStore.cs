using System.Text.Json;

namespace FishstrapHelpers;

public static class FastFlagStore
{
    public static Dictionary<string, object> Load(string path) =>
        JsonSerializer.Deserialize<Dictionary<string, object>>(File.ReadAllText(path)) ?? new();
}
