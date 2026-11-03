using BankingApp.Services;
using BankingApp.ViewModels;
using BankingApp.Views;
using Microsoft.Extensions.Logging;

namespace BankingApp;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();

        // One shared database and one shared "who is shopping" object
        builder.Services.AddSingleton<StoreDatabase>();
        builder.Services.AddSingleton<AppSession>();

        // View models
        builder.Services.AddTransient<CustomersViewModel>();
        builder.Services.AddTransient<CatalogueViewModel>();
        builder.Services.AddTransient<ProductDetailsViewModel>();
        builder.Services.AddTransient<CartViewModel>();

        // Pages
        builder.Services.AddTransient<CustomersPage>();
        builder.Services.AddTransient<CataloguePage>();
        builder.Services.AddTransient<ProductDetailsPage>();
        builder.Services.AddTransient<CartPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif
        return builder.Build();
    }
}
