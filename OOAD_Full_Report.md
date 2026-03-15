# BÁO CÁO PHÂN TÍCH VÀ THIẾT KẾ HỆ THỐNG - QUẢN LÝ PHÒNG TRỌ
*(Phân tích theo quy trình OOAD - 4 Giai đoạn, 8 Bước)*

---

## I. GIAI ĐOẠN 1: INCEPTION PHASE (KHỞI TẠO)

### Bước 1: Thu thập và xác định yêu cầu

#### 1. Các Actor (Tác nhân) của hệ thống
Dựa trên phân tích cơ chế cấp phát JWT Token và bảng `Roles` trong hệ thống:
*   **Admin (Chủ trọ):** Tác nhân có quyền cao nhất. Thực hiện mọi tác vụ CRUD (Thêm/Sửa/Xóa) liên quan đến Phòng, Dịch vụ, Người dùng, Role, Hóa đơn và Thống kê.
*   **Khách thuê (Tenant):** Tác nhân được cấp quyền hạn chế sau khi đăng nhập. Chỉ xem thông tin phòng của mình, xem lịch sử hóa đơn thanh toán và nhận thông báo từ chủ trọ.
*   **Khách vãng lai (Guest):** Tác nhân chưa xác thực. Chỉ có thể xem danh sách phòng trống, đăng ký thuê phòng và sử dụng Chatbot AI trên trang chủ.

#### 2. Danh sách Use Case thực tế
1. Đăng nhập hệ thống (UC_Login)
2. Đăng xuất (UC_Logout)
3. Đổi mật khẩu (UC_ChangePassword)
4. Quên mật khẩu & OTP (UC_ForgotPassword)
5. Đăng ký thuê phòng (UC_RegisterTemp)
6. Quản lý Role (UC_RoleMan)
7. Quản lý hồ sơ khách thuê (UC_UserMan)
8. Quản lý thông tin Phòng (UC_RoomMan)
9. Quản lý Hình ảnh phòng (UC_ImageMan)
10. Xem & Tìm kiếm phòng (UC_ViewRoom)
11. Quản lý danh mục Dịch vụ (UC_ServiceMan)
12. Đăng ký dịch vụ cho khách (UC_AssignService)
13. Cập nhật chỉ số định kỳ (UC_MeterUpdate)
14. Tính & Tạo PTT (UC_Invoice)
15. Xác nhận thanh toán (UC_PaymentUpdate)
16. In/Xem Phiếu Thu (UC_ViewInvoice)
17. Thống kê Doanh thu (UC_Report)
18. Gửi & Quản lý Thông báo (UC_SendNotify)
19. Nhận & Đọc Thông báo (UC_ReadNotify)
20. Trò chuyện Chatbot AI (UC_Chatbot)

#### 3. Sơ đồ Use Case tổng quát (PlantUML)

```plantuml
@startuml
left to right direction
skinparam packageStyle rectangle
skinparam actorStyle awesome

actor "Admin (Chủ trọ)" as Admin
actor "Khách thuê" as Tenant
actor "Khách vãng lai" as Guest

rectangle "Hệ thống Quản lý nhà trọ" {
    package "Tài khoản & Xác thực" {
        usecase "Đăng nhập hệ thống" as UC_Login
        usecase "Đổi/Quên mật khẩu" as UC_Password
        usecase "Đăng ký thuê phòng" as UC_Register
        usecase "Quản lý Role & User" as UC_UserMan
    }
    package "Phòng & Dịch vụ" {
        usecase "Quản lý Phòng & Ảnh" as UC_RoomMan
        usecase "Xem & Tìm kiếm phòng" as UC_ViewRoom
        usecase "Cấu hình Dịch vụ" as UC_ServiceMan
        usecase "Gán Dịch vụ vào Phòng" as UC_AssignService
    }
    package "Hóa đơn & Thanh toán" {
        usecase "Ghi chỉ số Điện/Nước" as UC_Meter
        usecase "Tính & Tạo Phiếu Thu" as UC_Invoice
        usecase "Xác nhận thanh toán" as UC_Payment
        usecase "Xem/In Phiếu Thu" as UC_ViewInvoice
    }
    package "Tương tác & Báo cáo" {
        usecase "Gửi Thông báo" as UC_SendNotify
        usecase "Đọc Thông báo" as UC_ReadNotify
        usecase "Thống kê Doanh thu" as UC_Report
        usecase "Khám phá Chatbot" as UC_Chatbot
    }
}

Guest --> UC_Register
Guest --> UC_ViewRoom
Guest --> UC_Chatbot
Guest --> UC_Login

Tenant --> UC_Login
Tenant --> UC_Password
Tenant --> UC_ViewRoom
Tenant --> UC_ViewInvoice
Tenant --> UC_ReadNotify

Admin --> UC_Login
Admin --> UC_Password
Admin --> UC_UserMan
Admin --> UC_RoomMan
Admin --> UC_ViewRoom
Admin --> UC_ServiceMan
Admin --> UC_AssignService
Admin --> UC_Meter
Admin --> UC_Invoice
Admin --> UC_Payment
Admin --> UC_ViewInvoice
Admin --> UC_Report
Admin --> UC_SendNotify

UC_Invoice ..> UC_Meter : <<include>>
UC_Payment ..> UC_Invoice : <<extend>>
@enduml
```

