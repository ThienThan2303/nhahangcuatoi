using RestaurantSystem.MAUI.ViewModels;
using System.Diagnostics.CodeAnalysis;

namespace RestaurantSystem.MAUI.Views;

public partial class LoginPage : ContentPage
{
    // Constructor nhận ViewModel từ DI
    public LoginPage([NotNull] LoginPageViewModel viewModel)
    {
        InitializeComponent();
        this.BindingContext = viewModel;
    }

    // Xử lý bật/tắt hiển thị mật khẩu
    private void OnTogglePasswordClicked(object sender, EventArgs e)
    {
        // 1. Đảo ngược trạng thái ẩn/hiện (QUAN TRỌNG: Phải có dòng này)
        txtPassword.IsPassword = !txtPassword.IsPassword;

        // 2. Đổi icon dựa trên trạng thái mới
        if (txtPassword.IsPassword)
        {
            // Nếu đang ẩn -> hiện icon mắt gạch (hoặc mắt đóng)
            btnTogglePassword.Source = "eye_hide.png";
        }
        else
        {
            // Nếu đang hiện -> hiện icon mắt mở
            btnTogglePassword.Source = "eye_show.png";
        }
    }

    // Xử lý quên mật khẩu
    private async void OnForgotPasswordTapped(object sender, TappedEventArgs e)
    {
        await DisplayAlert("Thông báo", "Tính năng đang phát triển!\nVui lòng liên hệ Quản lý để cấp lại mật khẩu.", "OK");
    }
}