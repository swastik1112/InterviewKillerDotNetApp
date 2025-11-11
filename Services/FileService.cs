using System.Text.Json;

namespace InterviewKillerDotNetApp.Services;

// File I/O Service → Saves data to JSON files
// Real-world: Used in Desktop apps, Config, Logging
public class FileService
{
    private readonly JsonSerializerOptions _options = new() { WriteIndented = true };

    // Generic Save → Works for any List<T>
    public async Task SaveAsync<T>(List<T> items, string fileName)
    {
        try
        {
            var json = JsonSerializer.Serialize(items, _options);
            await File.WriteAllTextAsync(fileName, json);
            Console.WriteLine($"Saved to {fileName}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Save failed: {ex.Message}");
        }
    }

    // Generic Load
    public async Task<List<T>> LoadAsync<T>(string fileName)
    {
        if (!File.Exists(fileName)) return new List<T>();
        var json = await File.ReadAllTextAsync(fileName);
        return JsonSerializer.Deserialize<List<T>>(json) ?? new List<T>();
    }
}