#### 4. Đặc tả chi tiết TẤT CẢ các Use Case

*(Bảng đặc tả sau đây bao quát 100% các Use Case trong hệ thống Quản lý nhà trọ)*

**I. NHÓM TÀI KHOẢN & XÁC THỰC**

| Tên Use Case | 1. Đăng nhập hệ thống (`UserDangNhap`) |
| :--- | :--- |
| **Actor chính** | Admin, Khách thuê |
| **Mục đích** | Xác thực danh tính và cấp Token để phân quyền truy cập. |
| **Tiền điều kiện** | Có tài khoản trong hệ thống và `TrangThai = true`. |
| **Luồng sự kiện chính** | 1. Actor nhập SĐT và Mật khẩu. <br>2. Hệ thống tìm SĐT trong `Users`. <br>3. Băm mật khẩu nhập với `Salt` của tài khoản và so sánh với `HashPassword`. <br>4. Nếu khớp, sinh JWT Token theo Role.<br>5. Trả JWT cho Frontend. |
| **Luồng ngoại lệ** | Nhập sai tài khoản/mật khẩu -> Báo lỗi "Sai thông tin". <br>Tài khoản bị vô hiệu hóa -> Báo lỗi. |
| **Hậu điều kiện** | Actor được chuyển đến giao diện tương ứng (Admin/Tenant). |

| Tên Use Case | 2. Đăng xuất (`DangXuat`) |
| :--- | :--- |
| **Actor chính** | Admin, Khách thuê |
| **Mục đích** | Hủy phiên làm việc hiện tại của người dùng. |
| **Tiền điều kiện** | Đã đăng nhập (có JWT Token). |
| **Luồng sự kiện chính** | 1. Actor nhấn Đăng xuất. <br>2. Hệ thống gọi API hủy phiên làm việc. <br>3. Thêm Token hiện tại vào bảng `RevokedTokens` để ngăn tái sử dụng. |
| **Luồng ngoại lệ** | Token đã hết hạn từ trước -> Vẫn cho phép dọn dẹp trình duyệt. |
| **Hậu điều kiện** | Frontend xóa Token, đưa về màn hình Đăng nhập. |

| Tên Use Case | 3. Đổi mật khẩu (`DoiMatKhau`) |
| :--- | :--- |
| **Actor chính** | Admin, Khách thuê |
| **Mục đích** | Cập nhật mật khẩu cá nhân mới để tăng cường bảo mật. |
| **Tiền điều kiện** | Đã đăng nhập hệ thống. |
| **Luồng sự kiện chính** | 1. Actor nhập mật khẩu cũ và mới. <br>2. Hệ thống kiểm tra Hash của mật khẩu cũ. <br>3. Tạo Salt mới và băm mật khẩu mới. <br>4. Lưu vào bảng `Users`. |
| **Luồng ngoại lệ** | Nhập sai mật khẩu cũ -> Báo lỗi "Mật khẩu cũ không đúng". |
| **Hậu điều kiện** | Cột `Salt` và `HashPassword` trong `Users` được cập nhật. |

