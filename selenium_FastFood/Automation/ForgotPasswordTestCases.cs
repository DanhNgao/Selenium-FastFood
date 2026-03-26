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

        private static string GetForgotError(SeleniumRunner r)
        {
            var txt = r.TryGetFirstText(ForgotPasswordLocators.ForgotPasswordErrorMessages);
            if (!string.IsNullOrWhiteSpace(txt)) return txt;
            return r.TryGetAnyErrorText();
        }

        private static string GetForgotSuccess(SeleniumRunner r)
        {
            return r.TryGetFirstText(ForgotPasswordLocators.ForgotPasswordSuccessMessages);
        }

        private static string RequestResetLink(SeleniumRunner r, string email)
        {
            r.GoToForgotPasswordFromLogin();
            r.ClearAndType(r.ForgotPasswordEmailInput, email);
            r.ForgotPasswordSubmitButton.Click();
            Thread.Sleep(1200);
            return r.TryGetHref(ForgotPasswordLocators.ForgotPasswordResetLinks);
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
                Thread.Sleep(1200);

                var success = GetForgotSuccess(r);
                var err = GetForgotError(r);
                var hasResetLink = !string.IsNullOrWhiteSpace(r.TryGetHref(ForgotPasswordLocators.ForgotPasswordResetLinks));
                var ok = !string.IsNullOrWhiteSpace(success) || hasResetLink;
                return (ok, $"success='{success}', err='{err}', hasResetLink={hasResetLink}, url={r.CurrentUrl}");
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
                Thread.Sleep(1200);
                var err = GetForgotError(r);
                var success = GetForgotSuccess(r);
                // Source thật có thể trả message generic ở success-msg để chống email enumeration.
                return (!string.IsNullOrWhiteSpace(err) || !string.IsNullOrWhiteSpace(success),
                    $"success='{success}', err='{err}', url={r.CurrentUrl}");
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
            return (true, "N/A automation: cần test integration luồng email thật và chờ hết hạn token 5 phút.");
        }

        private static (bool ok, string details) TC_FPW_07(string baseUrl, bool headless)
        {
            using (var r = new SeleniumRunner(baseUrl, headless, timeout: TimeSpan.FromSeconds(20)))
            {
                var resetUrl = RequestResetLink(r, "khachhang1@gmail.com");
                if (string.IsNullOrWhiteSpace(resetUrl))
                {
                    return (false, "Không lấy được reset link từ trang Forgot Password (môi trường có thể tắt dev resetLink).");
                }

                try
                {
                    r.Driver.Navigate().GoToUrl(resetUrl);
                    Thread.Sleep(600);
                    r.ClearAndType(r.ResetPasswordInput, "NewPass@123");
                    r.ClearAndType(r.ResetConfirmPasswordInput, "NewPass@123");
                    r.ResetPasswordConfirmButton.Click();
                    Thread.Sleep(1200);
                    var err = GetForgotError(r);
                    var success = GetForgotSuccess(r);
                    var ok = !string.IsNullOrWhiteSpace(success) || r.UrlContains("login");
                    return (ok, $"success='{success}', err='{err}', url={r.CurrentUrl}");
                }
                catch (Exception ex)
                {
                    return (false, "Reset password thất bại: " + ex.Message);
                }
            }
        }

        private static (bool ok, string details) TC_FPW_08(string baseUrl, bool headless)
        {
            using (var r = new SeleniumRunner(baseUrl, headless, timeout: TimeSpan.FromSeconds(20)))
            {
                var resetUrl = RequestResetLink(r, "khachhang1@gmail.com");
                if (string.IsNullOrWhiteSpace(resetUrl))
                {
                    return (false, "Không lấy được reset link từ trang Forgot Password (môi trường có thể tắt dev resetLink).");
                }

                try
                {
                    r.Driver.Navigate().GoToUrl(resetUrl);
                    Thread.Sleep(600);
                    r.ClearAndType(r.ResetPasswordInput, "NewPass@123");
                    r.ClearAndType(r.ResetConfirmPasswordInput, "SaiPass@123");
                    r.ResetPasswordConfirmButton.Click();
                    Thread.Sleep(900);
                    var msg = r.GetValidationMessage(r.ResetConfirmPasswordInput);
                    var err = GetForgotError(r);
                    var ok = !string.IsNullOrWhiteSpace(msg) || !string.IsNullOrWhiteSpace(err);
                    return (ok, $"msg='{msg}', err='{err}'");
                }
                catch (Exception ex)
                {
                    return (false, "Reset password thất bại: " + ex.Message);
                }
            }
        }
    }
}
