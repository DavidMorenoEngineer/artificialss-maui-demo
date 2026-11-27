using ArtificialssDemo.ViewModels;

namespace ArtificialssDemo.Views;

public partial class CategoryPage : ContentPage
{
    public CategoryPage(CategoryViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
