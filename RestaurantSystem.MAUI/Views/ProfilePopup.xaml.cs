using Microsoft.Maui.Storage;

namespace RestaurantSystem.MAUI.Views;

public partial class ProfilePopup : ContentPage
{
    private bool _isEditMode = false;

    public ProfilePopup(bool isEditMode = false)
    {
        InitializeComponent();
        _isEditMode = isEditMode;

        if (isEditMode)
            ShowEditMode();
        else
            ShowViewMode();

        LoadUserData();
        InitializePickers();
    }

    /// <summary>
    /// Tải dữ liệu người dùng từ Preferences
    /// </summary>
    private void LoadUserData()
    {
        try
        {
            string userName = Preferences.Get("UserName", "Nguyễn Văn A");
            string userPhone = Preferences.Get("UserPhone", "0909 123 456");
            string userEmail = Preferences.Get("UserEmail", "staff@tiendat.com");
            string userDOB = Preferences.Get("UserDOB", "15/08/1998");
            string userPosition = Preferences.Get("UserPosition", "Nhân viên");
            string userAvatar = Preferences.Get("UserAvatar", "icon_staff.png");

            // Update View Mode
            ProfileNameLabel.Text = userName;
            PhoneLabel.Text = userPhone;
            EmailLabel.Text = userEmail;
            DOBLabel.Text = userDOB;
            PositionInfoLabel.Text = userPosition;
            ProfileAvatar.Source = userAvatar;

            // Update Edit Mode
            NameEntry.Text = userName;
            PhoneEntry.Text = userPhone;
            EmailEntry.Text = userEmail;

            // Parse DOB
            if (DateTime.TryParse(userDOB, out var dob))
            {
                DayPicker.SelectedIndex = dob.Day - 1;
                MonthPicker.SelectedIndex = dob.Month - 1;
                YearPicker.SelectedIndex = Math.Max(0, dob.Year - 1950);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Lỗi load dữ liệu: {ex.Message}");
        }
    }

    /// <summary>
    /// Khởi tạo Picker cho ngày tháng năm
    /// </summary>
    private void InitializePickers()
    {
        // Days
        for (int i = 1; i <= 31; i++)
        {
            DayPicker.Items.Add(i.ToString().PadLeft(2, '0'));
        }

        // Months
        string[] months = { "01", "02", "03", "04", "05", "06", "07", "08", "09", "10", "11", "12" };
        foreach (var month in months)
        {
            MonthPicker.Items.Add(month);
        }

        // Years
        int currentYear = DateTime.Now.Year;
        for (int i = currentYear - 60; i <= currentYear; i++)
        {
            YearPicker.Items.Add(i.ToString());
        }
    }

    /// <summary>
    /// Hiển thị chế độ xem thông tin
    /// </summary>
    private void ShowViewMode()
    {
        _isEditMode = false;
        ViewProfileContent.IsVisible = true;
        EditProfileContent.IsVisible = false;
        CameraButton.IsVisible = false;
        ActionButton.Text = "Đóng";
    }

    /// <summary>
    /// Hiển thị chế độ chỉnh sửa thông tin
    /// </summary>
    private void ShowEditMode()
    {
        _isEditMode = true;
        ViewProfileContent.IsVisible = false;
        EditProfileContent.IsVisible = true;
        CameraButton.IsVisible = true;
        ActionButton.Text = "Lưu thay đổi";
    }

    /// <summary>
    /// Xử lý nút đóng
    /// </summary>
    private async void OnCloseClicked(object sender, EventArgs e)
    {
        await Navigation.PopModalAsync();
    }

    /// <summary>
    /// Xử lý nút hành động (Đóng hoặc Lưu)
    /// </summary>
    private async void OnActionClicked(object sender, EventArgs e)
    {
        if (_isEditMode)
        {
            // Lưu thay đổi
            await SaveProfileChanges();
        }
        else
        {
            // Đóng popup
            await Navigation.PopModalAsync();
        }
    }

    /// <summary>
    /// Lưu thay đổi thông tin cá nhân
    /// </summary>
    private async Task SaveProfileChanges()
    {
        try
        {
            // Validate dữ liệu
            if (string.IsNullOrWhiteSpace(NameEntry.Text))
            {
                await DisplayAlert("Lỗi", "Vui lòng nhập họ và tên", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(PhoneEntry.Text))
            {
                await DisplayAlert("Lỗi", "Vui lòng nhập số điện thoại", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(EmailEntry.Text))
            {
                await DisplayAlert("Lỗi", "Vui lòng nhập email", "OK");
                return;
            }

            // Lấy ngày tháng năm từ Picker
            string day = DayPicker.SelectedIndex >= 0 ? DayPicker.Items[DayPicker.SelectedIndex] : "01";
            string month = MonthPicker.SelectedIndex >= 0 ? MonthPicker.Items[MonthPicker.SelectedIndex] : "01";
            string year = YearPicker.SelectedIndex >= 0 ? YearPicker.Items[YearPicker.SelectedIndex] : "1998";
            string dob = $"{day}/{month}/{year}";

            // Lưu vào Preferences
            Preferences.Set("UserName", NameEntry.Text);
            Preferences.Set("UserPhone", PhoneEntry.Text);
            Preferences.Set("UserEmail", EmailEntry.Text);
            Preferences.Set("UserDOB", dob);

            await DisplayAlert("Thành công", "Cập nhật thông tin thành công", "OK");

            // Quay lại chế độ xem
            ShowViewMode();
            LoadUserData();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Lỗi", $"Lỗi khi lưu: {ex.Message}", "OK");
        }
    }

    /// <summary>
    /// Xử lý thay đổi avatar
    /// </summary>
    private async void OnChangeAvatarClicked(object sender, EventArgs e)
    {
        try
        {
            var result = await FilePicker.Default.PickAsync(new PickOptions
            {
                FileTypes = FilePickerFileType.Images,
                PickerTitle = "Chọn ảnh đại diện"
            });

            if (result != null)
            {
                ProfileAvatar.Source = result.FullPath;
                Preferences.Set("UserAvatar", result.FullPath);
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Lỗi", $"Lỗi khi chọn ảnh: {ex.Message}", "OK");
        }
    }

    /// <summary>
    /// Xử lý khi thay đổi ngày
    /// </summary>
    private void OnDayChanged(object sender, EventArgs e)
    {
        // Có thể thêm validation ở đây
    }

    /// <summary>
    /// Xử lý khi thay đổi tháng
    /// </summary>
    private void OnMonthChanged(object sender, EventArgs e)
    {
        // Có thể thêm validation ở đây
    }

    /// <summary>
    /// Xử lý khi thay đổi năm
    /// </summary>
    private void OnYearChanged(object sender, EventArgs e)
    {
        // Có thể thêm validation ở đây
    }
}