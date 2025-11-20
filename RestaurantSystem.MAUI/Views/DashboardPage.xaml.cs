using Microsoft.Extensions.DependencyInjection;
using RestaurantSystem.MAUI.ViewModels;

namespace RestaurantSystem.MAUI.Views;

public partial class DashboardPage : ContentPage
{
    public DashboardPage()
    {
        InitializeComponent();

        // Lấy ViewModel từ DI
        var viewModel = MauiProgram.Current.Services.GetService<DashboardViewModel>();
        this.BindingContext = viewModel;
    }

    // 👇 THÊM HÀM NÀY: Để mỗi lần hiện trang là cập nhật lại Giờ và Tên
    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is DashboardViewModel vm)
        {
            vm.LoadUserData(); // Gọi hàm load dữ liệu
        }
    }

    // --- CÁC HÀM CHUYỂN TRANG (GIỮ NGUYÊN) ---
    private async void OnMenuTapped(object sender, TappedEventArgs e)
    {
        var menuPage = MauiProgram.Current.Services.GetService<MenuPage>();
        if (menuPage != null) await Navigation.PushAsync(menuPage);
    }

    private async void OnAddFoodTapped(object sender, TappedEventArgs e)
    {
        await DisplayAlert("Admin", "Tính năng Thêm Món đang phát triển", "OK");
    }

    private async void OnPromotionTapped(object sender, TappedEventArgs e)
    {
        await DisplayAlert("Thông báo", "Tính năng Khuyến Mãi đang phát triển", "OK");
    }
}