using OpenQA.Selenium;

namespace selenium_FastFood.Automation
{
    internal static class CartLocators
    {
        public static readonly By[] CartTriggerButtons =
        {
            By.CssSelector("a[href*='cart' i]"),
            By.CssSelector("button[aria-label*='giỏ' i]"),
            By.CssSelector("a[aria-label*='giỏ' i]"),
            By.CssSelector(".cart, .cart-icon, [class*='cart' i]")
        };

        public static readonly By[] CartItems =
        {
            By.CssSelector(".cart-item"),
            By.CssSelector("tr[data-cart-item], .cart-row"),
            By.CssSelector("[data-testid*='cart-item' i]")
        };

        public static readonly By[] CartEmptyMessages =
        {
            By.XPath("//*[contains(.,'Giỏ hàng của bạn đang trống') or contains(.,'giỏ hàng trống') or contains(.,'Cart is empty')]"),
        };

        public static readonly By[] CheckoutButtons =
        {
            By.CssSelector("a[href*='checkout' i]"),
            By.CssSelector("button[id*='checkout' i]"),
            By.XPath("//button[contains(.,'Thanh toán') or contains(.,'Tiến hành thanh toán')]")
        };

        public static readonly By[] ContinueShoppingButtons =
        {
            By.CssSelector("a[href='/' i]"),
            By.XPath("//button[contains(.,'Tiếp tục mua sắm')]"),
            By.XPath("//a[contains(.,'Tiếp tục mua sắm')]")
        };

        public static readonly By[] RemoveItemButtons =
        {
            By.CssSelector("button[class*='remove' i], .trash, .delete"),
            By.XPath("//button[contains(.,'Xóa')]")
        };

        public static readonly By[] QuantityInputs =
        {
            By.CssSelector("input[type='number']"),
            By.CssSelector("input[name*='quantity' i], input[id*='quantity' i]"),
            By.CssSelector("input[class*='quantity' i]")
        };

        public static readonly By[] QuantityPlusButtons =
        {
            By.CssSelector("button[class*='plus' i], button[aria-label*='tăng' i]"),
            By.XPath("//button[contains(.,'+')]")
        };

        public static readonly By[] QuantityMinusButtons =
        {
            By.CssSelector("button[class*='minus' i], button[aria-label*='giảm' i]"),
            By.XPath("//button[contains(.,'-')]")
        };

        public static readonly By[] GrandTotalLabels =
        {
            By.CssSelector(".cart-total, .grand-total, [data-testid*='total' i]"),
            By.XPath("//*[contains(.,'Tổng tiền') or contains(.,'Grand Total')]")
        };
    }
}
