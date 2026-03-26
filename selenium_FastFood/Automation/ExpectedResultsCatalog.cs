using System.Collections.Generic;

namespace selenium_FastFood.Automation
{
    internal static class ExpectedResultsCatalog
    {
        private static readonly Dictionary<string, string> LoginExpected = new Dictionary<string, string>
        {
            { "TC_LOG_01", "Hiển thị đầy đủ các thành phần có trên UI hiện tại: Logo, Textbox Email, Textbox Password, nút Đăng nhập, link Quên mật khẩu." },
            { "TC_LOG_02", "Bắt buộc có icon ẩn/hiện; lần 1 hiện password dạng text và lần 2 ẩn lại dạng ***. Thiếu icon => FAIL." },
            { "TC_LOG_03", "Nhấn Tab chuyển focus liên tục qua các control khả dụng trên form login hiện tại." },
            { "TC_LOG_04", "Đăng nhập thành công và điều hướng về trang thành viên/trang chủ." },
            { "TC_LOG_05", "Không gọi API, báo lỗi UI tại Email: Vui lòng nhập địa chỉ email." },
            { "TC_LOG_06", "Không gọi API, báo lỗi UI tại Password: Vui lòng nhập mật khẩu." },
            { "TC_LOG_07", "Báo lỗi UI: Email không đúng định dạng." },
            { "TC_LOG_08", "Báo lỗi server: Email hoặc mật khẩu không chính xác." },
            { "TC_LOG_09", "Đăng nhập thất bại, báo lỗi: Email hoặc mật khẩu không chính xác." },
            { "TC_LOG_10", "Hệ thống tự trim khoảng trắng ở Email và đăng nhập thành công." },
            { "TC_LOG_11", "Báo lỗi UI: Email quá ngắn hoặc sai định dạng." },
            { "TC_LOG_12", "Đăng nhập thành công, chuyển hướng về trang chủ." },
            { "TC_LOG_13", "Đăng nhập thành công, chuyển hướng về trang chủ." },
            { "TC_LOG_14", "Không cho nhập ký tự thứ 51 hoặc báo lỗi email vượt quá 50 ký tự." },
            { "TC_LOG_15", "Báo lỗi UI: Mật khẩu phải chứa ít nhất 8 ký tự." },
            { "TC_LOG_16", "Đăng nhập thành công, chuyển hướng về trang chủ." },
            { "TC_LOG_17", "Đăng nhập thành công, chuyển hướng về trang chủ." },
            { "TC_LOG_18", "Không cho nhập ký tự thứ 21 vào ô Password." },
            { "TC_LOG_19", "Thông báo khóa tạm thời sau 5 lần nhập sai mật khẩu." },
            { "TC_LOG_20", "Đăng nhập thất bại và cảnh báo còn 1 lần thử trước khi bị khóa." },
            { "TC_LOG_21", "Email SQL injection bị chặn theo định dạng, không vượt quyền truy cập." },
            { "TC_LOG_22", "Email XSS bị chặn theo định dạng, script không bị thực thi." },
            { "TC_LOG_23", "Mở lại trình duyệt vẫn giữ trạng thái đăng nhập (theo cơ chế session/localStorage hiện tại)." },
            { "TC_LOG_24", "Nhấn Enter kích hoạt đăng nhập như click nút và đăng nhập thành công." },
            { "TC_LOG_25", "Nhấn Back không quay lại trang Login sau khi đã đăng nhập." },
            { "TC_LOG_26", "Email in hoa vẫn đăng nhập thành công (không phân biệt hoa/thường)." },
            { "TC_LOG_27", "Đăng nhập thành công trên Chrome, UI không vỡ layout." },
            { "TC_LOG_28", "Firefox chặn submit khi thiếu password và hiện cảnh báo mặc định." },
            { "TC_LOG_29", "Edge chặn submit email sai định dạng và hiện cảnh báo mặc định." },
            { "TC_LOG_30", "Đăng nhập thành công trên Safari; có thể gợi ý lưu mật khẩu iCloud Keychain." },
            { "TC_LOG_31", "Layout responsive tốt trên mobile, không có thanh cuộn ngang." },
            { "TC_LOG_32", "Mobile đăng nhập thành công và giữ session khi mở lại (theo cơ chế session hiện tại)." }
        };

        public static bool TryGetExpected(string caseId, out string expected)
        {
            return LoginExpected.TryGetValue(caseId, out expected);
        }
    }
}
