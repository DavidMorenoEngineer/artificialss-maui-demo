using Microsoft.Extensions.Logging;
using ArtificialssDemo.Services;
using ArtificialssDemo.ViewModels;
using ArtificialssDemo.Views;

namespace ArtificialssDemo;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();

        // Services — swap MockCatalogService for an HTTP client without touching any view model.
        builder.Services.AddSingleton<ICatalogService, MockCatalogService>();
        builder.Services.AddSingleton<IProjectBriefService, InMemoryProjectBriefService>();
        builder.Services.AddSingleton<INavigationService, ShellNavigationService>();

        // Tabs (singleton: keep state while switching tabs)
        builder.Services.AddSingleton<HomeViewModel>().AddSingleton<HomePage>();
        builder.Services.AddSingleton<PortfolioPage>();
        builder.Services.AddSingleton<SoftwarePage>();
        builder.Services.AddSingleton<LegalPage>();
        builder.Services.AddSingleton<AcademyPage>();

        // Pushed pages (transient: fresh per navigation)
        builder.Services.AddTransient<CategoryViewModel>().AddTransient<CategoryPage>();
        builder.Services.AddTransient<OfferingDetailViewModel>().AddTransient<OfferingDetailPage>();
        builder.Services.AddTransient<SearchViewModel>().AddTransient<SearchPage>();
        builder.Services.AddTransient<ContactViewModel>().AddTransient<ContactPage>();
        builder.Services.AddTransient<QuoteRequestViewModel>().AddTransient<QuoteRequestPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif
        return builder.Build();
    }
}
