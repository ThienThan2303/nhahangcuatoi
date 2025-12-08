using RestaurantSystem.MAUI.ViewModels;
using System.Diagnostics.CodeAnalysis;

namespace RestaurantSystem.MAUI.Views;

public partial class LoginPage : ContentPage
{
    private string _currentEmail = string.Empty;

    public LoginPage([NotNull] LoginPageViewModel viewModel)
    {
        InitializeComponent();
        this.BindingContext = viewModel;
    }

    #region Login Form Methods
    private void OnLoginTogglePasswordClicked(object sender, EventArgs e)
    {
        LoginPasswordEntry.IsPassword = !LoginPasswordEntry.IsPassword;
        LoginTogglePasswordBtn.Source = LoginPasswordEntry.IsPassword ? "eye_hide.png" : "eye_show.png";
    }

    private void OnForgotPasswordClicked(object sender, EventArgs e)
    {
        // Switch from Login to Forgot Email form
        LoginForm.IsVisible = false;
        ForgotEmailForm.IsVisible = true;
        LeftPanel.IsVisible = false;

        // Reset form
        EmailEntry.Text = string.Empty;
    }
    #endregion

    #region Forgot Email Form Methods
    private void OnBackToLoginClicked(object sender, EventArgs e)
    {
        // Reset and switch back to Login form
        ForgotEmailForm.IsVisible = false;
        LoginForm.IsVisible = true;
        LeftPanel.IsVisible = true;

        // Clear email field
        EmailEntry.Text = string.Empty;
    }

    private async void OnSendOTPClicked(object sender, EventArgs e)
    {
        string email = EmailEntry.Text?.Trim();

        if (string.IsNullOrEmpty(email))
        {
            await DisplayAlert("Lỗi", "Vui lòng nhập email!", "OK");
            return;
        }

        if (!email.Contains("@"))
        {
            await DisplayAlert("Lỗi", "Email không hợp lệ!", "OK");
            return;
        }

        // Store email for later use
        _currentEmail = email;

        // Show success message
        await DisplayAlert("Thành công", $"Mã OTP đã được gửi đến email: {email}\n(Gợi ý: Nhập mã bất kỳ để tiếp tục)", "OK");

        // Switch to OTP verification form
        ForgotEmailForm.IsVisible = false;
        VerifyOTPForm.IsVisible = true;
        DisplayEmailLabel.Text = email;

        // Reset OTP field
        OTPEntry.Text = string.Empty;
        OTPEntry.Focus();
    }
    #endregion

    #region Verify OTP Form Methods
    private void OnBackToForgotEmailClicked(object sender, EventArgs e)
    {
        // Switch back to Forgot Email form
        VerifyOTPForm.IsVisible = false;
        ForgotEmailForm.IsVisible = true;

        // Reset OTP field
        OTPEntry.Text = string.Empty;
    }

    private async void OnResendOTPClicked(object sender, EventArgs e)
    {
        if (!string.IsNullOrEmpty(_currentEmail))
        {
            await DisplayAlert("Thành công", $"Mã OTP đã được gửi lại đến email: {_currentEmail}", "OK");
            OTPEntry.Text = string.Empty;
            OTPEntry.Focus();
        }
    }

    private async void OnVerifyOTPClicked(object sender, EventArgs e)
    {
        string otp = OTPEntry.Text?.Trim();

        if (string.IsNullOrEmpty(otp))
        {
            await DisplayAlert("Lỗi", "Vui lòng nhập mã OTP!", "OK");
            return;
        }

        if (otp.Length != 6 || !int.TryParse(otp, out _))
        {
            await DisplayAlert("Lỗi", "Mã OTP phải là 6 chữ số!", "OK");
            return;
        }

        // Switch to Reset Password form
        VerifyOTPForm.IsVisible = false;
        ResetPasswordForm.IsVisible = true;

        // Reset password fields
        NewPasswordEntry.Text = string.Empty;
        ConfirmPasswordEntry.Text = string.Empty;
        NewPasswordEntry.Focus();
    }
    #endregion

    #region Reset Password Form Methods
    private void OnNewPasswordToggleClicked(object sender, EventArgs e)
    {
        NewPasswordEntry.IsPassword = !NewPasswordEntry.IsPassword;
        NewPasswordToggleBtn.Source = NewPasswordEntry.IsPassword ? "eye_hide.png" : "eye_show.png";
    }

    private void OnConfirmPasswordToggleClicked(object sender, EventArgs e)
    {
        ConfirmPasswordEntry.IsPassword = !ConfirmPasswordEntry.IsPassword;
        ConfirmPasswordToggleBtn.Source = ConfirmPasswordEntry.IsPassword ? "eye_hide.png" : "eye_show.png";
    }

    private async void OnResetPasswordClicked(object sender, EventArgs e)
    {
        string newPassword = NewPasswordEntry.Text?.Trim();
        string confirmPassword = ConfirmPasswordEntry.Text?.Trim();

        if (string.IsNullOrEmpty(newPassword) || string.IsNullOrEmpty(confirmPassword))
        {
            await DisplayAlert("Lỗi", "Vui lòng nhập đầy đủ mật khẩu!", "OK");
            return;
        }

        if (newPassword != confirmPassword)
        {
            await DisplayAlert("Lỗi", "Mật khẩu xác nhận không trùng khớp! Vui lòng kiểm tra và nhập lại.", "OK");
            ConfirmPasswordEntry.Text = string.Empty;
            ConfirmPasswordEntry.Focus();
            return;
        }

        if (newPassword.Length < 6)
        {
            await DisplayAlert("Lỗi", "Mật khẩu phải tối thiểu 6 ký tự!", "OK");
            return;
        }

        // Show success message
        await DisplayAlert("Thành công", "Đổi mật khẩu thành công! Vui lòng đăng nhập lại.", "OK");

        // Reset and switch back to Login form
        ResetPasswordForm.IsVisible = false;
        LoginForm.IsVisible = true;
        LeftPanel.IsVisible = true;

        // Clear all fields
        var vm = this.BindingContext as LoginPageViewModel;
        if (vm != null)
        {
            vm.Username = string.Empty;
            vm.Password = string.Empty;
        }

        NewPasswordEntry.Text = string.Empty;
        ConfirmPasswordEntry.Text = string.Empty;
        OTPEntry.Text = string.Empty;
        EmailEntry.Text = string.Empty;
        _currentEmail = string.Empty;
    }
    #endregion
}