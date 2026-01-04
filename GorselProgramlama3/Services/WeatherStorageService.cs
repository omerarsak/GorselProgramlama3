using System.Text.Json;
using GorselProgramlama3.Models;
using Microsoft.Maui.Storage;

namespace GorselProgramlama3.Services;

public class WeatherStorageService
{
    private string FilePath
    {
        get
        {
            var uid = Session.RequireUid(); // METHOD
            return Path.Combine(FileSystem.AppDataDirectory, $"weather_{uid}.json");
        }
    }

    public async Task<List<WeatherCity>> LoadAsync()
    {
        if (!File.Exists(FilePath)) return new List<WeatherCity>();

        var json = await File.ReadAllTextAsync(FilePath);
        return JsonSerializer.Deserialize<List<WeatherCity>>(json) ?? new List<WeatherCity>();
    }

    public async Task SaveAsync(List<WeatherCity> cities)
    {
        var json = JsonSerializer.Serialize(cities);
        await File.WriteAllTextAsync(FilePath, json);
    }

    public static string NormalizeCity(string name)
        => name.Trim().ToLowerInvariant().Replace(' ', '-');
}
