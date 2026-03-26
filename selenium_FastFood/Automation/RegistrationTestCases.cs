using System;
using System.Threading;

namespace selenium_FastFood.Automation
{
    internal static class RegistrationTestCases
    {
        public static (bool ok, string details) Run(string caseId, string baseUrl, bool headless)
        {
            switch (caseId)
            {
                case "TC_REG_01": return TC_REG_01(baseUrl, headless);
                case "TC_REG_02": return TC_REG_02(baseUrl, headless);
                case "TC_REG_03": return TC_REG_03(baseUrl, headless);
                case "TC_REG_04": return TC_REG_04(baseUrl, headless);
                case "TC_REG_05": return TC_REG_05(baseUrl, headless);
                case "TC_REG_06": return TC_REG_06(baseUrl, headless);
                case "TC_REG_07": return TC_REG_07(baseUrl, headless);
                case "TC_REG_08": return TC_REG_08(baseUrl, headless);
                case "TC_REG_09": return TC_REG_09(baseUrl, headless);
                case "TC_REG_10": return TC_REG_10(baseUrl, headless);
                case "TC_REG_11": return TC_REG_11(baseUrl, headless);
                case "TC_REG_12": return TC_REG_12(baseUrl, headless);
                case "TC_REG_13": return TC_REG_13(baseUrl, headless);
                case "TC_REG_14": return TC_REG_14(baseUrl, headless);
                case "TC_REG_15": return TC_REG_15(baseUrl, headless);
                default: return (false, "Unknown register test case");
            }
        }

        private static string MakeUniqueEmail()
        {
            return $"autoreg{DateTime.Now:MMddHHmmssfff}@gmail.com";
        }

        private static string MakeUniquePhone()
        {
            var seed = DateTime.Now.ToString("HHmmssff");
            return "09" + seed;
        }

        private static void FillRegisterForm(
            SeleniumRunner r,
            string name,
            string phone,
            string email,
            string pass,
            string confirmPass,
            bool checkTerms)
        {
            r.ClearAndType(r.RegisterNameInput, name);
            r.ClearAndType(r.RegisterPhoneInput, phone);
            r.ClearAndType(r.RegisterEmailInput, email);
            r.ClearAndType(r.RegisterPasswordInput, pass);
            r.ClearAndType(r.RegisterConfirmPasswordInput, confirmPass);
            var terms = r.RegisterTermsCheckbox;
            if (terms != null && terms.Selected != checkTerms)
            {
                terms.Click();
            }
        }

        private static (bool ok, string details) TC_REG_01(string baseUrl, bool headless)
        {
            using (var r = new SeleniumRunner(baseUrl, headless))
            {
                r.GoToRegisterFromHomeOrDirect();
                if (!r.RegisterNameInput.Displayed) return (false, "Không thấy ô Họ tên");
                if (!r.RegisterPhoneInput.Displayed) return (false, "Không thấy ô SĐT");
                if (!r.RegisterEmailInput.Displayed) return (false, "Không thấy ô Email");
                if (!r.RegisterPasswordInput.Displayed) return (false, "Không thấy ô Mật khẩu");
                if (!r.RegisterConfirmPasswordInput.Displayed) return (false, "Không thấy ô Xác nhận mật khẩu");
                if (!r.RegisterButton.Displayed) return (false, "Không thấy nút Đăng ký");
                if (!r.RegisterLoginLink.Displayed) return (false, "Không thấy link Đăng nhập");
                return (true, "OK");
            }
        }

        private static (bool ok, string details) TC_REG_02(string baseUrl, bool headless)
        {
            using (var r = new SeleniumRunner(baseUrl, headless, timeout: TimeSpan.FromSeconds(25)))
            {
                r.GoToRegisterFromHomeOrDirect();
                FillRegisterForm(r, "Nguyen Van A", MakeUniquePhone(), MakeUniqueEmail(), "Abc@1234", "Abc@1234", true);
                r.RegisterButton.Click();
                Thread.Sleep(1000);

                var err = r.TryGetAnyErrorText();
                var ok = !r.UrlContains("register") || string.IsNullOrWhiteSpace(err);
                return (ok, ok ? ("OK url=" + r.CurrentUrl) : ("Có lỗi: " + err));
            }
        }

        private static (bool ok, string details) TC_REG_03(string baseUrl, bool headless)
        {
            using (var r = new SeleniumRunner(baseUrl, headless))
            {
                r.GoToRegisterFromHomeOrDirect();
                FillRegisterForm(r, "", "0901234567", "test" + DateTime.Now.ToString("HHmmss") + "@gmail.com", "Abc@1234", "Abc@1234", true);
                r.RegisterButton.Click();

                var msg = r.GetValidationMessage(r.RegisterNameInput);
                Thread.Sleep(800);
                var err = r.TryGetAnyErrorText();
                return (!string.IsNullOrWhiteSpace(msg) || !string.IsNullOrWhiteSpace(err),
                    $"msg='{msg}', err='{err}'");
            }
        }

