using System.Text.Json;
using PersonalAssistance.Tasks;

namespace PersonalAssistance.Services;

/// <summary>Saves and loads tasks as JSON.</summary>
public static class TaskStore
{
    private static readonly JsonSerializerOptions Options = new JsonSerializerOptions
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    };

    public static string ToJson(IEnumerable<ScheduledTask> tasks) =>
        JsonSerializer.Serialize(tasks.ToList(), Options);

    /// <exception cref="FormatException">The text is not a valid task list.</exception>
    public static List<ScheduledTask> FromJson(string json)
    {
        try
        {
            return JsonSerializer.Deserialize<List<ScheduledTask>>(json, Options) ?? new List<ScheduledTask>();
        }
        catch (Exception ex) when (ex is JsonException or ArgumentException or NotSupportedException)
        {
            throw new FormatException($"The task file is not valid: {ex.Message}", ex);
        }
    }

    public static void Save(string path, IEnumerable<ScheduledTask> tasks) => File.WriteAllText(path, ToJson(tasks));

    public static List<ScheduledTask> Load(string path) => FromJson(File.ReadAllText(path));
}