| Tên Use Case | 4. Quên mật khẩu & OTP (`QuenMatKhau`, `VerifyOtp`, `ResetPassword`) |
| :--- | :--- |
| **Actor chính** | Admin, Khách thuê |
| **Mục đích** | Phục hồi quyền truy cập khi không nhớ mật khẩu. |
| **Tiền điều kiện** | Không cần nâng quyền, tài khoản phải có Email hợp lệ. |
| **Luồng sự kiện chính** | 1. Actor nhập Email. <br>2. Hệ thống gửi mã số OTP 6 số qua Email và gán thời hạn vào `ResetOtpExpiry`. <br>3. Actor nhập OTP -> API Check hợp lệ. <br>4. Actor nhập pass mới -> Đổi pass thành công. |
| **Luồng ngoại lệ** | Nhập sai OTP hoặc OTP quá hạn -> Báo lỗi. |
| **Hậu điều kiện** | Mật khẩu mới cập nhật vào `Users`, xóa mã OTP cũ. |

| Tên Use Case | 5. Đăng ký thuê phòng (`UserDangKy`) |
| :--- | :--- |
| **Actor chính** | Khách vãng lai |
| **Mục đích** | Để khách tự đăng ký tài khoản thuê một phòng trống. |
| **Tiền điều kiện** | Không cần đăng nhập. |
| **Luồng sự kiện chính** | 1. Guest chọn phòng và nhập thủ công thông tin CCCD, SĐT, Họ tên, Pass.<br> 2. Hệ thống chọn phòng (đảm bảo tình trạng = trống). <br>3. Sinh Salt và băm mật khẩu. <br>4. Lưu user mới với Role mặc định là Khách thuê. |
| **Luồng ngoại lệ** | SĐT đã tồn tại hoặc Phòng đã có người thuê -> Hệ thống từ chối. |
| **Hậu điều kiện** | Bản ghi mới tồn tại ở bảng `Users`. `Phongs.TinhTrang` chuyển từ trống sang Đã thuê. |

| Tên Use Case | 6. Quản lý Người dùng (CRUD) (`ThemUser`, `SuaUser`, `XoaUser`...) |
| :--- | :--- |
| **Actor chính** | Admin |
| **Mục đích** | Chủ trọ thao tác thêm khách thuê, sửa thông tin CCCD, khóa hoặc tìm kiếm khách. |
| **Tiền điều kiện** | Đăng nhập bằng tài khoản Admin. |
| **Luồng sự kiện chính** | 1. Admin vào danh sách User. <br>2. Điền thông tin cá nhân khách vào form. <br>3. Gán Role và Phòng. <br>4. Hệ thống insert/update bảng `Users`. |
| **Luồng ngoại lệ** | Cập nhật thông tin số điện thoại trùng lặp -> Từ chối. |
| **Hậu điều kiện** | Cấu trúc dữ liệu trong `Users` bị thay đổi tùy theo hành động. |

| Tên Use Case | 7. Quản lý Vai trò (Role) (`ThemRole`...) |
| :--- | :--- |
| **Actor chính** | Admin |
| **Mục đích** | Cấu hình cấp bậc trong hệ thống. |
| **Tiền điều kiện** | Đăng nhập bằng SuperAdmin/Admin. |
| **Luồng sự kiện chính** | 1. Admin định nghĩa Role mới (VD: Quản lý chi nhánh). <br>2. Lưu mã vào bảng `Roles`. |
| **Luồng ngoại lệ** | Tên Role trùng -> Báo lỗi. |
| **Hậu điều kiện** | Có Role mới để gán cho User. |

**II. NHÓM QUẢN LÝ PHÒNG & HÌNH ẢNH**

| Tên Use Case | 8. Quản lý thông tin Phòng (`ThemPhong`, `SuaPhong`, `XoaPhong`) |
| :--- | :--- |
| **Actor chính** | Admin |
| **Mục đích** | Cập nhật giá, thêm phòng mới hoặc báo đang sửa chữa. |
| **Tiền điều kiện** | Đăng nhập Admin. |
| **Luồng sự kiện chính** | 1. Admin gõ số phòng "101", giá "1.500.000". <br>2. Submit dữ liệu.<br>3. API Add/Update vào table `Phongs`. |
| **Luồng ngoại lệ** | Xóa phòng đang có người thuê -> Báo lỗi khóa ngoại. |
| **Hậu điều kiện** | Bản ghi thuộc table `Phongs` được cập nhật. |

