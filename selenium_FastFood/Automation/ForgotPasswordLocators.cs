using OpenQA.Selenium;

namespace selenium_FastFood.Automation
{
    internal static class ForgotPasswordLocators
    {
        public static readonly By[] ForgotPasswordEmailInputs =
        {
            By.Id("email"),
            By.Name("email"),
            By.CssSelector("input[type='email']"),
            By.CssSelector("input[placeholder*='Email' i]")
        };

        public static readonly By[] ForgotPasswordSubmitButtons =
        {
            By.CssSelector("button[type='submit']"),
            By.Id("forgotPassword"),
            By.CssSelector("button[id*='forgot' i]"),
            By.XPath("//button[contains(.,'Gửi yêu cầu') or contains(.,'Lấy mã OTP') or contains(.,'Send')]")
        };

        public static readonly By[] ForgotPasswordBackToLoginLinks =
        {
            By.CssSelector("a[href*='login' i]"),
            By.XPath("//a[contains(.,'Quay lại Đăng nhập') or contains(.,'Đăng nhập') or contains(.,'Back')]")
        };

        public static readonly By[] ResetPasswordInputs =
        {
            By.Id("newPassword"),
            By.Name("newPassword"),
            By.Id("password"),
            By.Name("password"),
            By.CssSelector("input[type='password']")
        };

        public static readonly By[] ResetConfirmPasswordInputs =
        {
            By.Id("confirmPassword"),
            By.Name("confirmPassword"),
            By.CssSelector("input[placeholder*='Xác nhận' i]"),
            By.CssSelector("input[placeholder*='Confirm' i]")
        };

        public static readonly By[] ResetPasswordConfirmButtons =
        {
            By.CssSelector("button[type='submit']"),
            By.XPath("//button[contains(.,'Xác nhận') or contains(.,'Confirm')]")
        };

        public static readonly By[] ForgotPasswordErrorMessages =
        {
            By.Id("error-msg"),
            By.CssSelector(".error-message")
        };

        public static readonly By[] ForgotPasswordSuccessMessages =
        {
            By.Id("success-msg"),
            By.CssSelector(".success-message")
        };

        public static readonly By[] ForgotPasswordResetLinks =
        {
            By.CssSelector("#success-msg a[href*='ResetPassword' i]"),
            By.CssSelector("a[href*='ResetPassword' i]"),
            By.CssSelector("a[href*='reset' i]")
        };
    }
}