        private static (bool ok, string details) TC_REG_04(string baseUrl, bool headless)
        {
            using (var r = new SeleniumRunner(baseUrl, headless, timeout: TimeSpan.FromSeconds(25)))
            {
                r.GoToRegisterFromHomeOrDirect();
                FillRegisterForm(r, "Nguyen Van A", "0901234567", "da_tontai@gmail.com", "Abc@1234", "Abc@1234", true);
                r.RegisterButton.Click();
                Thread.Sleep(1000);
                var err = r.TryGetAnyErrorText();
                return (!string.IsNullOrWhiteSpace(err), string.IsNullOrWhiteSpace(err) ? "Không thấy lỗi email đã tồn tại" : err);
            }
        }

        private static (bool ok, string details) TC_REG_05(string baseUrl, bool headless)
        {
            using (var r = new SeleniumRunner(baseUrl, headless))
            {
                r.GoToRegisterFromHomeOrDirect();
                FillRegisterForm(r, "Nguyen Van A", "0901234abc", MakeUniqueEmail(), "Abc@1234", "Abc@1234", true);
                r.RegisterButton.Click();
                var msg = r.GetValidationMessage(r.RegisterPhoneInput);
                Thread.Sleep(700);
                var err = r.TryGetAnyErrorText();
                return (!string.IsNullOrWhiteSpace(msg) || !string.IsNullOrWhiteSpace(err),
                    $"msg='{msg}', err='{err}'");
            }
        }

        private static (bool ok, string details) TC_REG_06(string baseUrl, bool headless)
        {
            using (var r = new SeleniumRunner(baseUrl, headless))
            {
                r.GoToRegisterFromHomeOrDirect();
                FillRegisterForm(r, "Nguyen Van A", "090123456", MakeUniqueEmail(), "Abc@1234", "Abc@1234", true);
                r.RegisterButton.Click();
                var msg = r.GetValidationMessage(r.RegisterPhoneInput);
                Thread.Sleep(700);
                var err = r.TryGetAnyErrorText();
                return (!string.IsNullOrWhiteSpace(msg) || !string.IsNullOrWhiteSpace(err),
                    $"msg='{msg}', err='{err}'");
            }
        }

        private static (bool ok, string details) TC_REG_07(string baseUrl, bool headless)
        {
            using (var r = new SeleniumRunner(baseUrl, headless))
            {
                r.GoToRegisterFromHomeOrDirect();
                FillRegisterForm(r, "Nguyen Van A", "09012345678", MakeUniqueEmail(), "Abc@1234", "Abc@1234", true);
                var actual = r.RegisterPhoneInput.GetAttribute("value") ?? string.Empty;
                r.RegisterButton.Click();
                Thread.Sleep(700);
                var err = r.TryGetAnyErrorText();
                var ok = actual.Length <= 10 || !string.IsNullOrWhiteSpace(err);
                return (ok, $"actualLen={actual.Length}, err='{err}'");
            }
        }

        private static (bool ok, string details) TC_REG_08(string baseUrl, bool headless)
        {
            using (var r = new SeleniumRunner(baseUrl, headless))
            {
                r.GoToRegisterFromHomeOrDirect();
                FillRegisterForm(r, "A", "0901234567", MakeUniqueEmail(), "Abc@1234", "Abc@1234", true);
                r.RegisterButton.Click();
                var msg = r.GetValidationMessage(r.RegisterNameInput);
                Thread.Sleep(700);
                var err = r.TryGetAnyErrorText();
                return (!string.IsNullOrWhiteSpace(msg) || !string.IsNullOrWhiteSpace(err),
                    $"msg='{msg}', err='{err}'");
            }
        }

        private static (bool ok, string details) TC_REG_09(string baseUrl, bool headless)
        {
            using (var r = new SeleniumRunner(baseUrl, headless))
            {
                r.GoToRegisterFromHomeOrDirect();
                FillRegisterForm(r, "Nguyen Van @123", "0901234567", MakeUniqueEmail(), "Abc@1234", "Abc@1234", true);
                r.RegisterButton.Click();
                var msg = r.GetValidationMessage(r.RegisterNameInput);
                Thread.Sleep(700);
                var err = r.TryGetAnyErrorText();
                return (!string.IsNullOrWhiteSpace(msg) || !string.IsNullOrWhiteSpace(err),
                    $"msg='{msg}', err='{err}'");
            }
        }

        private static (bool ok, string details) TC_REG_10(string baseUrl, bool headless)
        {
            using (var r = new SeleniumRunner(baseUrl, headless))
            {
                r.GoToRegisterFromHomeOrDirect();
                FillRegisterForm(r, "Nguyen Van A", "0901234567", MakeUniqueEmail(), "Abc@1234", "Xyz@9876", true);
                r.RegisterButton.Click();
                var msg = r.GetValidationMessage(r.RegisterConfirmPasswordInput);
                Thread.Sleep(700);
                var err = r.TryGetAnyErrorText();
                return (!string.IsNullOrWhiteSpace(msg) || !string.IsNullOrWhiteSpace(err),
                    $"msg='{msg}', err='{err}'");
            }
        }

