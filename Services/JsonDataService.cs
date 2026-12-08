using System.Text.Json;
using ShoppingList.Models;

namespace ShoppingList.Services;

public class JsonDataService : DataService
{
    private readonly string _filePath = Path.Combine(FileSystem.AppDataDirectory, "shopping_data.json");
    private readonly JsonSerializerOptions _options = new() { WriteIndented = true };
    private AppData? _cachedData;

    public AppData LoadData()
    {
        if (_cachedData != null)
            return _cachedData;

        try
        {
            if (!File.Exists(_filePath))
            {
                _cachedData = CreateDefaultData();
                Normalize(_cachedData);
                SaveDataInternal(_cachedData);
                return _cachedData;
            }

            var json = File.ReadAllText(_filePath);
            var data = JsonSerializer.Deserialize<AppData>(json, _options) ?? CreateDefaultData();
            Normalize(data);

            _cachedData = data;
            return _cachedData;
        }
        catch
        {
            _cachedData = CreateDefaultData();
            Normalize(_cachedData);
            return _cachedData;
        }
    }

    public void SaveData(AppData data)
    {
        Normalize(data);
        SaveDataInternal(data);
    }

    private void SaveDataInternal(AppData data)
    {
        _cachedData = data;

        var dir = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            Directory.CreateDirectory(dir);

        var json = JsonSerializer.Serialize(_cachedData, _options);
        File.WriteAllText(_filePath, json);
    }

    public async Task<string?> ExportToFileAsync(AppData data)
    {
        Normalize(data);
        var exportPath = Path.Combine(FileSystem.CacheDirectory, $"lista_zakupow_{DateTime.Now:yyyyMMdd_HHmm}.json");
        var json = JsonSerializer.Serialize(data, _options);

        await File.WriteAllTextAsync(exportPath, json);

        await Share.Default.RequestAsync(new ShareFileRequest
        {
            Title = "Udostępnij listę zakupów",
            File = new ShareFile(exportPath)
        });

        return exportPath;
    }

    public async Task<AppData?> ImportFromFileAsync()
    {
        var customFileType = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
        {
            { DevicePlatform.WinUI, new[] { ".json" } },
            { DevicePlatform.Android, new[] { "application/json" } },
            { DevicePlatform.iOS, new[] { "public.json" } },
            { DevicePlatform.MacCatalyst, new[] { "public.json" } }
        });

        var result = await FilePicker.Default.PickAsync(new PickOptions
        {
            PickerTitle = "Wybierz plik listy zakupów (.json)",
            FileTypes = customFileType
        });

        if (result == null)
            return null;

        try
        {
            await using var stream = await result.OpenReadAsync();
            var imported = await JsonSerializer.DeserializeAsync<AppData>(stream, _options);
            if (imported == null)
                return null;

            Normalize(imported);
            _cachedData = imported;
            return imported;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static void Normalize(AppData data)
    {
        data.Categories = data.Categories
            .Where(c => !string.IsNullOrWhiteSpace(c))
            .Select(c => c.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        data.Stores = data.Stores
            .Where(s => !string.IsNullOrWhiteSpace(s))
            .Select(s => s.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    private static AppData CreateDefaultData() => new()
    {
        Categories = new List<string> { "Nabiał", "Warzywa i owoce", "Pieczywo", "Chemia", "Elektronika", "Inne" },
        Stores = new List<string> { "Dowolny", "Biedronka", "Lidl", "Stokrotka", "Rossmann", "Selgros", "Żabka", "Inny" },
        Products = new List<ProductItem>(),
        Recipes = new List<Recipe>
        {
            new()
            {
                Title = "Naleśniki",
                Description = "Szybkie naleśniki na śniadanie dla 4 osób.",
                Ingredients = new List<RecipeIngredient>
                {
                    new() { Name = "Mleko 3,2%", Quantity = 0.5, Unit = "l.", CategoryName = "Nabiał" },
                    new() { Name = "Jajka", Quantity = 2, Unit = "szt.", CategoryName = "Nabiał" },
                    new() { Name = "Mąka pszenna", Quantity = 0.3, Unit = "kg.", CategoryName = "Inne" }
                }
            },
            new()
            {
                Title = "Sałatka grecka",
                Description = "Świeża sałatka z serem feta i warzywami.",
                Ingredients = new List<RecipeIngredient>
                {
                    new() { Name = "Pomidory", Quantity = 0.5, Unit = "kg.", CategoryName = "Warzywa i owoce" },
                    new() { Name = "Ogórek zielony", Quantity = 2, Unit = "szt.", CategoryName = "Warzywa i owoce" },
                    new() { Name = "Ser feta", Quantity = 1, Unit = "szt.", CategoryName = "Nabiał" }
                }
            }
        }
    };
}