using System.Text.Json;
using Cse210.Prove.Develop05.Models;
using Cse210.Prove.Develop05.Services;

namespace Cse210.Prove.Develop05.Utilities;

/// <summary>Converts the score and goals to and from JSON.</summary>
public static class Serializer
{
    private static readonly JsonSerializerOptions Options = new JsonSerializerOptions
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    };

    public static string ToJson(GoalService service)
    {
        var data = new SaveData(service.Score, service.Goals.ToList());
        return JsonSerializer.Serialize(data, Options);
    }

    /// <exception cref="FormatException">The text is not a valid goal file.</exception>
    public static GoalService FromJson(string json)
    {
        try
        {
            SaveData data = JsonSerializer.Deserialize<SaveData>(json, Options)
                ?? throw new FormatException("The goal file is empty.");
            return new GoalService(data.Score, data.Goals ?? new List<GoalBase>());
        }
        catch (Exception ex) when (ex is JsonException or ArgumentException or NotSupportedException)
        {
            throw new FormatException($"The goal file is not valid: {ex.Message}", ex);
        }
    }

    private sealed record SaveData(int Score, List<GoalBase>? Goals);
}
