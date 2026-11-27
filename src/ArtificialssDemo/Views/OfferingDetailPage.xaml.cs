using ArtificialssDemo.ViewModels;

namespace ArtificialssDemo.Views;

public partial class OfferingDetailPage : ContentPage
{
    public OfferingDetailPage(OfferingDetailViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
