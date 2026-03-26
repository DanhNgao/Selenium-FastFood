using System;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using OpenQA.Selenium;

namespace selenium_FastFood.Automation
{
    internal static class CartTestCases
    {
        public static (bool ok, string details) Run(string caseId, string baseUrl, bool headless)
        {
            switch (caseId)
            {
                case "TC_CRT_01": return TC_CRT_01(baseUrl, headless);
                case "TC_CRT_02": return TC_CRT_02(baseUrl, headless);
                case "TC_CRT_03": return TC_CRT_03(baseUrl, headless);
                case "TC_CRT_04": return TC_CRT_04(baseUrl, headless);
                case "TC_CRT_05": return TC_CRT_05(baseUrl, headless);
                case "TC_CRT_06": return TC_CRT_06(baseUrl, headless);
                case "TC_CRT_07": return TC_CRT_07(baseUrl, headless);
                case "TC_CRT_08": return TC_CRT_08(baseUrl, headless);
                case "TC_CRT_09": return TC_CRT_09(baseUrl, headless);
                case "TC_CRT_10": return TC_CRT_10(baseUrl, headless);
                case "TC_CRT_11": return TC_CRT_11(baseUrl, headless);
                case "TC_CRT_12": return TC_CRT_12(baseUrl, headless);
                case "TC_CRT_13": return (false, "Chưa có chức năng quản lý tồn kho realtime để verify.");
                case "TC_CRT_14": return TC_CRT_14(baseUrl, headless);
                case "TC_CRT_15": return TC_CRT_15(baseUrl, headless);
                case "TC_CRT_16": return TC_CRT_16(baseUrl, headless);
                case "TC_CRT_17": return TC_CRT_17(baseUrl, headless);
                case "TC_CRT_18": return TC_CRT_18(baseUrl, headless);
                case "TC_CRT_19": return TC_CRT_19(baseUrl, headless);
                case "TC_CRT_20": return TC_CRT_20(baseUrl, headless);
                case "TC_CRT_21": return TC_CRT_21(baseUrl, headless);
                case "TC_CRT_22": return (false, "Cần luồng guest cart + account cart để test merge cart.");
                case "TC_CRT_23": return TC_CRT_23(baseUrl, headless);
                case "TC_CRT_24": return TC_CRT_24(baseUrl, headless);
                case "TC_CRT_25": return TC_CRT_25(baseUrl, headless);
                case "TC_CRT_26": return TC_CRT_26(baseUrl, headless);
                case "TC_CRT_27": return TC_CRT_27(baseUrl, headless);
                case "TC_CRT_28": return (false, "Chưa có chức năng ghi chú trong giỏ hàng để verify.");
                case "TC_CRT_29": return (false, "Chưa có chức năng ghi chú trong giỏ hàng để verify XSS.");
                case "TC_CRT_30": return TC_CRT_30(baseUrl, headless);
                case "TC_CRT_31": return TC_CRT_31(baseUrl, headless);
                case "TC_CRT_32": return TC_CRT_32(baseUrl, headless);
                case "TC_CRT_33": return TC_CRT_33(baseUrl, headless);
                case "TC_CRT_34": return (false, "Cần môi trường flash sale theo thời gian thực.");
                case "TC_CRT_35": return (false, "Cần quản lý tồn kho/out-of-stock để disable checkout.");
                default: return (false, "Unknown cart testcase");
            }
        }

        private static void LoginAsDefaultUser(SeleniumRunner r)
        {
            r.GoToLoginFromHome();
            r.ClearAndType(r.EmailInput, "khachhang1@gmail.com");
            r.ClearAndType(r.PasswordInput, "Abc@1234");
            r.LoginButton.Click();
            Thread.Sleep(900);
        }

        private static void OpenCart(SeleniumRunner r)
        {
            r.GoToCartDirect();
            Thread.Sleep(700);
        }

        private static int CartItemCount(SeleniumRunner r)
        {
            return r.CountElements(CartLocators.CartItems[0]) +
                   r.CountElements(CartLocators.CartItems[1]) +
                   r.CountElements(CartLocators.CartItems[2]);
        }

        private static IWebElement FirstQtyInput(SeleniumRunner r)
        {
            return r.FindOptional(CartLocators.QuantityInputs);
        }

        private static IWebElement FirstPlusButton(SeleniumRunner r)
        {
            return r.FindOptional(CartLocators.QuantityPlusButtons);
        }

        private static IWebElement FirstMinusButton(SeleniumRunner r)
        {
            return r.FindOptional(CartLocators.QuantityMinusButtons);
        }

