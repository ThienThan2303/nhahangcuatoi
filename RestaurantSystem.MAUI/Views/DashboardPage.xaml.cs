using Microsoft.Extensions.DependencyInjection;
using RestaurantSystem.MAUI.ViewModels;
using RestaurantSystem.MAUI.Services;

namespace RestaurantSystem.MAUI.Views;

public partial class DashboardPage : ContentPage
{
    private bool _isMenuVisible = false;

    public DashboardPage()
    {
        InitializeComponent();
        // Lấy ViewModel từ DI Container
        var viewModel = MauiProgram.Current.Services.GetService<DashboardViewModel>();
        this.BindingContext = viewModel;
    }

    /// <summary>
    /// Gọi khi trang xuất hiện - cập nhật dữ liệu người dùng
    /// </summary>
    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is DashboardViewModel vm)
        {
            vm.LoadUserData();
            vm.StartTimeUpdate(); // Bắt đầu cập nhật thời gian
        }
    }

    /// <summary>
    /// Gọi khi trang biến mất - dừng cập nhật thời gian
    /// </summary>
    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        if (BindingContext is DashboardViewModel vm)
        {
            vm.StopTimeUpdate(); // Dừng cập nhật thời gian
        }
    }

    #region Avatar Menu Events

    /// <summary>
    /// Bấm vào avatar để hiển thị/ẩn menu
    /// </summary>
    private void OnAvatarTapped(object sender, TappedEventArgs e)
    {
        _isMenuVisible = !_isMenuVisible;
        UserMenuPopup.IsVisible = _isMenuVisible;
    }

    /// <summary>
    /// Đóng menu khi bấm ra ngoài
    /// </summary>
    private void CloseUserMenu()
    {
        if (_isMenuVisible)
        {
            _isMenuVisible = false;
            UserMenuPopup.IsVisible = false;
        }
    }

    /// <summary>
    /// Xem thông tin cá nhân
    /// </summary>
    private async void OnProfileClicked(object sender, EventArgs e)
    {
        CloseUserMenu();
        var profilePopup = new ProfilePopup(isEditMode: false);
        await Navigation.PushModalAsync(profilePopup);
    }

    /// <summary>
    /// Cập nhật thông tin cá nhân
    /// </summary>
    private async void OnUpdateProfileClicked(object sender, EventArgs e)
    {
        CloseUserMenu();
        var profilePopup = new ProfilePopup(isEditMode: true);
        await Navigation.PushModalAsync(profilePopup);
    }

    /// <summary>
    /// Đăng xuất
    /// </summary>
    private async void OnLogoutClicked(object sender, EventArgs e)
    {
        CloseUserMenu();

        bool confirm = await DisplayAlert("Xác nhận", "Bạn có chắc chắn muốn đăng xuất?", "Có", "Không");
        if (confirm)
        {
            if (BindingContext is DashboardViewModel vm)
            {
                vm.LogoutCommand.Execute(null);
            }
        }
    }

    #endregion

    #region Card Tap Events

    /// <summary>
    /// Chuyển sang trang Thực Đơn
    /// </summary>
    private async void OnMenuTapped(object sender, TappedEventArgs e)
    {
        try
        {
            var menuPage = MauiProgram.Current.Services.GetService<MenuPage>();
            if (menuPage != null)
            {
                await Navigation.PushAsync(menuPage);
            }
            else
            {
                await DisplayAlert("Thông báo", "Không thể tải trang Thực Đơn", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Lỗi", $"Lỗi khi chuyển trang: {ex.Message}", "OK");
        }
    }

    /// <summary>
    /// Chuyển sang trang Sơ Đồ Bàn
    /// </summary>
    private async void OnTableLayoutTapped(object sender, TappedEventArgs e)
    {
        await DisplayAlert("Thông báo", "Tính năng Sơ Đồ Bàn đang phát triển", "OK");
    }

    /// <summary>
    /// Chuyển sang trang Nhân Sự
    /// </summary>
    private async void OnStaffTapped(object sender, TappedEventArgs e)
    {
        await DisplayAlert("Thông báo", "Tính năng Nhân Sự đang phát triển", "OK");
    }

    /// <summary>
    /// Chuyển sang trang Báo Cáo
    /// </summary>
    private async void OnReportTapped(object sender, TappedEventArgs e)
    {
        await DisplayAlert("Thông báo", "Tính năng Báo Cáo đang phát triển", "OK");
    }

    /// <summary>
    /// Chuyển sang trang Thêm Món
    /// </summary>
    private async void OnAddFoodTapped(object sender, TappedEventArgs e)
    {
        await DisplayAlert("Thông báo", "Tính năng Thêm Món đang phát triển", "OK");
    }

    /// <summary>
    /// Chuyển sang trang Khuyến Mãi
    /// </summary>
    private async void OnPromotionTapped(object sender, TappedEventArgs e)
    {
        await DisplayAlert("Thông báo", "Tính năng Khuyến Mãi đang phát triển", "OK");
    }

    #endregion
}