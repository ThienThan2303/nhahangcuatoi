using System.Net.Http.Json;
using RestaurantSystem.MAUI.Models;

namespace RestaurantSystem.MAUI.Services
{
    public class AuthService
    {
        // QUAN TRỌNG: Đường dẫn cơ sở của API Backend
        // Tên Server là localhost và port là 7217 (như cái màn hình đen lúc nãy)
        // Chú ý: Dùng HTTP (5275) cho Android/iOS, HTTPS (7217) cho Windows/Localhost
        private const string BASE_URL = "https://localhost:7217/api/Auth/";

        private readonly HttpClient _httpClient;

        public AuthService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            // Đặt BASE_URL một lần duy nhất cho httpClient
            _httpClient.BaseAddress = new Uri(BASE_URL);

            // Bỏ qua lỗi chứng chỉ SSL cho Localhost, cần thiết cho Dev
            // Tuy nhiên, vì bạn dùng .NET 10, ta cứ để nó chạy ngầm. Nếu lỗi chứng chỉ, mình sẽ xử lý sau.
        }

        public async Task<LoginResult> Login(LoginRequest request)
        {
            try
            {
                // Gọi API Login: POST api/Auth/login
                var response = await _httpClient.PostAsJsonAsync("login", request);

                if (response.IsSuccessStatusCode)
                {
                    // Nếu thành công (Code 200), Deserialize kết quả
                    var result = await response.Content.ReadFromJsonAsync<LoginResult>();
                    return result;
                }
                else
                {
                    // Xử lý lỗi (vd: Sai mật khẩu - Code 401 Unauthorized)
                    string errorMessage = await response.Content.ReadAsStringAsync();
                    // Trả về một đối tượng lỗi để ViewModel xử lý
                    return new LoginResult { Message = $"Lỗi: {response.StatusCode} - {errorMessage}" };
                }
            }
            catch (Exception ex)
            {
                // Xử lý lỗi mạng/kết nối
                return new LoginResult { Message = $"Lỗi kết nối: Không thể kết nối tới Server. {ex.Message}" };
            }
        }
    }
}