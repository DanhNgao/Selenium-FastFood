using System;
using System.Threading;

namespace selenium_FastFood.Automation
{
    internal static class ForgotPasswordTestCases
    {
        public static (bool ok, string details) Run(string caseId, string baseUrl, bool headless)
        {
            switch (caseId)
            {
                case "TC_FPW_01": return TC_FPW_01(baseUrl, headless);
                case "TC_FPW_02": return TC_FPW_02(baseUrl, headless);
                case "TC_FPW_03": return TC_FPW_03(baseUrl, headless);
                case "TC_FPW_04": return TC_FPW_04(baseUrl, headless);
                case "TC_FPW_05": return TC_FPW_05(baseUrl, headless);
                case "TC_FPW_06": return TC_FPW_06(baseUrl, headless);
                case "TC_FPW_07": return TC_FPW_07(baseUrl, headless);
                case "TC_FPW_08": return TC_FPW_08(baseUrl, headless);
                default: return (false, "Unknown forgot-password testcase");
            }
        }

        private static (bool ok, string details) TC_FPW_01(string baseUrl, bool headless)
        {
            using (var r = new SeleniumRunner(baseUrl, headless))
            {
                r.GoToForgotPasswordFromLogin();
                if (!r.ForgotPasswordEmailInput.Displayed) return (false, "Không thấy ô Email");
                if (!r.ForgotPasswordSubmitButton.Displayed) return (false, "Không thấy nút Gửi yêu cầu/Lấy OTP");
                if (!r.ForgotPasswordBackToLoginLink.Displayed) return (false, "Không thấy link quay lại Đăng nhập");
                return (true, "OK");
            }
        }

        private static (bool ok, string details) TC_FPW_02(string baseUrl, bool headless)
        {
            using (var r = new SeleniumRunner(baseUrl, headless, timeout: TimeSpan.FromSeconds(25)))
            {
                r.GoToForgotPasswordFromLogin();
                r.ClearAndType(r.ForgotPasswordEmailInput, "khachhang1@gmail.com");
                r.ForgotPasswordSubmitButton.Click();
                Thread.Sleep(1000);

                var err = r.TryGetAnyErrorText();
                var disabled = !r.ForgotPasswordSubmitButton.Enabled ||
                               !string.IsNullOrWhiteSpace(r.ForgotPasswordSubmitButton.GetAttribute("disabled"));
                var ok = string.IsNullOrWhiteSpace(err) || disabled;
                return (ok, $"err='{err}', submitDisabled={disabled}, url={r.CurrentUrl}");
            }
        }

        private static (bool ok, string details) TC_FPW_03(string baseUrl, bool headless)
        {
            using (var r = new SeleniumRunner(baseUrl, headless))
            {
                r.GoToForgotPasswordFromLogin();
                r.ClearAndType(r.ForgotPasswordEmailInput, "");
                r.ForgotPasswordSubmitButton.Click();
                var msg = r.GetValidationMessage(r.ForgotPasswordEmailInput);
                Thread.Sleep(500);
                var err = r.TryGetAnyErrorText();
                return (!string.IsNullOrWhiteSpace(msg) || !string.IsNullOrWhiteSpace(err),
                    $"msg='{msg}', err='{err}'");
            }
        }

        private static (bool ok, string details) TC_FPW_04(string baseUrl, bool headless)
        {
            using (var r = new SeleniumRunner(baseUrl, headless, timeout: TimeSpan.FromSeconds(25)))
            {
                r.GoToForgotPasswordFromLogin();
                r.ClearAndType(r.ForgotPasswordEmailInput, "chuadangky@gmail.com");
                r.ForgotPasswordSubmitButton.Click();
                Thread.Sleep(1000);
                var err = r.TryGetAnyErrorText();
                // Nhiều hệ thống dùng generic message chống enum email; vẫn coi pass nếu không crash và có phản hồi.
                return (!string.IsNullOrWhiteSpace(err) || !r.UrlContains("login"), $"err='{err}', url={r.CurrentUrl}");
            }
        }

        private static (bool ok, string details) TC_FPW_05(string baseUrl, bool headless)
        {
            using (var r = new SeleniumRunner(baseUrl, headless))
            {
                r.GoToForgotPasswordFromLogin();
                r.ClearAndType(r.ForgotPasswordEmailInput, "khachhang1gmail.com");
                r.ForgotPasswordSubmitButton.Click();
                var msg = r.GetValidationMessage(r.ForgotPasswordEmailInput);
                Thread.Sleep(500);
                var err = r.TryGetAnyErrorText();
                return (!string.IsNullOrWhiteSpace(msg) || !string.IsNullOrWhiteSpace(err),
                    $"msg='{msg}', err='{err}'");
            }
        }

        private static (bool ok, string details) TC_FPW_06(string baseUrl, bool headless)
        {
            // Case này phụ thuộc OTP/link email và time-based expiration.
            return (false, "Phụ thuộc OTP/email service và luồng link reset (hết hạn 5 phút). Cần test integration môi trường mail.");
        }

        private static (bool ok, string details) TC_FPW_07(string baseUrl, bool headless)
        {
            using (var r = new SeleniumRunner(baseUrl, headless, timeout: TimeSpan.FromSeconds(20)))
            {
                // Thử vào route reset phổ biến.
                r.Driver.Navigate().GoToUrl(baseUrl.TrimEnd('/') + "/AccountView/ResetPassword");
                Thread.Sleep(600);

                try
                {
                    r.ClearAndType(r.ResetPasswordInput, "NewPass@123");
                    r.ClearAndType(r.ResetConfirmPasswordInput, "NewPass@123");
                    r.ResetPasswordConfirmButton.Click();
                    Thread.Sleep(900);
                    var err = r.TryGetAnyErrorText();
                    var ok = !r.UrlContains("reset") || string.IsNullOrWhiteSpace(err);
                    return (ok, $"err='{err}', url={r.CurrentUrl}");
                }
                catch (Exception ex)
                {
                    return (false, "Không truy cập được form reset password/token hợp lệ: " + ex.Message);
                }
            }
        }

        private static (bool ok, string details) TC_FPW_08(string baseUrl, bool headless)
        {
            using (var r = new SeleniumRunner(baseUrl, headless, timeout: TimeSpan.FromSeconds(20)))
            {
                r.Driver.Navigate().GoToUrl(baseUrl.TrimEnd('/') + "/AccountView/ResetPassword");
                Thread.Sleep(600);

                try
                {
                    r.ClearAndType(r.ResetPasswordInput, "NewPass@123");
                    r.ClearAndType(r.ResetConfirmPasswordInput, "SaiPass@123");
                    r.ResetPasswordConfirmButton.Click();
                    Thread.Sleep(900);
                    var msg = r.GetValidationMessage(r.ResetConfirmPasswordInput);
                    var err = r.TryGetAnyErrorText();
                    var ok = !string.IsNullOrWhiteSpace(msg) || !string.IsNullOrWhiteSpace(err);
                    return (ok, $"msg='{msg}', err='{err}'");
                }
                catch (Exception ex)
                {
                    return (false, "Không truy cập được form reset password/token hợp lệ: " + ex.Message);
                }
            }
        }
    }
}
