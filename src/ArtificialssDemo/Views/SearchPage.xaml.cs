using ArtificialssDemo.ViewModels;

namespace ArtificialssDemo.Views;

public partial class SearchPage : ContentPage
{
    public SearchPage(SearchViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        Bar.Focus();
    }
}
