using Cse210.Prove.Develop05.Utilities;

namespace Cse210.Prove.Develop05.Services;

/// <summary>Saves and loads goals as a JSON file.</summary>
public class FileService
{
    public void Save(string path, GoalService service)
    {
        File.WriteAllText(path, Serializer.ToJson(service));
    }

    /// <exception cref="FileNotFoundException">The file does not exist.</exception>
    /// <exception cref="FormatException">The file is not a valid goal file.</exception>
    public GoalService Load(string path)
    {
        return Serializer.FromJson(File.ReadAllText(path));
    }
}