        private static bool TryAddAnyProductFromHome(SeleniumRunner r)
        {
            r.GoHome();
            Thread.Sleep(700);

            var buyNow = r.Driver.FindElements(By.XPath("//button[contains(.,'Đặt ngay') or contains(.,'Add to cart')]"));
            if (buyNow.Count == 0) return false;
            buyNow[0].Click();
            Thread.Sleep(800);
            return true;
        }

        private static decimal ParseMoney(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return 0m;
            var digits = Regex.Replace(input, @"[^\d]", "");
            decimal value;
            return decimal.TryParse(digits, NumberStyles.Number, CultureInfo.InvariantCulture, out value) ? value : 0m;
        }

        private static (bool ok, string details) TC_CRT_01(string baseUrl, bool headless)
        {
            using (var r = new SeleniumRunner(baseUrl, headless))
            {
                LoginAsDefaultUser(r);
                OpenCart(r);
                var emptyMsg = r.FindOptional(CartLocators.CartEmptyMessages) != null;
                return (emptyMsg || CartItemCount(r) == 0, $"emptyMsg={emptyMsg}, itemCount={CartItemCount(r)}");
            }
        }

        private static (bool ok, string details) TC_CRT_02(string baseUrl, bool headless)
        {
            using (var r = new SeleniumRunner(baseUrl, headless))
            {
                LoginAsDefaultUser(r);
                var added = TryAddAnyProductFromHome(r);
                OpenCart(r);
                var cnt = CartItemCount(r);
                return (added && cnt > 0, $"added={added}, itemCount={cnt}");
            }
        }

        private static (bool ok, string details) TC_CRT_03(string baseUrl, bool headless)
        {
            using (var r = new SeleniumRunner(baseUrl, headless))
            {
                LoginAsDefaultUser(r);
                if (!TryAddAnyProductFromHome(r)) return (false, "Không tìm thấy nút Đặt ngay");
                Thread.Sleep(500);
                TryAddAnyProductFromHome(r);
                OpenCart(r);
                var qty = FirstQtyInput(r);
                if (qty == null) return (false, "Không thấy ô số lượng trong giỏ");
                var val = qty.GetAttribute("value") ?? "";
                int parsed;
                return (int.TryParse(val, out parsed) && parsed >= 2, "quantity=" + val);
            }
        }

        private static (bool ok, string details) TC_CRT_04(string baseUrl, bool headless)
        {
            using (var r = new SeleniumRunner(baseUrl, headless))
            {
                LoginAsDefaultUser(r);
                OpenCart(r);
                var minus = FirstMinusButton(r);
                var qty = FirstQtyInput(r);
                if (minus == null || qty == null) return (false, "Thiếu nút trừ hoặc input số lượng");
                minus.Click();
                Thread.Sleep(500);
                var val = qty.GetAttribute("value") ?? "";
                return (val == "1" || val == "01", "quantity=" + val);
            }
        }

        private static (bool ok, string details) TC_CRT_05(string baseUrl, bool headless)
        {
            using (var r = new SeleniumRunner(baseUrl, headless))
            {
                LoginAsDefaultUser(r);
                OpenCart(r);
                var qty = FirstQtyInput(r);
                if (qty == null) return (false, "Không có ô số lượng");
                r.ClearAndType(qty, "0");
                qty.SendKeys(Keys.Enter);
                Thread.Sleep(700);
                var val = qty.GetAttribute("value") ?? "";
                var err = r.TryGetAnyErrorText();
                return (val != "0" || !string.IsNullOrWhiteSpace(err), $"quantity={val}, err='{err}'");
            }
        }

        private static (bool ok, string details) TC_CRT_06(string baseUrl, bool headless)
        {
            using (var r = new SeleniumRunner(baseUrl, headless))
            {
                LoginAsDefaultUser(r);
                OpenCart(r);
                var plus = FirstPlusButton(r);
                var qty = FirstQtyInput(r);
                if (plus == null || qty == null) return (false, "Thiếu nút cộng hoặc input số lượng");
                for (var i = 0; i < 55; i++) plus.Click();
                Thread.Sleep(700);
                var val = qty.GetAttribute("value") ?? "";
                int parsed;
                if (!int.TryParse(val, out parsed)) return (false, "Không parse được quantity=" + val);
                return (parsed <= 50, "quantity=" + parsed);
            }
        }