| Tên Use Case | 9. Xem & Tìm kiếm Phòng (`XemTatCaPhong`, `TimKiemPhong`...) |
| :--- | :--- |
| **Actor chính** | Admin, Khách, vãng lai |
| **Mục đích** | Quan sát danh sách phòng theo bộ lọc (Giá, trống, ...). |
| **Tiền điều kiện** | Phân quyền công khai cho phép gọi được. |
| **Luồng sự kiện chính** | 1. Truyền tham số `giaPhong`, `tinhTrang` vào query API. <br>2. Hệ thống gọi Entity Framework lọc kết quả trả về JSON array. |
| **Luồng ngoại lệ** | Không có phòng nào thỏa tiêu chí -> Trả về mảng rỗng `[]`. |
| **Hậu điều kiện** | View cập nhật danh sách hiển thị. Không thay đổi DB. |

| Tên Use Case | 10. Quản lý Hình ảnh Phòng (`ThemAnh`, `XoaAnh`, `XemAnh`...) |
| :--- | :--- |
| **Actor chính** | Admin |
| **Mục đích** | Lưu và hiện ảnh thực tế. |
| **Tiền điều kiện** | Đăng nhập Admin. File hình đủ chất lượng. |
| **Luồng sự kiện chính** | 1. Admin upload ảnh (Multipart Form). <br>2. Code C# parse file, save vào thư mục vật lý `wwwroot`. <br>3. Lưu đường dẫn (Path) vào bảng `Anhs`. |
| **Luồng ngoại lệ** | File giả mạo hoặc dung lượng > Limit -> Báo lỗi. |
| **Hậu điều kiện** | Có file mới trên ổ cứng Server và có liên kết trong DB (Bảng `Anhs`). |

**III. NHÓM QUẢN LÝ DỊCH VỤ**

| Tên Use Case | 11. Quản lý danh mục Dịch vụ (`ThemDichVu`...) |
| :--- | :--- |
| **Actor chính** | Admin |
| **Mục đích** | Thay đổi giá cước Điện, Nước, Vệ Sinh... do lạm phát/thị trường thay đổi. |
| **Tiền điều kiện** | Đăng nhập Admin. |
| **Luồng sự kiện chính** | 1. Admin thay đổi số tiền Dien=3500, Nuoc=20000. <br>2. Code update cột `Gia` của bảng `DichVus`. |
| **Luồng ngoại lệ** | Xóa cứng dịch vụ đang cấu hình trong phiếu thanh toán -> Lỗi Ràng buộc. |
| **Hậu điều kiện** | Tất cả phiếu thu trong kỳ tiếp theo sẽ hạch toán theo giá mới. |

| Tên Use Case | 12. Gán dịch vụ cho khách (`CreateSuDung`...) |
| :--- | :--- |
| **Actor chính** | Admin |
| **Mục đích** | Khách chỉ xài dịch vụ nào thì gán trả dịch vụ đó (Vd: Khách A gửi 2 xe). |
| **Tiền điều kiện** | Admin đăng nhập. |
| **Luồng sự kiện chính** | 1. Chọn User và DichVu. Nhập số lượng.<br> 2. Insert vào bảng trung gian `SuDungs`. |
| **Luồng ngoại lệ** | Gán sai loại dịch vụ -> Code báo Data Validation. |
| **Hậu điều kiện** | Sinh record ở bảng `SuDung`, chi phối công thức tính tiền hàng tháng. |

**IV. NHÓM HÓA ĐƠN & THANH TOÁN**

| Tên Use Case | 13. Cập nhật chỉ số định kỳ (`CapNhatChiSoCu`) |
| :--- | :--- |
| **Actor chính** | Admin |
| **Mục đích** | Chốt sổ đồng hồ đầu vào. |
| **Tiền điều kiện** | Admin đăng nhập. |
| **Luồng sự kiện chính** | 1. Admin đi coi đồng hồ và nhập số tổng mới lên App. <br>2. API push số này lưu vào `ChiSoDongHos` kèm `DateTime.Now`. |
| **Luồng ngoại lệ** | Gõ số sai lệch < số chu kỳ trước -> API Validate catch. |
| **Hậu điều kiện** | Tiền đề để module `Tính Tiền` hoạt động. |

