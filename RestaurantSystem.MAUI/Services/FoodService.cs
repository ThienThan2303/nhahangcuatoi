using System.Net.Http.Json;
using RestaurantSystem.MAUI.Models;

namespace RestaurantSystem.MAUI.Services
{
    public class FoodService
    {
        // Lưu ý: Nếu chạy Android Emulator thì dùng 10.0.2.2, Windows thì localhost
        // Tạm thời mình để localhost theo cấu hình Windows của bạn
        private const string BASE_URL = "https://localhost:7217/api/";
        private readonly HttpClient _httpClient;

        public FoodService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _httpClient.BaseAddress = new Uri(BASE_URL);
        }

        // 1. Lấy danh sách Danh mục
        public async Task<List<Danhmuc>> GetCategoriesAsync()
        {
            try
            {
                var response = await _httpClient.GetFromJsonAsync<List<Danhmuc>>("Category");
                return response ?? new List<Danhmuc>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi lấy danh mục: {ex.Message}");
                return new List<Danhmuc>(); // Trả về list rỗng nếu lỗi
            }
        }

        // 2. Lấy món ăn theo danh mục (Nếu categoryId = 0 thì lấy hết)
        public async Task<List<Monan>> GetFoodsAsync(int categoryId = 0)
        {
            try
            {
                string url = categoryId == 0 ? "Food" : $"Food/ByCategory/{categoryId}";
                var response = await _httpClient.GetFromJsonAsync<List<Monan>>(url);
                return response ?? new List<Monan>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi lấy món ăn: {ex.Message}");
                return new List<Monan>();
            }
        }
    }
}