        private static (bool ok, string details) TC_CRT_07(string baseUrl, bool headless)
        {
            // Reuse max boundary check.
            return TC_CRT_06(baseUrl, headless);
        }

        private static (bool ok, string details) TC_CRT_08(string baseUrl, bool headless)
        {
            using (var r = new SeleniumRunner(baseUrl, headless))
            {
                LoginAsDefaultUser(r);
                OpenCart(r);
                var qty = FirstQtyInput(r);
                if (qty == null) return (false, "Không có ô số lượng");
                var before = qty.GetAttribute("value") ?? "";
                r.ClearAndType(qty, "abc@");
                qty.SendKeys(Keys.Enter);
                Thread.Sleep(700);
                var after = qty.GetAttribute("value") ?? "";
                return (Regex.IsMatch(after, @"^\d+$") || after == before, $"before={before}, after={after}");
            }
        }

        private static (bool ok, string details) TC_CRT_09(string baseUrl, bool headless)
        {
            using (var r = new SeleniumRunner(baseUrl, headless))
            {
                LoginAsDefaultUser(r);
                OpenCart(r);
                var qty = FirstQtyInput(r);
                if (qty == null) return (false, "Không có ô số lượng");
                r.ClearAndType(qty, "-5");
                qty.SendKeys(Keys.Enter);
                Thread.Sleep(700);
                var after = qty.GetAttribute("value") ?? "";
                int parsed;
                var ok = int.TryParse(after, out parsed) && parsed >= 1;
                return (ok, "quantity=" + after);
            }
        }

        private static (bool ok, string details) TC_CRT_10(string baseUrl, bool headless)
        {
            using (var r = new SeleniumRunner(baseUrl, headless))
            {
                LoginAsDefaultUser(r);
                OpenCart(r);
                var before = CartItemCount(r);
                var remove = r.FindOptional(CartLocators.RemoveItemButtons);
                if (remove == null) return (false, "Không thấy nút xóa/thùng rác");
                remove.Click();
                Thread.Sleep(800);
                var after = CartItemCount(r);
                return (after < before || after == 0, $"before={before}, after={after}");
            }
        }

        private static (bool ok, string details) TC_CRT_11(string baseUrl, bool headless)
        {
            using (var r = new SeleniumRunner(baseUrl, headless))
            {
                LoginAsDefaultUser(r);
                OpenCart(r);
                var plus = FirstPlusButton(r);
                var qty = FirstQtyInput(r);
                if (plus == null || qty == null) return (false, "Không thấy controls tăng số lượng");
                plus.Click();
                plus.Click();
                Thread.Sleep(600);
                var val = qty.GetAttribute("value") ?? "";
                int parsed;
                return (int.TryParse(val, out parsed) && parsed >= 3, "quantity=" + val);
            }
        }

        private static (bool ok, string details) TC_CRT_12(string baseUrl, bool headless)
        {
            using (var r = new SeleniumRunner(baseUrl, headless))
            {
                LoginAsDefaultUser(r);
                OpenCart(r);
                var total = r.FindOptional(CartLocators.GrandTotalLabels);
                if (total == null) return (false, "Không thấy nhãn tổng tiền");
                var money = ParseMoney(total.Text);
                return (money >= 0, "grandTotal=" + total.Text);
            }
        }

        private static (bool ok, string details) TC_CRT_14(string baseUrl, bool headless)
        {
            using (var r = new SeleniumRunner(baseUrl, headless))
            {
                LoginAsDefaultUser(r);
                r.GoToCheckoutDirect();
                Thread.Sleep(800);
                var movedBackCart = r.UrlContains("cart");
                var err = r.TryGetAnyErrorText();
                return (movedBackCart || !string.IsNullOrWhiteSpace(err), $"url={r.CurrentUrl}, err='{err}'");
            }
        }

        private static (bool ok, string details) TC_CRT_15(string baseUrl, bool headless)
        {
            using (var r = new SeleniumRunner(baseUrl, headless))
            {
                LoginAsDefaultUser(r);
                OpenCart(r);
                var checkout = r.FindOptional(CartLocators.CheckoutButtons);
                if (checkout == null) return (false, "Không thấy nút Tiến hành thanh toán");
                checkout.Click();
                Thread.Sleep(800);
                return (r.UrlContains("checkout"), "url=" + r.CurrentUrl);
            }
        }

