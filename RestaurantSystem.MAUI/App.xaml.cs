using RestaurantSystem.MAUI.Views;
using Microsoft.Extensions.DependencyInjection; // Cần thiết để dùng GetService<T>

namespace RestaurantSystem.MAUI
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            // 🎯 LÝ DO BỊ CRASH/LAG: Dòng code cũ gọi 'new' sẽ không hoạt động vì LoginPage cần tham số.
            // MainPage = new Views.LoginPage(); 

            // ✅ CÁCH SỬA: Yêu cầu Service Provider (DI Container) tạo ra LoginPage.
            // Service Provider sẽ tự động tìm và tiêm LoginPageViewModel vào LoginPage.
            MainPage = MauiProgram.Current.Services.GetService<LoginPage>();
        }
    }
}