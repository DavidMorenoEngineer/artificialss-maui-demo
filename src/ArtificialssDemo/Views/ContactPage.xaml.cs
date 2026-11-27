using ArtificialssDemo.ViewModels;

namespace ArtificialssDemo.Views;

public partial class ContactPage : ContentPage
{
    readonly ContactViewModel _vm;

    public ContactPage(ContactViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _vm.AppearingCommand.Execute(null);
    }
}
