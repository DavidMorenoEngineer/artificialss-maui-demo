namespace ArtificialssDemo;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        // Follows the system theme: every color token has a light and a dark value (AppThemeBinding).
    }

    protected override Window CreateWindow(IActivationState? activationState) => new(new AppShell());
}
