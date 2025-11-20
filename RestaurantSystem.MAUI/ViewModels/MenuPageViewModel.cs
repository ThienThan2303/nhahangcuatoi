using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RestaurantSystem.MAUI.Models;
using RestaurantSystem.MAUI.Services;
using System.Collections.ObjectModel;

namespace RestaurantSystem.MAUI.ViewModels
{
    public partial class MenuPageViewModel : ObservableObject
    {
        private readonly FoodService _foodService;

        // Danh sách hiển thị lên màn hình
        public ObservableCollection<Danhmuc> Categories { get; } = new();
        public ObservableCollection<Monan> Foods { get; } = new();

        [ObservableProperty]
        private bool _isLoading;

        [ObservableProperty]
        private Danhmuc _selectedCategory;

        public MenuPageViewModel(FoodService foodService)
        {
            _foodService = foodService;
            LoadDataCommand.Execute(null); // Tự động tải dữ liệu khi mở trang
        }

        [RelayCommand]
        public async Task LoadData()
        {
            IsLoading = true;
            try
            {
                // 1. Tải Danh mục
                var categories = await _foodService.GetCategoriesAsync();
                Categories.Clear();
                // Thêm mục "Tất cả" vào đầu danh sách
                Categories.Add(new Danhmuc { MaDm = 0, TenDm = "Tất cả" });
                foreach (var item in categories) Categories.Add(item);

                // 2. Tải tất cả món ăn
                await LoadFoods(0);

                // Mặc định chọn "Tất cả"
                SelectedCategory = Categories.FirstOrDefault();
            }
            finally
            {
                IsLoading = false;
            }
        }

        // Hàm tải món ăn riêng lẻ
        private async Task LoadFoods(int categoryId)
        {
            var foods = await _foodService.GetFoodsAsync(categoryId);
            Foods.Clear();
            foreach (var item in foods) Foods.Add(item);
        }

        // Sự kiện khi người dùng chọn Danh mục khác
        partial void OnSelectedCategoryChanged(Danhmuc value)
        {
            if (value != null)
            {
                // Tải lại món ăn theo ID danh mục (0 là lấy hết)
                _ = LoadFoods(value.MaDm);
            }
        }
    }
}