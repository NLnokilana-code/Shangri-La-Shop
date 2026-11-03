using BankingApp.Views;

namespace BankingApp;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(Routes.Catalogue, typeof(CataloguePage));
        Routing.RegisterRoute(Routes.Details, typeof(ProductDetailsPage));
        Routing.RegisterRoute(Routes.Cart, typeof(CartPage));
    }
}
