<br>

---

## III. GIAI ĐOẠN 3: CONSTRUCTION PHASE (THIẾT KẾ & TRIỂN KHAI)

### Bước 5: Thiết kế hướng đối tượng (Design Patterns & Deployment)

#### 1. Áp dụng Design Patterns trong mã nguồn
Dựa trên kiến trúc mã nguồn C# ASP.NET Core thực tế của dự án, hệ thống đang áp dụng các Design Pattern chuẩn sau:

*   **1. MVC (Model-View-Controller) Pattern (Biến thể API):**
    *   *Model:* Thể hiện qua các class trong thư mục `Models` (Entity Framework) dùng để mapping với DB và các thư mục `DTOs` (Data Transfer Objects) chứa Request/Response models để giao tiếp với Front-end.
    *   *View:* Trong dự án này, View được tách rời hoàn toàn thành một ứng dụng ReactJS độc lập (Frontend) chạy trên thư mục `frontend/src`.
    *   *Controller:* Các class trong thư mục `Controllers` (VD: `PhongController`, `ThanhToanController`) đóng vai trò tiếp nhận HTTP Request từ React, điều phối luồng xử lý và trả về JSON Response.
*   **2. Service Layer Pattern:**
    *   Dự án tách biệt hoàn toàn nghiệp vụ logic ra khỏi Controller bằng cách sử dụng các Service class (VD: `UserService`, `ThanhToanService`, `TokenService`). Điều này giúp Controller "gọn nhẹ" (Thin Controllers) và Service "dày" (Fat Services), dễ dàng tái sử dụng logic ở nhiều nơi.
*   **3. Dependency Injection (DI) Pattern:**
    *   Được áp dụng triệt để tại file `Program.cs`. Tất cả các Services đều được đăng ký vào IoC Container (Inversion of Control) với vòng đời Scoped: `builder.Services.AddScoped<PhongService>();`. Sau đó, các Controller sẽ Inject (tiêm) các service này thông qua Constructor (VD: `public PhongController(PhongService phongService)`). Điều này giúp giảm độ kết dính (loose coupling) và dễ dàng viết Unit Test.
*   **4. Repository Pattern (Thông qua Entity Framework Core):**
    *   EF Core bản thân nó đã là sự triển khai của Repository và UnitOfWork pattern thông qua `ApplicationDbContext` và giao diện `DbSet<T>`. Code không cần phải tự viết các hàm SQL thủ công mà sử dụng LINQ để thao tác dữ liệu.

#### 2. Sơ đồ Triển khai (Deployment Diagram)

Sơ đồ dưới đây mô tả cấu trúc vật lý mạng lưới triển khai hệ thống Web App "Quản lý phòng trọ":

```plantuml
@startuml
node "Client Device" {
  node "Trình duyệt Web (Chrome, Edge)" {
    component "React Frontend App" <<SPA>>
  }
}

node "Web Server (Kestrel / IIS)" {
  component "ASP.NET Core Web API" <<Backend>> {
    port "Port 5158"
    component "Controllers"
    component "Services"
    component "JWT Authentication"
  }
  folder "wwwroot" {
    artifact "Images (.jpg, .png)"
  }
}

node "Database Server" {
  database "SQL Server" {
    component "QuanLyPhongTro DB" <<Database>>
  }
}

"Trình duyệt Web (Chrome, Edge)" ..> "ASP.NET Core Web API" : "HTTPS / JSON (RESTful API)"
"ASP.NET Core Web API" ..> "SQL Server" : "TCP/IP (EF Core, ADO.NET)"
"Trình duyệt Web (Chrome, Edge)" ..> "wwwroot" : "HTTP GET (Static Files)"
@enduml
```

### Bước 6: Triển khai và mã hóa (Ánh xạ Database)

Sự chuyển đổi từ Mô hình khái niệm (Domain Model - Bước 3) sang Cơ sở dữ liệu SQL Server vật lý được thực hiện qua Entity Framework Core Model Configuration (`ApplicationDbContext.cs`). Dưới đây là các kỹ thuật ánh xạ (Mapping) chính đã áp dụng:

1.  **Ánh xạ Class -> Table:** Mỗi Class trong thư mục `Models` (VD: `User`, `Phong`) tương ứng với một bảng (Table) trong SQL Server (`Users`, `Phongs`).
2.  **Ánh xạ Attribute -> Column:** Thuộc tính `HoTen` kiểu `string` ánh xạ thành `NVARCHAR(MAX)`. `HashPassword` kiểu `byte[]` ánh xạ thành `VARBINARY`.
3.  **Khóa chính (Primary Key):** Các thuộc tính `IdUser`, `SoPhong`, `IdThanhToan` được chỉ định làm khóa chính (PK) thường đi kèm với Data Annotations `[Key]` hoặc thông qua Fluent API `.HasKey()`.
4.  **Khóa ngoại (Foreign Key) / Quan hệ:**
    *   *1-Nhiều (1-N):* Một Role có nhiều User. Bảng `Users` chứa cọt `IdRole` làm khóa ngoại tham chiếu đến bảng `Roles`. Thiết lập bằng Virtual Navigation Property: `public virtual Role Role { get; set; }`.
    *   *Nhiều-Nhiều (N-M):* Mối quan hệ giữa User và Dịch Vụ được giải quyết bằng bảng trung gian `SuDungs` với Composite Key (Khóa phức hợp gồm `IdUser` và `IdDichVu`).

