using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ArtificialssDemo.Models;
using ArtificialssDemo.Services;

namespace ArtificialssDemo.ViewModels;

public partial class SearchViewModel(ICatalogService catalog, INavigationService nav) : BaseViewModel
{
    const string Hint = "Search products, services, legal guides and courses";

    public ObservableCollection<Offering> Results { get; } = [];
    public IReadOnlyList<string> Suggestions { get; } =
        ["Rust", "Residency", "Workshop", "Open Source", "Compose Multiplatform", "Live Beta", "MCP", "Due Diligence"];

    [ObservableProperty] private string _query = string.Empty;
    [ObservableProperty] private string _summary = Hint;

    CancellationTokenSource? _debounce;

    // Debounced live search as the user types.
    partial void OnQueryChanged(string value)
    {
        _debounce?.Cancel();
        _debounce = new CancellationTokenSource();
        var token = _debounce.Token;
        _ = Task.Delay(300, token).ContinueWith(async _ =>
        {
            if (!token.IsCancellationRequested)
                await MainThread.InvokeOnMainThreadAsync(SearchAsync);
        }, TaskScheduler.Default);
    }

    [RelayCommand]
    async Task SearchAsync()
    {
        var results = await catalog.SearchAsync(Query);
        Results.Clear();
        foreach (var r in results) Results.Add(r);
        Summary = string.IsNullOrWhiteSpace(Query) ? Hint : $"{Results.Count} result(s) for “{Query}”";
    }

    [RelayCommand] void UseSuggestion(string s) => Query = s;

    [RelayCommand]
    Task OpenOfferingAsync(Offering o) => nav.GoToAsync(Routes.OfferingDetail, Id(o.Id));
}