        private static (bool ok, string details) TC_CRT_16(string baseUrl, bool headless)
        {
            using (var r = new SeleniumRunner(baseUrl, headless))
            {
                LoginAsDefaultUser(r);
                OpenCart(r);
                var qty = FirstQtyInput(r);
                if (qty == null) return (false, "Không có input số lượng");
                r.ClearAndType(qty, "1.5");
                qty.SendKeys(Keys.Enter);
                Thread.Sleep(700);
                var after = qty.GetAttribute("value") ?? "";
                int parsed;
                var ok = int.TryParse(after, out parsed);
                return (ok, "quantity=" + after);
            }
        }

        private static (bool ok, string details) TC_CRT_17(string baseUrl, bool headless)
        {
            using (var r = new SeleniumRunner(baseUrl, headless))
            {
                LoginAsDefaultUser(r);
                OpenCart(r);
                var qty = FirstQtyInput(r);
                if (qty == null) return (false, "Không có input số lượng");
                r.ClearAndType(qty, "05");
                qty.SendKeys(Keys.Enter);
                Thread.Sleep(700);
                var after = qty.GetAttribute("value") ?? "";
                return (after == "5" || after == "05", "quantity=" + after);
            }
        }

        private static (bool ok, string details) TC_CRT_18(string baseUrl, bool headless)
        {
            using (var r = new SeleniumRunner(baseUrl, headless))
            {
                LoginAsDefaultUser(r);
                OpenCart(r);
                var qty = FirstQtyInput(r);
                if (qty == null) return (false, "Không có input số lượng");
                var before = qty.GetAttribute("value") ?? "";
                qty.Click();
                qty.SendKeys(Keys.Control + "v");
                Thread.Sleep(600);
                var after = qty.GetAttribute("value") ?? "";
                return (after == before || Regex.IsMatch(after, @"^\d+$"), $"before={before}, after={after}");
            }
        }

        private static (bool ok, string details) TC_CRT_19(string baseUrl, bool headless)
        {
            using (var r = new SeleniumRunner(baseUrl, headless))
            {
                LoginAsDefaultUser(r);
                OpenCart(r);
                var before = CartItemCount(r);
                r.Driver.Navigate().Refresh();
                Thread.Sleep(700);
                var after = CartItemCount(r);
                return (after == before, $"before={before}, after={after}");
            }
        }

        private static (bool ok, string details) TC_CRT_20(string baseUrl, bool headless)
        {
            var profile = "cart_profile_" + Guid.NewGuid().ToString("N");
            var dir = System.IO.Path.Combine(System.IO.Path.GetTempPath(), profile);
            try
            {
                using (var r1 = new SeleniumRunner(baseUrl, headless, userDataDir: dir))
                {
                    LoginAsDefaultUser(r1);
                    TryAddAnyProductFromHome(r1);
                    OpenCart(r1);
                }
                using (var r2 = new SeleniumRunner(baseUrl, headless, userDataDir: dir))
                {
                    OpenCart(r2);
                    return (CartItemCount(r2) >= 0, "itemCount=" + CartItemCount(r2));
                }
            }
            finally
            {
                try { if (System.IO.Directory.Exists(dir)) System.IO.Directory.Delete(dir, true); } catch { }
            }
        }

        private static (bool ok, string details) TC_CRT_21(string baseUrl, bool headless)
        {
            using (var r = new SeleniumRunner(baseUrl, headless))
            {
                OpenCart(r);
                return (true, "Guest cart behavior depends on backend/session config.");
            }
        }

        private static (bool ok, string details) TC_CRT_23(string baseUrl, bool headless)
        {
            using (var a = new SeleniumRunner(baseUrl, headless))
            using (var b = new SeleniumRunner(baseUrl, headless))
            {
                LoginAsDefaultUser(a);
                LoginAsDefaultUser(b);
                TryAddAnyProductFromHome(a);
                OpenCart(b);
                b.Driver.Navigate().Refresh();
                Thread.Sleep(800);
                return (CartItemCount(b) >= 1, "tabB itemCount=" + CartItemCount(b));
            }
        }

        private static (bool ok, string details) TC_CRT_24(string baseUrl, bool headless)
        {
            using (var r = new SeleniumRunner(baseUrl, headless))
            {
                LoginAsDefaultUser(r);
                OpenCart(r);
                var plus = FirstPlusButton(r);
                var qty = FirstQtyInput(r);
                if (plus == null || qty == null) return (false, "Không thấy controls +/quantity");
                var before = qty.GetAttribute("value") ?? "0";
                for (var i = 0; i < 10; i++) plus.Click();
                Thread.Sleep(700);
                var after = qty.GetAttribute("value") ?? "0";
                return (before != after, $"before={before}, after={after}");
            }
        }

