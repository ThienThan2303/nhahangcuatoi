using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RestaurantSystem.MAUI.Models;
using RestaurantSystem.MAUI.Services;
using RestaurantSystem.MAUI.Views;

namespace RestaurantSystem.MAUI.ViewModels
{
    public partial class LoginPageViewModel : ObservableObject
    {
        private readonly AuthService _authService;

        [ObservableProperty]
        private string _username;

        [ObservableProperty]
        private string _password;

        [ObservableProperty]
        private bool _isBusy;

        public LoginPageViewModel(AuthService authService)
        {
            _authService = authService;
        }

        public bool CanLogin => !string.IsNullOrEmpty(Username) && !string.IsNullOrEmpty(Password) && !IsBusy;

        [RelayCommand(CanExecute = nameof(CanLogin))]
        private async Task Login()
        {
            IsBusy = true;
            LoginCommand.NotifyCanExecuteChanged();

            try
            {
                var request = new LoginRequest
                {
                    TenDangNhap = Username,
                    MatKhau = Password
                };

                var result = await _authService.Login(request);

                if (result.MaNV > 0)
                {
                    // 1. Thông báo thành công (Có thể bỏ nếu thấy phiền, hoặc giữ lại)
                    // await Application.Current.MainPage.DisplayAlert("Thành công!", $"Xin chào {result.HoTen}.", "OK");

                    // 2. CHUYỂN HƯỚNG SANG DASHBOARD
                    // Cách này thay thế hoàn toàn trang Login bằng trang Dashboard
                    // Người dùng bấm Back sẽ thoát app chứ không quay lại Login (đúng logic)
                    Application.Current.MainPage = new Views.DashboardPage();
                }
                else
                {
                    // ✅ SỬA TẠI ĐÂY
                    await Application.Current.MainPage.DisplayAlert("Lỗi đăng nhập", result.Message, "Thử lại");
                }
            }
            catch (Exception ex)
            {
                // ✅ SỬA TẠI ĐÂY
                await Application.Current.MainPage.DisplayAlert("Lỗi nghiêm trọng", ex.Message, "OK");
            }
            finally
            {
                IsBusy = false;
                LoginCommand.NotifyCanExecuteChanged();
            }
        }

        partial void OnUsernameChanged(string value) => LoginCommand.NotifyCanExecuteChanged();
        partial void OnPasswordChanged(string value) => LoginCommand.NotifyCanExecuteChanged();
    }
}