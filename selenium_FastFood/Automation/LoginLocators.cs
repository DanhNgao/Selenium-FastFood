using OpenQA.Selenium;

namespace selenium_FastFood.Automation
{
    internal static class LoginLocators
    {
        public static readonly By[] LoginTriggers =
        {
            By.CssSelector("a[href*='login']"),
            By.CssSelector("a[href*='dangnhap']"),
            By.LinkText("Đăng nhập"),
            By.PartialLinkText("Đăng nhập"),
            By.CssSelector("[aria-label*='Đăng nhập']"),
            By.CssSelector("[title*='Đăng nhập']")
        };

        public static readonly By[] EmailInputs =
        {
            By.Id("email"),
            By.Name("email"),
            By.CssSelector("input[type='email']"),
            By.CssSelector("input[placeholder*='Email' i]"),
            By.CssSelector("input[aria-label*='Email' i]"),
        };

        public static readonly By[] PasswordInputs =
        {
            By.Id("password"),
            By.Name("password"),
            By.CssSelector("input[type='password']"),
            By.CssSelector("input[placeholder*='Password' i]"),
            By.CssSelector("input[placeholder*='Mật khẩu' i]"),
            By.CssSelector("input[aria-label*='Password' i]"),
            By.CssSelector("input[aria-label*='Mật khẩu' i]"),
        };

        public static readonly By[] LoginButtons =
        {
            By.CssSelector("button[type='submit']"),
            By.Id("login"),
            By.CssSelector("button[id*='login' i]"),
            By.XPath("//button[contains(.,'Đăng nhập')]"),
            By.XPath("//input[@type='submit' and (contains(@value,'Đăng nhập') or contains(@value,'Dang nhap'))]"),
        };

        public static readonly By[] RememberMeCheckboxes =
        {
            By.Id("rememberMe"),
            By.Name("rememberMe"),
            By.CssSelector("input[type='checkbox'][name*='remember' i]"),
            By.CssSelector("input[type='checkbox'][id*='remember' i]"),
            By.XPath("//label[contains(.,'Nhớ')]/preceding::input[@type='checkbox'][1]"),
        };

        public static readonly By[] ForgotPasswordLinks =
        {
            By.CssSelector("a[href*='forgot' i]"),
            By.XPath("//a[contains(.,'Quên mật khẩu') or contains(.,'Forgot')]"),
        };

        public static readonly By[] PasswordEyeToggles =
        {
            By.CssSelector("[data-testid*='toggle-password' i]"),
            By.CssSelector("button[aria-label*='hiện' i]"),
            By.CssSelector("button[aria-label*='ẩn' i]"),
            By.CssSelector("button[aria-label*='password' i]"),
            By.CssSelector(".password-toggle, .toggle-password, .eye, .icon-eye"),
            By.XPath("//*[self::button or self::span or self::i][contains(@class,'eye') or contains(@class,'Eye') or contains(@class,'password')]"),
        };

        public static readonly By[] Logos =
        {
            By.CssSelector("img[alt*='logo' i]"),
            By.CssSelector("img[src*='logo' i]"),
            By.CssSelector("[class*='logo' i] img"),
            By.CssSelector("[class*='logo' i]"),
        };

        public static readonly By[] ErrorMessageCandidates =
        {
            By.CssSelector("[role='alert']"),
            By.CssSelector(".alert, .alert-danger, .error, .error-message, .text-danger, .toast, .toast-body"),
            By.XPath("//*[contains(.,'Email hoặc mật khẩu') or contains(.,'không chính xác') or contains(.,'sai') or contains(.,'lỗi') or contains(.,'đã được sử dụng') or contains(.,'không hợp lệ') or contains(.,'hết hạn') or contains(.,'không tồn tại')][self::div or self::span or self::p]")
        };
    }
}

