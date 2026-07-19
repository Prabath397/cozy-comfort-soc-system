using System.Text.Json;
using CozyComfort.Api.Models;

namespace CozyComfort.Api.Services;

public sealed class JsonDataStore : IDataStore
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true
    };

    private readonly object _sync = new();
    private readonly string _filePath;

    public JsonDataStore(IWebHostEnvironment environment)
    {
        var dataFolder = Path.Combine(environment.ContentRootPath, "App_Data");
        Directory.CreateDirectory(dataFolder);
        _filePath = Path.Combine(dataFolder, "cozy-comfort-data.json");

        if (!File.Exists(_filePath))
        {
            Write(SeedData.Create());
        }
    }

    public AppData Read()
    {
        lock (_sync)
        {
            var json = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<AppData>(json, Options) ?? SeedData.Create();
        }
    }

    public void Write(AppData data)
    {
        lock (_sync)
        {
            var json = JsonSerializer.Serialize(data, Options);
            File.WriteAllText(_filePath, json);
        }
    }

}