| Tên Use Case | 14. Tính & Tạo PTT (`TinhTongTienPhong`, `TaoPhieuThanhToan`) |
| :--- | :--- |
| **Actor chính** | Admin |
| **Mục đích** | Tự động sinh biên lai chốt số công nợ. |
| **Tiền điều kiện** | Phải là Admin. |
| **Luồng sự kiện chính** | 1. Nhập Số phòng và chỉ số mới. <br>2. Logic dịch vụ lấy số mới - số đồng hồ cũ = Lượng tiêu thụ. <br>3. Thành tiền = Số tiêu thụ * Đơn giá dịch vụ (`DichVu`). <br>4. Tổng bill = Thành tiền + Giá cơ bản phòng. <br>5. Lưu snapshot giá và xuất phiếu lưu `ThanhToans`. |
| **Luồng ngoại lệ** | Hệ thống thiếu số liệu điện nước cũ -> Báo phải cập nhật số đồng hồ trước khi lập phiếu. |
| **Hậu điều kiện** | Một phiếu nợ mới ra đời với `DaThanhToan=False`. |

| Tên Use Case | 15. Xác nhận thanh toán (`CapNhatDaThanhToan`, `CapNhatPhuongThanhToan`) |
| :--- | :--- |
| **Actor chính** | Admin |
| **Mục đích** | Xác nhận khách đã đóng tiền. |
| **Tiền điều kiện** | Admin đang đăng nhập. |
| **Luồng sự kiện chính** | 1. Nhận được CK / Tiền mặt. <br>2. Bấm Tick đã thu. <br>3. API trỏ đến `ThanhToans` Update `DaThanhToan = True`, Pttt = "Chuyển khoản". |
| **Luồng ngoại lệ** | Lỗi ID không tìm thấy thanh toán -> Không update được. |
| **Hậu điều kiện** | Dừng nhắc nợ phiếu này, đưa vào số liệu thống kê. |

| Tên Use Case | 16. In/Xem Phiếu Thu (`XemPhieuThu`, `LayChiTietPhieuThu`) |
| :--- | :--- |
| **Actor chính** | Admin, Khách |
| **Mục đích** | Minh bạch công nợ cho khách tham chiếu. |
| **Tiền điều kiện** | Đăng nhập. |
| **Luồng sự kiện chính** | 1. Nhấn xem hóa đơn. <br>2. Hệ thống query join bảng `ThanhToans` và lấy các `Snapshot` đơn giá cũ để show giao diện bóc tách mục (Điện, Nước, Phí khác). |
| **Luồng ngoại lệ** | Khách thuê thử xem hóa đơn không thuộc phòng mình -> Chặn truy cập. |
| **Hậu điều kiện** | Dữ liệu không thay đổi. |

| Tên Use Case | 17. Thống kê Báo cáo (`ThongKeDoanhThu`) |
| :--- | :--- |
| **Actor chính** | Admin |
| **Mục đích** | Admin kiểm toán dòng tiền kinh doanh. |
| **Tiền điều kiện** | Admin đăng nhập. |
| **Luồng sự kiện chính** | 1. Setup Time range: 01/2026 - 12/2026. <br>2. DB Group by tháng các hóa đơn thu thành công. <br>3. Xuất ra con số Array doanh thu đẩy lên Chart Frontend. |
| **Luồng ngoại lệ** | Không có giao dịch thì trả mảng 0. |
| **Hậu điều kiện** | Report View được sinh ra trên UI. |

**V. NHÓM TƯƠNG TÁC**

| Tên Use Case | 18. Gửi & Quản lý Thông báo (`TaoThongBao`) |
| :--- | :--- |
| **Actor chính** | Admin |
| **Mục đích** | Tool nội bộ liên lạc với khách trọ. |
| **Tiền điều kiện** | Admin đăng nhập. |
| **Luồng sự kiện chính** | 1. Nhập tiêu đề và gửi đích danh `IdUserNhan`. <br>2. Insert DB `ThongBaos` (`DaDoc=False`). |
| **Luồng ngoại lệ** | Nhắn cho User bị Ban -> Vẫn gửi nhưng User không log vào xem được. |
| **Hậu điều kiện** | Báo số lượng chưa đọc tăng lên +1. |

