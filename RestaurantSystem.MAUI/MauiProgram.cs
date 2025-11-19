using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using Syncfusion.Maui.Toolkit.Hosting;
using Microsoft.Extensions.DependencyInjection;
using RestaurantSystem.MAUI.Services;
using RestaurantSystem.MAUI.ViewModels;
using System.Net.Http;
using RestaurantSystem.MAUI.Views; // 🎯 QUAN TRỌNG: Cần để nhận diện LoginPage và các trang khác

namespace RestaurantSystem.MAUI
{
    public static class MauiProgram
    {
        // Biến tĩnh để App.xaml.cs truy cập Service Provider
        public static MauiApp Current { get; private set; }

        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .ConfigureSyncfusionToolkit()
                .ConfigureMauiHandlers(handlers =>
                {
#if WINDOWS
                    Microsoft.Maui.Controls.Handlers.Items.CollectionViewHandler.Mapper.AppendToMapping("KeyboardAccessibleCollectionView", (handler, view) =>
                    {
                        handler.PlatformView.SingleSelectionFollowsFocus = false;
                    });

                    Microsoft.Maui.Handlers.ContentViewHandler.Mapper.AppendToMapping(nameof(Pages.Controls.CategoryChart), (handler, view) =>
                    {
                        if (view is Pages.Controls.CategoryChart && handler.PlatformView is Microsoft.Maui.Platform.ContentPanel contentPanel)
                        {
                            contentPanel.IsTabStop = true;
                        }
                    });
#endif
                })
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                    fonts.AddFont("SegoeUI-Semibold.ttf", "SegoeSemibold");
                    fonts.AddFont("FluentSystemIcons-Regular.ttf", FluentUI.FontFamily);
                });

#if DEBUG
            builder.Logging.AddDebug();
            builder.Services.AddLogging(configure => configure.AddDebug());
#endif

            // =======================================================
            // KHỐI ĐĂNG KÝ DỊCH VỤ (SERVICES BLOCK)
            // =======================================================

            // 1. Đăng ký HTTP và Auth Service
            builder.Services.AddHttpClient();
            builder.Services.AddSingleton<AuthService>();

            // 2. Đăng ký View & ViewModels
            // 🎯 QUAN TRỌNG: Phải đăng ký LoginPage thì App.xaml.cs mới gọi được
            builder.Services.AddTransient<LoginPage>();

            builder.Services.AddSingleton<LoginPageViewModel>();

            // 3. Các Services/Repositories khác (Code cũ của bạn)
            // Lưu ý: Nếu mấy dòng dưới báo đỏ, bạn nhớ thêm using namespace chứa tụi nó (thường là .Repositories)
            builder.Services.AddSingleton<ProjectRepository>();
            builder.Services.AddSingleton<TaskRepository>();
            builder.Services.AddSingleton<CategoryRepository>();
            builder.Services.AddSingleton<TagRepository>();
            builder.Services.AddSingleton<SeedDataService>();
            builder.Services.AddSingleton<ModalErrorHandler>();
            builder.Services.AddSingleton<MainPageModel>();
            builder.Services.AddSingleton<ProjectListPageModel>();
            builder.Services.AddSingleton<ManageMetaPageModel>();

            // 4. Đăng ký Shell Routes
            builder.Services.AddTransientWithShellRoute<ProjectDetailPage, ProjectDetailPageModel>("project");
            builder.Services.AddTransientWithShellRoute<TaskDetailPage, TaskDetailPageModel>("task");

            // =======================================================
            // BUILD & GÁN CURRENT (Lệnh cuối cùng)
            // =======================================================
            var app = builder.Build();
            Current = app;

            return app;
        }
    }
}