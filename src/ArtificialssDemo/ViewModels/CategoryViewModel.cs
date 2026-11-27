using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ArtificialssDemo.Models;
using ArtificialssDemo.Services;

namespace ArtificialssDemo.ViewModels;

public partial class CategoryViewModel(ICatalogService catalog, INavigationService nav) : BaseViewModel, IQueryAttributable
{
    public ObservableCollection<Offering> Offerings { get; } = [];

    [ObservableProperty] private Category? _category;

    public async void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("id", out var v) && v is string id)
            await LoadAsync(id);
    }

    async Task LoadAsync(string id) => await RunBusyAsync(async () =>
    {
        Category = await catalog.GetCategoryAsync(id);
        Title = Category?.Title ?? "Category";
        Offerings.Clear();
        foreach (var o in await catalog.GetOfferingsAsync(id)) Offerings.Add(o);
    });

    [RelayCommand]
    Task OpenOfferingAsync(Offering o) => nav.GoToAsync(Routes.OfferingDetail, Id(o.Id));
}
