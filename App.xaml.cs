namespace BankingApp;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        UserAppTheme = AppTheme.Light;   // keeps text readable on the light cards, even in phone dark mode
    }

    protected override Window CreateWindow(IActivationState? activationState) => new(new AppShell());
}
