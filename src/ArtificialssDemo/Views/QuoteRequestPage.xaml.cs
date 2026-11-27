using ArtificialssDemo.Models;
using ArtificialssDemo.ViewModels;

namespace ArtificialssDemo.Views;

public partial class QuoteRequestPage : ContentPage
{
    readonly QuoteRequestViewModel _vm;

    public QuoteRequestPage(QuoteRequestViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _vm.AppearingCommand.Execute(null);
    }

    // Tapping the label toggles its checkbox, like a <label for> on the web form (pure view concern).
    void OnServiceLabelTapped(object? sender, TappedEventArgs e)
    {
        if (sender is BindableObject { BindingContext: SelectableService s }) s.IsSelected = !s.IsSelected;
    }
}
