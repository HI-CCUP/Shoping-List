using Microsoft.Extensions.Logging;
using ShoppingList.Services;
using ShoppingList.ViewModels;
using ShoppingList.Views;

namespace ShoppingList;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

		builder.Services.AddSingleton<DataService, JsonDataService>();
		builder.Services.AddSingleton<MauiAlertService>();


		builder.Services.AddTransient<MainViewModel>();
		builder.Services.AddTransient<StoreListViewModel>();
		builder.Services.AddTransient<RecipesViewModel>();

		builder.Services.AddTransient<MainPage>();
		builder.Services.AddTransient<StoreListPage>();
		builder.Services.AddTransient<RecipesPage>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
