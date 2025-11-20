using Microsoft.EntityFrameworkCore;
using RestaurantSystem.API.Models; // Đổi cái này nếu tên namespace bạn khác
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// ==========================================
// 1. ĐĂNG KÝ DỊCH VỤ (SERVICES)
// ==========================================

builder.Services.AddControllers();

// Cấu hình Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Kết nối Database (Code cũ của bạn ở đây)
builder.Services.AddDbContext<NhaHangCuaToiContext>(options =>
    options.UseSqlServer("Server=LAPTOP-81587VN3;Database=NhaHangCuaToi;Trusted_Connection=True;TrustServerCertificate=True;"));

var app = builder.Build();

// ==========================================
// 2. CẤU HÌNH REQUEST PIPELINE (MIDDLEWARE)
// ==========================================

// BẬT SWAGGER (Quan trọng: Để nó chạy ở mọi môi trường để dễ test)
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

// ==========================================
// 3. CHẠY ỨNG DỤNG
// ==========================================
app.Run();