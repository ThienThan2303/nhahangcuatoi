using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Storage;
using System.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using RestaurantSystem.MAUI.Services;
using RestaurantSystem.MAUI.Views;

namespace RestaurantSystem.MAUI.ViewModels
{
    /// <summary>
    /// ViewModel cho trang Dashboard - quản lý dữ liệu và trạng thái
    /// </summary>
    public partial class DashboardViewModel : ObservableObject
    {
        [ObservableProperty]
        private string _userName = "Quản lý";

        [ObservableProperty]
        private string _userAvatar = "icon_staff.png";

        [ObservableProperty]
        private string _welcomeMessage = "Chào buổi sáng";

        [ObservableProperty]
        private string _currentTime = DateTime.Now.ToString("HH:mm:ss");

        [ObservableProperty]
        private bool _isLoading = false;

        private CancellationTokenSource _timerCts;

        public DashboardViewModel()
        {
            LoadUserData();
        }

        /// <summary>
        /// Tải dữ liệu người dùng từ Preferences
        /// </summary>
        public void LoadUserData()
        {
            IsLoading = true;

            try
            {
                // Lấy tên người dùng (mặc định là "Quản lý")
                UserName = Preferences.Get("UserName", "Quản lý");

                // Lấy avatar (mặc định là icon_staff.png)
                string savedAvatar = Preferences.Get("UserAvatar", string.Empty);
                UserAvatar = string.IsNullOrEmpty(savedAvatar) ? "icon_staff.png" : savedAvatar;

                // Cập nhật thông điệp chào hỏi theo giờ
                UpdateWelcomeMessage();

                // Cập nhật thời gian hiện tại
                CurrentTime = DateTime.Now.ToString("HH:mm:ss");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Lỗi khi tải dữ liệu: {ex.Message}");

                // Giữ lại giá trị mặc định
                UserName = "Quản lý";
                UserAvatar = "icon_staff.png";
            }
            finally
            {
                IsLoading = false;
            }
        }

        /// <summary>
        /// Cập nhật thông điệp chào hỏi dựa trên giờ hiện tại
        /// </summary>
        private void UpdateWelcomeMessage()
        {
            int currentHour = DateTime.Now.Hour;

            if (currentHour >= 5 && currentHour < 12)
                WelcomeMessage = "Chào buổi sáng";
            else if (currentHour >= 12 && currentHour < 18)
                WelcomeMessage = "Chào buổi chiều";
            else if (currentHour >= 18 && currentHour < 21)
                WelcomeMessage = "Chào buổi tối";
            else
                WelcomeMessage = "Chào đêm khuya";
        }

        /// <summary>
        /// Bắt đầu cập nhật thời gian thực
        /// </summary>
        public void StartTimeUpdate()
        {
            if (_timerCts != null)
                return;

            _timerCts = new CancellationTokenSource();
            var token = _timerCts.Token;

            Task.Run(async () =>
            {
                while (!token.IsCancellationRequested)
                {
                    try
                    {
                        MainThread.BeginInvokeOnMainThread(() =>
                        {
                            CurrentTime = DateTime.Now.ToString("HH:mm:ss");
                            UpdateWelcomeMessage();
                        });

                        await Task.Delay(1000, token);
                    }
                    catch (OperationCanceledException)
                    {
                        break;
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"Lỗi timer: {ex.Message}");
                    }
                }
            }, token);
        }

        /// <summary>
        /// Dừng cập nhật thời gian
        /// </summary>
        public void StopTimeUpdate()
        {
            try
            {
                _timerCts?.Cancel();
                _timerCts?.Dispose();
                _timerCts = null;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Lỗi khi dừng timer: {ex.Message}");
            }
        }

        /// <summary>
        /// Đăng xuất - xóa dữ liệu người dùng và quay lại trang đăng nhập
        /// </summary>
        [RelayCommand]
        public void Logout()
        {
            try
            {
                StopTimeUpdate();

                // Xóa thông tin người dùng
                Preferences.Remove("UserName");
                Preferences.Remove("UserAvatar");
                Preferences.Remove("UserId");

                // Quay lại trang Login với ViewModel từ DI
                var authService = MauiProgram.Current.Services.GetService<AuthService>();
                var loginViewModel = new LoginPageViewModel(authService);
                Application.Current.MainPage = new LoginPage(loginViewModel);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Lỗi đăng xuất: {ex.Message}");
            }
        }

        /// <summary>
        /// Cập nhật avatar người dùng
        /// </summary>
        [RelayCommand]
        public void UpdateAvatar(string avatarPath)
        {
            if (!string.IsNullOrEmpty(avatarPath))
            {
                UserAvatar = avatarPath;
                Preferences.Set("UserAvatar", avatarPath);
            }
        }
    }
}