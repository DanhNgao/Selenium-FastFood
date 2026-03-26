using System;
using System.IO;
using System.Threading;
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

        public void GoHome()
        {
            _driver.Navigate().GoToUrl(_baseUrl + "/");
            WaitForUiReady(TimeSpan.FromSeconds(20));
        }

        public void GoToRegisterDirect()
        {
            _driver.Navigate().GoToUrl(_baseUrl + "/AccountView/Register");
            WaitForUiReady(TimeSpan.FromSeconds(20));
        }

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
            WaitForUiReady();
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
            WaitForUiReady();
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
        public IWebElement RegisterTermsCheckbox => FindOptional(RegisterLocators.RegisterTermsCheckboxes);
        public IWebElement RegisterButton => FindRequired(RegisterLocators.RegisterButtons);
        public IWebElement RegisterLoginLink => FindRequired(RegisterLocators.RegisterLoginLinks);
        public IWebElement CheckoutButton => FindRequired(CartLocators.CheckoutButtons);

        public void ClearAndType(IWebElement el, string value)
        {
            WaitForUiReady();
            TryScrollIntoView(el);
            el.Click();
            el.Clear();
            el.SendKeys(value ?? string.Empty);
        }

        public void PressTab()
        {
            WaitForUiReady();
            new Actions(_driver).SendKeys(Keys.Tab).Perform();
        }

        public void PressEnter()
        {
            WaitForUiReady();
            new Actions(_driver).SendKeys(Keys.Enter).Perform();
        }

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

        public void GoToCartDirect()
        {
            _driver.Navigate().GoToUrl(_baseUrl + "/CartView");
            WaitForUiReady(TimeSpan.FromSeconds(20));
        }

        public void GoToCheckoutDirect()
        {
            _driver.Navigate().GoToUrl(_baseUrl + "/Checkout");
            WaitForUiReady(TimeSpan.FromSeconds(20));
        }

        public void GoToForgotPasswordFromLogin()
        {
            GoToLoginFromHome();
            var trigger = FindFirstExisting(LoginLocators.ForgotPasswordLinks);
            Click(trigger);
            WaitForUiReady();
        }

        public int CountElements(By by)
        {
            try { return _driver.FindElements(by).Count; } catch { return 0; }
        }

        public IWebElement FindOptional(By[] locators)
        {
            WaitForUiReady();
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

        public string TryGetFirstText(By[] locators)
        {
            var el = FindOptional(locators);
            if (el == null) return string.Empty;
            return (el.Text ?? string.Empty).Trim();
        }

        public string TryGetHref(By[] locators)
        {
            var el = FindOptional(locators);
            if (el == null) return string.Empty;
            return (el.GetAttribute("href") ?? string.Empty).Trim();
        }

        public bool UrlContains(string text)
        {
            return CurrentUrl.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private void Click(By by)
        {
            _wait.Until(d =>
            {
                WaitForUiReady();
                var el = d.FindElement(by);
                if (el.Displayed && el.Enabled)
                {
                    try
                    {
                        TryScrollIntoView(el);
                        el.Click();
                        return true;
                    }
                    catch (ElementClickInterceptedException)
                    {
                        return false;
                    }
                }
                return false;
            });
        }

        private By FindFirstExisting(By[] locators)
        {
            WaitForUiReady();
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
            WaitForUiReady();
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

        private void WaitForUiReady(TimeSpan? timeout = null)
        {
            var waitTime = timeout ?? TimeSpan.FromSeconds(15);
            var until = DateTime.UtcNow.Add(waitTime);
            while (DateTime.UtcNow < until)
            {
                if (IsDocumentReady() && !HasBlockingLoaderOverlay())
                {
                    return;
                }
                Thread.Sleep(120);
            }
        }

        private bool IsDocumentReady()
        {
            try
            {
                var js = _driver as IJavaScriptExecutor;
                if (js == null) return true;
                var state = Convert.ToString(js.ExecuteScript("return document.readyState;"));
                return string.Equals(state, "complete", StringComparison.OrdinalIgnoreCase) ||
                       string.Equals(state, "interactive", StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return true;
            }
        }

        private bool HasBlockingLoaderOverlay()
        {
            try
            {
                var js = _driver as IJavaScriptExecutor;
                if (js == null) return false;
                var script = @"
                    const selectors = [
                      '#loadingOverlay',
                      '#compactPageLoader',
                      '#ratatouilleLoader',
                      '.loading-overlay',
                      '.page-loader-compact',
                      '.ratatouille-loader'
                    ];
                    for (const selector of selectors) {
                      const nodes = document.querySelectorAll(selector);
                      for (const el of nodes) {
                        if (!el || !el.isConnected) continue;
                        const style = window.getComputedStyle(el);
                        const rect = el.getBoundingClientRect();
                        const visible = style.display !== 'none'
                          && style.visibility !== 'hidden'
                          && parseFloat(style.opacity || '1') > 0.05
                          && rect.width > 0
                          && rect.height > 0;
                        const blocking = (style.pointerEvents || '') !== 'none';
                        if (visible && blocking) return true;
                      }
                    }
                    return false;";
                var result = js.ExecuteScript(script);
                if (result is bool) return (bool)result;
                return false;
            }
            catch
            {
                return false;
            }
        }

        private void TryScrollIntoView(IWebElement el)
        {
            try
            {
                var js = _driver as IJavaScriptExecutor;
                if (js == null) return;
                js.ExecuteScript("arguments[0].scrollIntoView({block:'center', inline:'nearest'});", el);
            }
            catch
            {
                // ignore
            }
        }

        public void Dispose()
        {
            try { _driver?.Quit(); } catch { /* ignore */ }
            try { _driver?.Dispose(); } catch { /* ignore */ }
        }
    }
}

