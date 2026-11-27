using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Input;
using ArtificialssDemo.Models;
using ArtificialssDemo.Services;

namespace ArtificialssDemo.ViewModels;

public partial class HomeViewModel(ICatalogService catalog, INavigationService nav) : BaseViewModel
{
    public ObservableCollection<Pillar> LabPillars { get; } = [];
    public ObservableCollection<Offering> FeaturedPortfolio { get; } = [];
    public ObservableCollection<PromoTile> Explore { get; } = [];
    public ObservableCollection<Pillar> WhoWeAre { get; } = [];

    bool _loaded;

    [RelayCommand]
    async Task LoadAsync()
    {
        if (_loaded) return;
        await RunBusyAsync(async () =>
        {
            Fill(LabPillars, await catalog.GetLabPillarsAsync());
            Fill(FeaturedPortfolio, await catalog.GetFeaturedPortfolioAsync());
            Fill(Explore, await catalog.GetExploreTilesAsync());
            Fill(WhoWeAre, await catalog.GetWhoWeAreAsync());
            _loaded = true;
        });
    }

    static void Fill<T>(ObservableCollection<T> target, IEnumerable<T> items)
    {
        target.Clear();
        foreach (var i in items) target.Add(i);
    }

    [RelayCommand]
    Task OpenTileAsync(PromoTile tile) => tile.CategoryId is { } id
        ? nav.GoToAsync(Routes.Category, Id(id))
        : nav.AlertAsync(tile.Title, tile.Description);

    [RelayCommand]
    Task OpenOfferingAsync(Offering o) => nav.GoToAsync(Routes.OfferingDetail, Id(o.Id));

    [RelayCommand] Task OpenPortfolioAsync() => nav.GoToAsync(Routes.PortfolioTab);
    [RelayCommand] Task OpenSoftwareAsync() => nav.GoToAsync(Routes.SoftwareTab);
    [RelayCommand] Task OpenLegalAsync() => nav.GoToAsync(Routes.LegalTab);
    [RelayCommand] Task OpenAcademyAsync() => nav.GoToAsync(Routes.AcademyTab);
    [RelayCommand] Task SearchAsync() => nav.GoToAsync(Routes.Search);
    [RelayCommand] Task ContactAsync() => nav.GoToAsync(Routes.Contact);
    [RelayCommand] Task QuoteAsync() => nav.GoToAsync(Routes.QuoteRequest);
}