| Tên Use Case | 19. Nhận & Đọc Thông báo (`GetThongBaosByUser`, `DaDocThongBao`) |
| :--- | :--- |
| **Actor chính** | Khách thuê |
| **Mục đích** | Xem lời nhắc khẩn cấp của chủ. |
| **Tiền điều kiện** | Khách đăng nhập. |
| **Luồng sự kiện chính** | 1. Khách click vào quả chuông trên Header. <br>2. Fetch danh sách tin. <br>3. Call API `DaDocThongBao` để mark read tín hiệu. |
| **Luồng ngoại lệ** | None |
| **Hậu điều kiện** | Update `DaDoc = True` ở bảng `ThongBaos`. |

| Tên Use Case | 20. Trò chuyện Chatbot AI (`HoiChatBot`) |
| :--- | :--- |
| **Actor chính** | Guest |
| **Mục đích** | Tham vấn AI giải đáp câu hỏi trên trang chủ. |
| **Tiền điều kiện** | Mở Web. |
| **Luồng sự kiện chính** | 1. Người dùng nhắn vô dialog hộp thoại. <br>2. Server check intent qua Controller. <br>3. Trả Text phản hồi. |
| **Luồng ngoại lệ** | Server AI sập -> Fallback message "Không hoạt động". |
| **Hậu điều kiện** | Không dính líu DB chính. |

| Tên Use Case | 21. Health Check (`Get` API Y tế hệ thống) |
| :--- | :--- |
| **Actor chính** | Server / DevOps |
| **Mục đích** | Ping máy chủ có bị treo không. |
| **Tiền điều kiện** | None. |
| **Luồng sự kiện chính** | 1. Load /api/healthcheck. <br>2. Response: "Alive". |
| **Luồng ngoại lệ** | Server Error -> Timed Out. |
| **Hậu điều kiện** | Không đổi DB. |

---

## II. GIAI ĐOẠN 2: ELABORATION PHASE (PHÂN TÍCH)

### Bước 2: Phân tích yêu cầu chi tiết (Activity Diagram)

***Mã PlantUML cho luồng 'Đăng nhập':***

```plantuml
@startuml
|Frontend (Khách/Chủ)|
start
:Nhập SĐT + Mật khẩu;
:Click "Đăng nhập";

|Backend (API & UserService)|
:Nhận Request;
:Tìm User theo SĐT;
if (User tồn tại?) then (Có)
  if (TrangThai == True?) then (True)
    :Lấy Salt của DB;
    :Băm Pass nhập với Salt;
    if (Khớp HashPassword?) then (Khớp)
      :Tạo Token (TokenService);
      :Ký JWT (Role, Name, Sdt);
      :Trả về Token 200 OK;
      
      |Frontend (Khách/Chủ)|
      :Lưu Token (Local/Cookie);
      :Chuyển hướng Web Dashboard;
      stop
    else (Không khớp)
      |Backend (API & UserService)|
      :Return 400 "Sai mật khẩu";
    endif
  else (False)
    :Return 400 "Khóa tài khoản";
  endif
else (Không)
  :Return 400 "Sai SĐT";
endif

|Frontend (Khách/Chủ)|
:Hiển thị lỗi Toast;
stop
@enduml
```

***Mã PlantUML cho luồng 'Tính tiền & Tạo phiếu thanh toán':***

```plantuml
@startuml
|Admin (Chủ trọ)|
start
:Mở form Tạo Phiếu Thu;
:Chọn Số phòng;
:Nhập Chỉ số Điện MỚI;
:Nhập Chỉ số Nước MỚI;
:Bấm "Tạo hóa đơn";

|Hệ thống (ThanhToanService)|
:Lấy Giá cơ bản (Phongs);
:Lấy Đơn giá DV (DichVus);
:Lấy Chỉ số CŨ (ChiSoDongHos);

if (Chỉ số Mới >= Chỉ số Cũ?) then (Đúng)
  :Lưu Chỉ số Mới -> ChiSoDongHos;
  :Khoản 1: Điện = (Mới - Cũ) * Giá Điện;
  :Khoản 2: Nước = (Mới - Cũ) * Giá Nước;
  :Khoản 3: Phí khác (Rác, Wifi...);
  :Tổng tiền = Phí DV + Giá Phòng;
  :Tạo Snapshot (bảo lưu Đơn giá lúc tính);
  :Lưu DB bảng ThanhToans (Status: Chưa TT);
  :Return Success;
  
  |Admin (Chủ trọ)|
  :Hiện thông báo Tạo phiếu thành công;
  stop
else (Sai)
  |Hệ thống (ThanhToanService)|
  :Return Error "Chỉ số mới < cũ";
  
  |Admin (Chủ trọ)|
  :Hiện Popup cấu cảnh báo;
  stop
endif
@enduml
```

