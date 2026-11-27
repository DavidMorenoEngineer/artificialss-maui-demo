using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ArtificialssDemo.Models;
using ArtificialssDemo.Services;

namespace ArtificialssDemo.ViewModels;

/// <summary>Detail of a product, service, guide or course, with "add to project brief".</summary>
public partial class OfferingDetailViewModel(ICatalogService catalog, IProjectBriefService brief, INavigationService nav)
    : BaseViewModel, IQueryAttributable
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(BriefButtonText))]
    private Offering? _offering;

    [ObservableProperty] private Category? _category;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(BriefButtonText))]
    private bool _isInBrief;

    [ObservableProperty] private string _briefSummary = string.Empty;

    public string BriefButtonText => IsInBrief ? "✓ In your project brief" : "Add to project brief";

    public async void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("id", out var v) && v is string id)
            await RunBusyAsync(async () =>
            {
                Offering = await catalog.GetOfferingAsync(id);
                if (Offering is not null) Category = await catalog.GetCategoryAsync(Offering.CategoryId);
                Title = Offering?.Kind ?? "Details";
                RefreshBrief();
            });
    }

    void RefreshBrief()
    {
        IsInBrief = Offering is not null && brief.Contains(Offering.Id);
        BriefSummary = brief.Count == 1 ? "1 item in your brief" : $"{brief.Count} items in your brief";
    }

    [RelayCommand]
    void ToggleBrief()
    {
        if (Offering is null) return;
        if (IsInBrief) brief.Remove(Offering.Id);
        else brief.Add(Offering);
        RefreshBrief();
    }

    [RelayCommand]
    Task RequestQuoteAsync()
    {
        if (Offering is not null) brief.Add(Offering);
        return nav.GoToAsync(Routes.QuoteRequest);
    }

    [RelayCommand]
    Task OpenWebsiteAsync() => Offering?.Url is { } url ? nav.OpenUrlAsync(url) : Task.CompletedTask;

    [RelayCommand]
    Task OpenCategoryAsync() => Category is null ? Task.CompletedTask : nav.GoToAsync(Routes.Category, Id(Category.Id));
}
