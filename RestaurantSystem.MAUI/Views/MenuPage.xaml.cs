using RestaurantSystem.MAUI.ViewModels;

namespace RestaurantSystem.MAUI.Views;

public partial class MenuPage : ContentPage
{
    public MenuPage(MenuPageViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}