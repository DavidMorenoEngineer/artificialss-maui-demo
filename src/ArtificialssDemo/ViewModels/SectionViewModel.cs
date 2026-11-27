using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ArtificialssDemo.Models;
using ArtificialssDemo.Services;

namespace ArtificialssDemo.ViewModels;

/// <summary>Shared view model for the Portfolio / Software Solutions / Legal Advisory / Academy tabs.</summary>
public partial class SectionViewModel(ICatalogService catalog, INavigationService nav, string sectionKey) : BaseViewModel
{
    public ObservableCollection<Category> Categories { get; } = [];

    [ObservableProperty] private string _subtitle = string.Empty;
    [ObservableProperty] private string _seeAllText = string.Empty;

    [RelayCommand]
    async Task LoadAsync()
    {
        if (Categories.Count > 0) return;
        await RunBusyAsync(async () =>
        {
            var section = await catalog.GetSectionAsync(sectionKey);
            Title = section.Title;
            Subtitle = section.Subtitle;
            SeeAllText = section.SeeAllText;
            foreach (var c in section.Categories) Categories.Add(c);
        });
    }

    [RelayCommand]
    Task OpenCategoryAsync(Category c) => nav.GoToAsync(Routes.Category, Id(c.Id));

    [RelayCommand]
    Task SeeAllAsync() => nav.GoToAsync(Routes.Search);

    [RelayCommand]
    Task QuoteAsync() => nav.GoToAsync(Routes.QuoteRequest);
}
