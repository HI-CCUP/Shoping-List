using ShoppingList.Models;

namespace ShoppingList.Services;

public interface DataService
{
    AppData LoadData();
    void SaveData(AppData data);
    Task<string?> ExportToFileAsync(AppData data);
    Task<AppData?> ImportFromFileAsync();
}