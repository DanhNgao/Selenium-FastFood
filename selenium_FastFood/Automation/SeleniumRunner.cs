using System;
using System.IO;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;

namespace selenium_FastFood.Automation
{
    internal sealed class SeleniumRunner : IDisposable
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;
        private readonly string _baseUrl;

        public SeleniumRunner(string baseUrl, bool headless, string userDataDir = null, TimeSpan? timeout = null)
        {
            if (string.IsNullOrWhiteSpace(baseUrl)) throw new ArgumentNullException(nameof(baseUrl));
            _baseUrl = baseUrl.Trim().TrimEnd('/');

            var options = new ChromeOptions();
            options.AddArgument("--disable-gpu");
            options.AddArgument("--no-sandbox");
            options.AddArgument("--disable-dev-shm-usage");
            options.AddArgument("--window-size=1366,900");
            if (headless) options.AddArgument("--headless=new");

            if (!string.IsNullOrWhiteSpace(userDataDir))
            {
                Directory.CreateDirectory(userDataDir);
                options.AddArgument($"--user-data-dir={userDataDir}");
            }

            _driver = new ChromeDriver(options);
            _driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(0);
            _driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(60);
            _wait = new WebDriverWait(_driver, timeout ?? TimeSpan.FromSeconds(15));
        }

        public string CurrentUrl => _driver.Url;
        public IWebDriver Driver => _driver;

        public void GoHome() => _driver.Navigate().GoToUrl(_baseUrl + "/");
        public void GoToRegisterDirect() => _driver.Navigate().GoToUrl(_baseUrl + "/AccountView/Register");

        public void GoToLoginFromHome()
        {
            GoHome();
            var trigger = FindFirstExisting(LoginLocators.LoginTriggers);
            Click(trigger);
            WaitLoginForm();
        }

        public void GoToRegisterFromHomeOrDirect()
        {
            GoHome();
            try
            {
                var trigger = FindFirstExisting(RegisterLocators.RegisterTriggers);
                Click(trigger);
            }
            catch
            {
                GoToRegisterDirect();
            }
            WaitRegisterForm();
        }

        public void WaitLoginForm()
        {
            _wait.Until(d =>
            {
                try
                {
                    return FindRequired(LoginLocators.EmailInputs).Displayed &&
                           FindRequired(LoginLocators.PasswordInputs).Displayed;
                }
                catch
                {
                    return false;
                }
            });
        }

        public void WaitRegisterForm()
        {
            _wait.Until(d =>
            {
                try
                {
                    return RegisterNameInput.Displayed &&
                           RegisterPhoneInput.Displayed &&
                           RegisterEmailInput.Displayed &&
                           RegisterPasswordInput.Displayed &&
                           RegisterConfirmPasswordInput.Displayed;
                }
                catch
                {
                    return false;
                }
            });
        }

        public IWebElement EmailInput => FindRequired(LoginLocators.EmailInputs);
        public IWebElement PasswordInput => FindRequired(LoginLocators.PasswordInputs);
        public IWebElement LoginButton => FindRequired(LoginLocators.LoginButtons);
        public IWebElement RememberMe => FindRequired(LoginLocators.RememberMeCheckboxes);
        public IWebElement ForgotPassword => FindRequired(LoginLocators.ForgotPasswordLinks);
        public IWebElement EyeToggle => FindRequired(LoginLocators.PasswordEyeToggles);
        public IWebElement Logo => FindRequired(LoginLocators.Logos);
        public IWebElement ForgotPasswordEmailInput => FindRequired(ForgotPasswordLocators.ForgotPasswordEmailInputs);
        public IWebElement ForgotPasswordSubmitButton => FindRequired(ForgotPasswordLocators.ForgotPasswordSubmitButtons);
        public IWebElement ForgotPasswordBackToLoginLink => FindRequired(ForgotPasswordLocators.ForgotPasswordBackToLoginLinks);
        public IWebElement ResetPasswordInput => FindRequired(ForgotPasswordLocators.ResetPasswordInputs);
        public IWebElement ResetConfirmPasswordInput => FindRequired(ForgotPasswordLocators.ResetConfirmPasswordInputs);
        public IWebElement ResetPasswordConfirmButton => FindRequired(ForgotPasswordLocators.ResetPasswordConfirmButtons);
        public IWebElement RegisterNameInput => FindRequired(RegisterLocators.RegisterNameInputs);
        public IWebElement RegisterPhoneInput => FindRequired(RegisterLocators.RegisterPhoneInputs);
        public IWebElement RegisterEmailInput => FindRequired(RegisterLocators.RegisterEmailInputs);
        public IWebElement RegisterPasswordInput => FindRequired(RegisterLocators.RegisterPasswordInputs);
        public IWebElement RegisterConfirmPasswordInput => FindRequired(RegisterLocators.RegisterConfirmPasswordInputs);
        public IWebElement RegisterTermsCheckbox => FindRequired(RegisterLocators.RegisterTermsCheckboxes);
        public IWebElement RegisterButton => FindRequired(RegisterLocators.RegisterButtons);
        public IWebElement RegisterLoginLink => FindRequired(RegisterLocators.RegisterLoginLinks);
        public IWebElement CheckoutButton => FindRequired(CartLocators.CheckoutButtons);

