using ArtificialssDemo.Services;
using ArtificialssDemo.ViewModels;

namespace ArtificialssDemo.Views;

/// <summary>One page layout reused by all four area tabs; each tab is a thin subclass.</summary>
public partial class SectionPage : ContentPage
{
    readonly SectionViewModel _vm;

    protected SectionPage(SectionViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
        ToolbarItems.Add(new ToolbarItem("Search", null, () => Shell.Current.GoToAsync(Routes.Search)));
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _vm.LoadCommand.Execute(null);
    }
}

public sealed class PortfolioPage(ICatalogService c, INavigationService n) : SectionPage(new SectionViewModel(c, n, "portfolio"));
public sealed class SoftwarePage(ICatalogService c, INavigationService n) : SectionPage(new SectionViewModel(c, n, "software"));
public sealed class LegalPage(ICatalogService c, INavigationService n) : SectionPage(new SectionViewModel(c, n, "legal"));
public sealed class AcademyPage(ICatalogService c, INavigationService n) : SectionPage(new SectionViewModel(c, n, "academy"));
