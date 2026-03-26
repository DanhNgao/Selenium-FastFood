using OpenQA.Selenium;

namespace selenium_FastFood.Automation
{
    internal static class RegisterLocators
    {
        public static readonly By[] RegisterTriggers =
        {
            By.CssSelector("a[href*='register']"),
            By.CssSelector("a[href*='dangky']"),
            By.LinkText("Đăng ký"),
            By.PartialLinkText("Đăng ký"),
            By.CssSelector("[aria-label*='Đăng ký']"),
            By.CssSelector("[title*='Đăng ký']")
        };

        public static readonly By[] RegisterNameInputs =
        {
            By.Id("fullName"),
            By.Id("fullname"),
            By.Name("fullName"),
            By.Name("fullname"),
            By.Id("name"),
            By.Name("name"),
            By.CssSelector("input[placeholder*='Họ' i]"),
            By.CssSelector("input[placeholder*='Tên' i]"),
            By.CssSelector("input[aria-label*='Họ' i]"),
            By.XPath("//label[contains(.,'Họ') or contains(.,'Tên')]/following::input[1]")
        };

        public static readonly By[] RegisterPhoneInputs =
        {
            By.Id("phone"),
            By.Name("phone"),
            By.Id("phoneNumber"),
            By.Name("phoneNumber"),
            By.CssSelector("input[type='tel']"),
            By.CssSelector("input[placeholder*='SĐT' i]"),
            By.CssSelector("input[placeholder*='điện thoại' i]"),
            By.XPath("//label[contains(.,'SĐT') or contains(.,'điện thoại')]/following::input[1]")
        };

        public static readonly By[] RegisterEmailInputs =
        {
            By.Id("email"),
            By.Name("email"),
            By.CssSelector("input[type='email']"),
            By.CssSelector("input[placeholder*='Email' i]"),
            By.XPath("//label[contains(.,'Email')]/following::input[1]")
        };

        public static readonly By[] RegisterPasswordInputs =
        {
            By.Id("password"),
            By.Name("password"),
            By.CssSelector("input[type='password']"),
            By.CssSelector("input[placeholder*='Mật khẩu' i]"),
            By.CssSelector("input[placeholder*='Password' i]")
        };

        public static readonly By[] RegisterConfirmPasswordInputs =
        {
            By.Id("confirm"),
            By.Name("confirm"),
            By.Id("confirmPassword"),
            By.Name("confirmPassword"),
            By.Id("rePassword"),
            By.Name("rePassword"),
            By.CssSelector("input[placeholder*='Xác nhận' i]"),
            By.CssSelector("input[placeholder*='Confirm' i]"),
            By.XPath("//label[contains(.,'Xác nhận') or contains(.,'Confirm')]/following::input[1]")
        };

        public static readonly By[] RegisterTermsCheckboxes =
        {
            By.Id("terms"),
            By.Name("terms"),
            By.Id("agreeTerms"),
            By.Name("agreeTerms"),
            By.CssSelector("input[type='checkbox'][name*='term' i]"),
            By.CssSelector("input[type='checkbox'][id*='term' i]"),
            By.XPath("//label[contains(.,'điều khoản') or contains(.,'Điều khoản')]/preceding::input[@type='checkbox'][1]")
        };

        public static readonly By[] RegisterButtons =
        {
            By.CssSelector("button[type='submit']"),
            By.Id("register"),
            By.CssSelector("button[id*='register' i]"),
            By.XPath("//button[contains(.,'Đăng ký')]"),
            By.XPath("//input[@type='submit' and (contains(@value,'Đăng ký') or contains(@value,'Dang ky'))]")
        };

        public static readonly By[] RegisterLoginLinks =
        {
            By.CssSelector("a[href*='login' i]"),
            By.XPath("//a[contains(.,'Đăng nhập') or contains(.,'Dang nhap')]")
        };
    }
}