        public void ClearAndType(IWebElement el, string value)
        {
            el.Click();
            el.Clear();
            el.SendKeys(value ?? string.Empty);
        }

        public void PressTab() => new Actions(_driver).SendKeys(Keys.Tab).Perform();
        public void PressEnter() => new Actions(_driver).SendKeys(Keys.Enter).Perform();

        public string ActiveElementKey()
        {
            var el = _driver.SwitchTo().ActiveElement();
            return $"{el.TagName}#{el.GetAttribute("id")}[{el.GetAttribute("name")}]";
        }

        public string GetValidationMessage(IWebElement input)
        {
            try { return input.GetAttribute("validationMessage") ?? string.Empty; }
            catch { return string.Empty; }
        }

        public string TryGetAnyErrorText()
        {
            foreach (var by in LoginLocators.ErrorMessageCandidates)
            {
                try
                {
                    var els = _driver.FindElements(by);
                    foreach (var el in els)
                    {
                        var txt = (el.Text ?? string.Empty).Trim();
                        if (!string.IsNullOrWhiteSpace(txt)) return txt;
                    }
                }
                catch
                {
                    // ignore
                }
            }
            return string.Empty;
        }

        public void WaitUntilNotOnLogin()
        {
            _wait.Until(d => d.Url.IndexOf("login", StringComparison.OrdinalIgnoreCase) < 0);
        }

        public void WaitUntilNotOnRegister()
        {
            _wait.Until(d => d.Url.IndexOf("register", StringComparison.OrdinalIgnoreCase) < 0);
        }

        public void GoToCartDirect() => _driver.Navigate().GoToUrl(_baseUrl + "/CartView");
        public void GoToCheckoutDirect() => _driver.Navigate().GoToUrl(_baseUrl + "/Checkout");

        public void GoToForgotPasswordFromLogin()
        {
            GoToLoginFromHome();
            ForgotPassword.Click();
        }

        public int CountElements(By by)
        {
            try { return _driver.FindElements(by).Count; } catch { return 0; }
        }

        public IWebElement FindOptional(By[] locators)
        {
            foreach (var by in locators)
            {
                try
                {
                    var els = _driver.FindElements(by);
                    if (els.Count > 0) return els[0];
                }
                catch
                {
                    // ignore
                }
            }
            return null;
        }

        public bool UrlContains(string text)
        {
            return CurrentUrl.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private void Click(By by)
        {
            _wait.Until(d =>
            {
                var el = d.FindElement(by);
                if (el.Displayed && el.Enabled)
                {
                    el.Click();
                    return true;
                }
                return false;
            });
        }

        private By FindFirstExisting(By[] locators)
        {
            foreach (var by in locators)
            {
                var found = _driver.FindElements(by);
                if (found != null && found.Count > 0) return by;
            }
            throw new NoSuchElementException("Không tìm thấy nút/link để mở trang Đăng nhập. Cần sửa locator trong LoginLocators.LoginTriggers.");
        }

        private IWebElement FindRequired(By[] locators)
        {
            Exception last = null;
            foreach (var by in locators)
            {
                try
                {
                    return _wait.Until(d => d.FindElement(by));
                }
                catch (Exception ex)
                {
                    last = ex;
                }
            }
            throw new NoSuchElementException("Không tìm thấy element bắt buộc trên UI (cần chỉnh locator).", last);
        }

        public void Dispose()
        {
            try { _driver?.Quit(); } catch { /* ignore */ }
            try { _driver?.Dispose(); } catch { /* ignore */ }
        }
    }
}

