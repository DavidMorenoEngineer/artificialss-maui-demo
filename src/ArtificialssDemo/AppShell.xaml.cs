using ArtificialssDemo.Services;
using ArtificialssDemo.Views;

namespace ArtificialssDemo;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Pushed (non-tab) routes. Shell resolves the pages through DI.
        Routing.RegisterRoute(Routes.Category, typeof(CategoryPage));
        Routing.RegisterRoute(Routes.OfferingDetail, typeof(OfferingDetailPage));
        Routing.RegisterRoute(Routes.Search, typeof(SearchPage));
        Routing.RegisterRoute(Routes.Contact, typeof(ContactPage));
        Routing.RegisterRoute(Routes.QuoteRequest, typeof(QuoteRequestPage));
    }
}