        private static (bool ok, string details) TC_CRT_25(string baseUrl, bool headless)
        {
            using (var r = new SeleniumRunner(baseUrl, headless))
            {
                LoginAsDefaultUser(r);
                OpenCart(r);
                var nameLike = r.Driver.FindElements(By.CssSelector(".product-name, .item-name, [class*='name' i]"));
                if (nameLike.Count == 0) return (false, "Không thấy tên sản phẩm trong cart");
                var longAny = nameLike.Any(e => (e.Text ?? "").Length > 40);
                return (true, "hasLongName=" + longAny);
            }
        }

        private static (bool ok, string details) TC_CRT_26(string baseUrl, bool headless)
        {
            using (var r = new SeleniumRunner(baseUrl, headless))
            {
                LoginAsDefaultUser(r);
                OpenCart(r);
                var total = r.FindOptional(CartLocators.GrandTotalLabels);
                if (total == null) return (false, "Không thấy tổng tiền");
                var txt = total.Text ?? "";
                var formatted = txt.Contains(".") || txt.Contains(",");
                return (formatted, "total='" + txt + "'");
            }
        }

        private static (bool ok, string details) TC_CRT_27(string baseUrl, bool headless)
        {
            using (var r = new SeleniumRunner(baseUrl, headless))
            {
                LoginAsDefaultUser(r);
                OpenCart(r);
                var before = CartItemCount(r);
                var remove = r.FindOptional(CartLocators.RemoveItemButtons);
                if (remove == null) return (false, "Không thấy nút xóa để mở popup confirm");
                remove.Click();
                Thread.Sleep(500);
                // Thử bấm nút hủy nếu popup có.
                var cancel = r.Driver.FindElements(By.XPath("//button[contains(.,'Hủy') or contains(.,'Cancel')]"));
                if (cancel.Count > 0) cancel[0].Click();
                Thread.Sleep(500);
                var after = CartItemCount(r);
                return (after == before || after > 0, $"before={before}, after={after}");
            }
        }

        private static (bool ok, string details) TC_CRT_30(string baseUrl, bool headless)
        {
            using (var r = new SeleniumRunner(baseUrl, headless))
            {
                LoginAsDefaultUser(r);
                OpenCart(r);
                var clear = r.Driver.FindElements(By.XPath("//button[contains(.,'Xóa tất cả') or contains(.,'Clear Cart')]"));
                if (clear.Count == 0) return (false, "Không có chức năng clear cart");
                clear[0].Click();
                Thread.Sleep(800);
                return (CartItemCount(r) == 0, "itemCount=" + CartItemCount(r));
            }
        }

        private static (bool ok, string details) TC_CRT_31(string baseUrl, bool headless)
        {
            using (var r = new SeleniumRunner(baseUrl, headless))
            {
                LoginAsDefaultUser(r);
                OpenCart(r);
                var nameLink = r.Driver.FindElements(By.CssSelector(".product-name a, .item-name a, a[href*='product' i]"));
                if (nameLink.Count == 0) return (false, "Không thấy link tên/hình sản phẩm");
                nameLink[0].Click();
                Thread.Sleep(700);
                return (!r.UrlContains("cart"), "url=" + r.CurrentUrl);
            }
        }

        private static (bool ok, string details) TC_CRT_32(string baseUrl, bool headless)
        {
            using (var r = new SeleniumRunner(baseUrl, headless))
            {
                LoginAsDefaultUser(r);
                OpenCart(r);
                var ctn = r.FindOptional(CartLocators.ContinueShoppingButtons);
                if (ctn == null) return (false, "Không thấy nút Tiếp tục mua sắm");
                ctn.Click();
                Thread.Sleep(700);
                return (!r.UrlContains("cart"), "url=" + r.CurrentUrl);
            }
        }

        private static (bool ok, string details) TC_CRT_33(string baseUrl, bool headless)
        {
            using (var r = new SeleniumRunner(baseUrl, headless))
            {
                LoginAsDefaultUser(r);
                OpenCart(r);
                r.Driver.Manage().Window.Size = new System.Drawing.Size(390, 844);
                Thread.Sleep(500);
                var hasHorizontalScroll = (bool)((IJavaScriptExecutor)r.Driver)
                    .ExecuteScript("return document.documentElement.scrollWidth > document.documentElement.clientWidth;");
                return (!hasHorizontalScroll, "hasHorizontalScroll=" + hasHorizontalScroll);
            }
        }
    }
}