### Bước 3: Xây dựng mô hình khái niệm (Domain Model / Class Diagram)

Dựa trên Entity Framework Core Models trong dự án:

```plantuml
@startuml
skinparam classAttributeIconSize 0

class User {
  +IdUser: string [PK]
  +HoTen: string
  +Sdt: string
  +HashPassword: byte[]
  +Salt: byte[]
  +NgayBd: DateTime
  +NgayKt: DateTime
  +TrangThai: bool
  +IdRole: string [FK]
  +SoPhong: string [FK]
}

class Role {
  +IdRole: string [PK]
  +TenRole: string
  +Mota: string
}

class Phong {
  +SoPhong: string [PK]
  +GiaPhong: double
  +TinhTrang: bool
  +TrangThai: bool
}

class Anh {
  +IdAnh: string [PK]
  +DuongDan: string
  +SoPhong: string [FK]
}

class DichVu {
  +IdDichVu: string [PK]
  +TenDv: string
  +Gia: double
  +DonVi: string
}

class ChiSoDongHo {
  +IdChiSo: string [PK]
  +Loai: string (Dien/Nuoc)
  +ChiSo: int
  +NgayNhap: DateTime
  +SoPhong: string [FK]
}

class ThanhToan {
  +IdThanhToan: string [PK]
  +NgayTt: DateTime
  +TongTien: double
  +DaThanhToan: bool
  +Pttt: string
  +GiaPhongSnapshot: double
  +SoPhong: string [FK]
  +IdUser: string [FK]
}

class ThongBao {
  +IdThongBao: string [PK]
  +TieuDe: string
  +NoiDung: string
  +DaDoc: bool
  +IdUserNhan: string [FK]
  +IdUserTao: string [FK]
}

class SuDung {
  +IdUser: string [PK, FK]
  +IdDichVu: string [PK, FK]
  +SoLuong: int
}

Role "1" -- "*" User : Has
Phong "1" -- "*" User : RentedBy
Phong "1" -- "*" Anh : Contains
Phong "1" -- "*" ChiSoDongHo : Measured
Phong "1" -- "*" ThanhToan : BilledFor
User "1" -- "*" ThanhToan : Pays
User "1" -- "*" ThongBao : Receives
User "1" -- "*" ThongBao : Creates
User "1" -- "*" SuDung
DichVu "1" -- "*" SuDung
@enduml
```

### Bước 4: Phân tích hướng đối tượng (Sequence Diagram)

***Mã PlantUML Luồng Đóng tiền (Cập nhật Đã Thanh toán):***

```plantuml
@startuml
actor Admin
boundary "React UI (XemPhieuThu)" as UI
control "ThanhToanController" as Ctrl
entity "ThanhToanService" as Service
database "SQL Server (EF Core)" as DB

Admin -> UI : Click "Xác nhận duyệt" (PTTT: Chuyển khoản)
activate UI

UI -> Ctrl : HTTP PUT /api/thanhtoan/cap-nhat-da-thanh-toan\n(IdThanhToan, PhuongThuc)
activate Ctrl

Ctrl -> Service : CapNhatTrangThaiThanhToan(id, phuongThuc)
activate Service

Service -> DB : FindAsync(IdThanhToan)
activate DB
DB --> Service : ThanhToan entity
deactivate DB

Service -> Service : Update DaThanhToan = True\nUpdate Pttt = "Chuyển khoản"\nUpdate NgayTt = Now
Service -> DB : SaveChangesAsync()
activate DB
DB --> Service : Lệnh commit SUCCESS
deactivate DB

Service --> Ctrl : bool (True)
deactivate Service

Ctrl --> UI : 200 OK
deactivate Ctrl

UI -> Admin : Hiện Toast Alert "Cập nhật thành công!"\nĐổi màu badge sang Xanh lá
deactivate UI
@enduml
```
