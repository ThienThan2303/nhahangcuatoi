using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Storage;
using RestaurantSystem.MAUI.Views; // Để dùng MenuPage
using Microsoft.Extensions.DependencyInjection; // Để dùng DI

namespace RestaurantSystem.MAUI.ViewModels
{
    public partial class DashboardViewModel : ObservableObject
    {
        [ObservableProperty]
        private string _userName;

        [ObservableProperty]
        private string _userAvatar;

        [ObservableProperty]
        private string _welcomeMessage;

        public DashboardViewModel()
        {
            LoadUserData();
        }

        public void LoadUserData()
        {
            // 1. Lấy tên từ bộ nhớ (Mặc định là Quản lý nếu không tìm thấy)
            UserName = Preferences.Get("UserName", "Quản lý");

            // 2. Lấy Avatar (Mặc định là icon_staff.png)
            string savedAvatar = Preferences.Get("UserAvatar", string.Empty);
            UserAvatar = string.IsNullOrEmpty(savedAvatar) ? "icon_staff.png" : savedAvatar;

            // 3. Xử lý câu chào theo giờ (Sáng/Chiều/Tối)
            int currentHour = DateTime.Now.Hour;
            if (currentHour >= 5 && currentHour < 12)
                WelcomeMessage = "Chào buổi sáng";
            else if (currentHour >= 12 && currentHour < 18)
                WelcomeMessage = "Chào buổi chiều";
            else
                WelcomeMessage = "Chào buổi tối";
        }
    }
}