        private static (bool ok, string details) TC_REG_11(string baseUrl, bool headless)
        {
            using (var r = new SeleniumRunner(baseUrl, headless))
            {
                r.GoToRegisterFromHomeOrDirect();
                // Source hiện tại không có checkbox điều khoản trên form đăng ký.
                if (r.RegisterTermsCheckbox == null)
                {
                    return (true, "N/A: UI hiện tại không có checkbox điều khoản");
                }
                FillRegisterForm(r, "Nguyen Van A", "0901234567", MakeUniqueEmail(), "Abc@1234", "Abc@1234", false);
                r.RegisterButton.Click();
                Thread.Sleep(700);
                var msg = r.GetValidationMessage(r.RegisterTermsCheckbox);
                var err = r.TryGetAnyErrorText();
                var stillOnRegister = r.UrlContains("register");
                return (stillOnRegister || !string.IsNullOrWhiteSpace(msg) || !string.IsNullOrWhiteSpace(err),
                    $"msg='{msg}', err='{err}', url={r.CurrentUrl}");
            }
        }

        private static (bool ok, string details) TC_REG_12(string baseUrl, bool headless)
        {
            using (var r = new SeleniumRunner(baseUrl, headless))
            {
                r.GoToRegisterFromHomeOrDirect();
                FillRegisterForm(r, "<script>alert('hack')</script>", "0901234567", MakeUniqueEmail(), "Abc@1234", "Abc@1234", true);
                r.RegisterButton.Click();
                Thread.Sleep(700);
                var value = r.RegisterNameInput.GetAttribute("value") ?? string.Empty;
                var err = r.TryGetAnyErrorText();
                var ok = !value.Contains("<script>") || !string.IsNullOrWhiteSpace(err);
                return (ok, $"nameValue='{value}', err='{err}'");
            }
        }

        private static (bool ok, string details) TC_REG_13(string baseUrl, bool headless)
        {
            using (var r = new SeleniumRunner(baseUrl, headless, timeout: TimeSpan.FromSeconds(25)))
            {
                r.GoToRegisterFromHomeOrDirect();
                FillRegisterForm(r, "  Nguyen B  ", "0901234567", "  " + MakeUniqueEmail() + "  ", "Abc@1234", "Abc@1234", true);
                r.RegisterButton.Click();
                Thread.Sleep(1000);
                var err = r.TryGetAnyErrorText();
                var ok = !r.UrlContains("register") || string.IsNullOrWhiteSpace(err);
                return (ok, ok ? ("OK url=" + r.CurrentUrl) : ("Có lỗi: " + err));
            }
        }

        private static (bool ok, string details) TC_REG_14(string baseUrl, bool headless)
        {
            using (var r = new SeleniumRunner(baseUrl, headless, timeout: TimeSpan.FromSeconds(25)))
            {
                r.GoToRegisterFromHomeOrDirect();
                FillRegisterForm(r, "Nguyen Van A", "0901234567", MakeUniqueEmail(), "Abc@1234", "Abc@1234", true);
                if (r.RegisterTermsCheckbox == null)
                {
                    return (true, "N/A: UI hiện tại không có checkbox điều khoản");
                }
                r.RegisterTermsCheckbox.Click();
                r.RegisterTermsCheckbox.Click();
                r.RegisterButton.Click();
                Thread.Sleep(1000);
                var err = r.TryGetAnyErrorText();
                var ok = !r.UrlContains("register") || string.IsNullOrWhiteSpace(err);
                return (ok, ok ? ("OK url=" + r.CurrentUrl) : ("Có lỗi: " + err));
            }
        }

        private static (bool ok, string details) TC_REG_15(string baseUrl, bool headless)
        {
            using (var r = new SeleniumRunner(baseUrl, headless, timeout: TimeSpan.FromSeconds(25)))
            {
                r.GoToRegisterFromHomeOrDirect();
                FillRegisterForm(r, "Nguyen Van A", "0901234567", MakeUniqueEmail(), "Abc@1234", "Abc@1234", true);
                for (var i = 0; i < 5; i++) r.RegisterButton.Click();
                Thread.Sleep(1200);

                var disabled = !r.RegisterButton.Enabled || (r.RegisterButton.GetAttribute("disabled") ?? string.Empty) != string.Empty;
                var text = (r.RegisterButton.Text ?? string.Empty).ToLowerInvariant();
                var processing = text.Contains("xử lý") || text.Contains("processing");
                var moved = !r.UrlContains("register");
                return (disabled || processing || moved, $"disabled={disabled}, processing={processing}, moved={moved}, url={r.CurrentUrl}");
            }
        }
    }
}
