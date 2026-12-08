# Đăng nhập Google cho khách hàng

1. Mở https://console.cloud.google.com/apis/credentials và chọn/tạo Google Cloud project.
2. Thiết lập Google Auth Platform (Branding, Audience, thông tin ứng dụng). Nếu ứng dụng đang Testing, thêm tài khoản thử nghiệm.
3. Tạo OAuth client ID loại Web application. Trong Authorized JavaScript origins thêm `https://localhost:7015`, `http://localhost:5022` và origin website production. Origin không chứa đường dẫn.
4. Điền Client ID dạng `...apps.googleusercontent.com` vào `Authentication:Google:ClientId` trong `API/appsettings.json`, hoặc biến môi trường `Authentication__Google__ClientId`. Mẫu key có trong `API/appsettings.example.json`. Không cần Client Secret cho luồng Google Identity Services này.
5. Khởi động lại API và truy cập `/dang-nhap` để dùng nút Google.

Server xác minh token Google và lưu liên kết bằng Google subject vào AspNetUserLogins. Tên và email được lưu trong AspNetUsers; số điện thoại do khách nhập khi đặt lịch (Google Sign In không trả số điện thoại). Đặt lịch thành công sẽ ghi nhớ tên/số điện thoại mới, dùng để điền sẵn các input có thể sửa ở `/dat-lich` lần sau.

Google chỉ đăng nhập khách hàng. Tài khoản Admin hoặc email trùng tài khoản cũ chưa liên kết Google phải dùng cách đăng nhập cũ. Google không tự liên kết tài khoản chỉ dựa trên email. Trang quản trị vẫn yêu cầu role Admin ở server.

Tài liệu Google: https://developers.google.com/identity/gsi/web/guides/get-google-api-clientid và https://developers.google.com/identity/gsi/web/guides/verify-google-id-token
