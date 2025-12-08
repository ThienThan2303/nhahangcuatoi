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

        /// <summary>
        /// Kiểm tra xem có thể đăng nhập không
        /// </summary>
        public bool CanLogin =>
            !string.IsNullOrWhiteSpace(Username) &&
            !string.IsNullOrWhiteSpace(Password) &&
            !IsBusy;

        /// <summary>
        /// Xử lý đăng nhập
        /// </summary>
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
                    // Lưu thông tin người dùng vào bộ nhớ máy
                    Preferences.Set("UserName", result.HoTen);
                    Preferences.Set("UserAvatar", result.Avatar);
                    Preferences.Set("UserId", result.MaNV.ToString());

                    // Hiển thị thông báo thành công
                    await Application.Current.MainPage.DisplayAlert(
                        "Thành công!",
                        $"Xin chào {result.HoTen}.",
                        "OK");

                    // Chuyển đến Dashboard
                    Application.Current.MainPage = new NavigationPage(new DashboardPage());
                }
                else
                {
                    await Application.Current.MainPage.DisplayAlert(
                        "Lỗi đăng nhập",
                        result.Message ?? "Tên đăng nhập hoặc mật khẩu không đúng!",
                        "Thử lại");
                }
            }
            catch (HttpRequestException httpEx)
            {
                await Application.Current.MainPage.DisplayAlert(
                    "Lỗi kết nối",
                    "Không thể kết nối đến máy chủ. Vui lòng kiểm tra kết nối internet.",
                    "OK");
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert(
                    "Lỗi nghiêm trọng",
                    ex.Message,
                    "OK");
            }
            finally
            {
                IsBusy = false;
                LoginCommand.NotifyCanExecuteChanged();
            }
        }

        /// <summary>
        /// Thông báo khi Username thay đổi
        /// </summary>
        partial void OnUsernameChanged(string value)
        {
            LoginCommand.NotifyCanExecuteChanged();
        }

        /// <summary>
        /// Thông báo khi Password thay đổi
        /// </summary>
        partial void OnPasswordChanged(string value)
        {
            LoginCommand.NotifyCanExecuteChanged();
        }

        /// <summary>
        /// Thông báo khi trạng thái IsBusy thay đổi
        /// </summary>
        partial void OnIsBusyChanged(bool value)
        {
            LoginCommand.NotifyCanExecuteChanged();
        }
    }
}