### Bước 7: Kiểm thử và xác nhận (Test Case thực tế)

Dưới đây là 3 kịch bản kiểm thử (Test Case) cấp thiết nhất để đảm bảo chất lượng hệ thống:

**Test Case 1: Kiểm tra đăng nhập với tài khoản hợp lệ**
*   **Mục đích:** Xác nhận chức năng tạo JWT Token hoạt động đúng.
*   **Dữ liệu đầu vào:** Số điện thoại: "0987654321", Mật khẩu: "123456" (Account Admin).
*   **Các bước thực hiện:**
    1. Truy cập trang `/dang-nhap`.
    2. Điền SĐT và Mật khẩu.
    3. Nhấn nút "Đăng nhập".
*   **Kết quả mong đợi:** 
    *   Web trả về JSON chứa trường `token`.
    *   UI lưu Token vào Local Storage.
    *   Chuyển hướng thành công sang trang `/admin/dashboard`.

**Test Case 2: Kiểm tra chốt số điện nước bị lùi (Negative Test)**
*   **Mục đích:** Đảm bảo Validation logic "Chỉ số mới phải lớn hơn hoặc bằng chỉ số cũ".
*   **Dữ liệu đầu vào:** Phòng 101 có số điện cũ tháng trước là `150`. Nhập số điện cập nhật tháng này là `140`.
*   **Các bước thực hiện:**
    1. Vào tab Quản lý Hóa đơn -> Nhấn Tạo Phiếu.
    2. Chọn Phòng 101. Nhập Số điện mới: 140.
    3. Nhấn Lưu Phiếu Thu.
*   **Kết quả mong đợi:** 
    *   API trả về mã lỗi 400 Bad Request.
    *   Hệ thống không lưu dữ liệu vào bảng `ThanhToans`.
    *   Màn hình hiển thị thông báo lỗi: "Chỉ số mới không được nhỏ hơn chỉ số cũ".

**Test Case 3: Kiểm tra luồng tính tổng tiền (Positive Test)**
*   **Mục đích:** Xác minh công thức nhân đơn giá và cộng dồn ra đúng Total.
*   **Dữ liệu đầu vào:**
    *   Giá phòng 101: 2,000,000 VNĐ.
    *   Giá điện: 3,500 đ/kWh. Số cũ: 100, Số mới: 150 (Tiêu thụ 50 số).
    *   Giá nước: 20,000 đ/Khối. Số cũ: 10, Số mới: 15 (Tiêu thụ 5 khối).
*   **Các bước thực hiện:**
    1. Tạo hóa đơn cho phòng 101.
    2. Nhập số điện 150, số nước 15.
    3. Bấm Tạo phiếu.
*   **Kết quả mong đợi:** 
    *   Tiền điện: 50 * 3,500 = 175,000 VNĐ.
    *   Tiền nước: 5 * 20,000 = 100,000 VNĐ.
    *   Tổng tiền (`TongTien` trong DB): 2,000,000 + 175,000 + 100,000 = **2,275,000 VNĐ**.

---

## IV. GIAI ĐOẠN 4: TRANSITION PHASE (BẢO TRÌ & LẶP)

### Bước 8: Bảo trì và triển khai
Giai đoạn cuối cùng đưa sản phẩm ra môi trường thực tế và duy trì sức sống của phần mềm.

1.  **Kế hoạch Triển khai (Deployment Plan):**
    *   *Backend:* Publish dự án ASP.NET Core API dạng File-Folder hoặc Docker Container. Triển khai lên máy chủ ảo VPS (VD: DigitalOcean, Azure VM, AWS EC2) cài đặt Windows Server / Ubuntu và sử dụng Reverse Proxy (Nginx / IIS) để trỏ tên miền (Domain) và cài SSL (HTTPS).
    *   *Frontend:* Build production React app (`npm run build`). Đẩy thư mục tĩnh `build` lên các dịch vụ Hosting tĩnh miễn phí/giá rẻ tối ưu hóa CDN như Vercel, Netlify hoặc Host luôn lên IIS cùng Backend.
    *   *Database:* Tạo Database SQL Server trên VPS hoặc dùng dịch vụ Azure SQL Database RDS.
2.  **Phương án Sao lưu (Backup Plan):**
    *   Sử dụng tính năng SQL Server Agent Job để tự động Backup Full file `.bak` vào lúc 2h sáng mỗi ngày.
    *   Đồng bộ file `.bak` lên kho lưu trữ đám mây chuẩn (Google Drive / AWS S3) phòng trường hợp máy chủ vật lý gặp sự cố (Disaster Recovery).
3.  **Kế hoạch Bảo trì (Maintenance Pattern):**
    *   *Log system:* Tiếp tục sử dụng `ILogger` của .NET để ghi nhận log lỗi (Serilog) nhằm phát hiện sớm các API chạy chậm hoặc lỗi truy vấn CSDL.
    *   *Update chu kỳ:* Cập nhật các bản vá bảo mật cho các thư viện NuGet (JWT, EF Core) định kỳ 6 tháng một lần.

---

*(Báo cáo hoàn chỉnh gồm 4 giai đoạn & 8 bước theo chuẩn OOAD đã được tổng hợp xong)*
