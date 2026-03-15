# Hướng dẫn cài đặt và sử dụng hệ thống thông báo

## Backend

### 1. Cập nhật database
Chạy migration để tạo bảng ThongBao:
```bash
dotnet ef database update
```

### 2. Các API endpoints đã tạo:
- `GET /api/thongbao/user/{userId}` - Lấy danh sách thông báo của user
- `GET /api/thongbao/{id}` - Lấy chi tiết thông báo
- `POST /api/thongbao/{id}/read` - Đánh dấu đã đọc thông báo
- `POST /api/thongbao/user/{userId}/read-all` - Đánh dấu tất cả đã đọc
- `GET /api/thongbao/user/{userId}/unread-count` - Lấy số thông báo chưa đọc
- `POST /api/thongbao` - Tạo thông báo mới

### 3. Logic thông báo tự động:
- Khi chủ trọ sửa thông tin phòng → Tự động gửi thông báo cho người thuê phòng đó
- Khi người thuê thanh toán thành công → Tự động gửi thông báo cho chủ trọ và admin

## Frontend

### 1. Component NotificationBell
- Icon chuông hiển thị số lượng thông báo chưa đọc
- Click vào chuông để xem danh sách thông báo
- Tự động cập nhật mỗi 30 giây

### 2. Đã tích hợp vào HeaderPanel
- Hiển thị cho tất cả user đã đăng nhập
- Responsive design cho mobile

### 3. Các tính năng:
- Hiển thị chấm đỏ với số lượng thông báo chưa đọc
- Dropdown danh sách thông báo với icon theo loại
- Đánh dấu đã đọc khi click vào thông báo
- Nút "Đánh dấu tất cả đã đọc"
- Hiển thị thời gian tương đối (vừa xong, 5 phút trước, etc.)

## Cấu trúc thông báo

### Loại thông báo:
- `PHONG_THAYDOI` - Thay đổi thông tin phòng
- `THANHTOAN` - Thanh toán thành công
- `KHAC` - Các loại khác

### Icon tương ứng:
- 🏠 cho thông báo phòng
- 💰 cho thông báo thanh toán
- 📢 cho thông báo khác

## Lưu ý quan trọng

1. **Database**: Chạy migration trước khi khởi động ứng dụng
2. **Environment variables**: Đảm bảo REACT_APP_API_URL được cấu hình đúng
3. **Permissions**: Tất cả user đã đăng nhập đều có thể xem thông báo
4. **Real-time**: Hiện tại đang cập nhật mỗi 30 giây, có thể nâng cấp lên SignalR cho real-time

## Hướng dẫn sử dụng

1. Đăng nhập vào hệ thống với bất kỳ vai trò nào
2. Icon chuông sẽ xuất hiện ở header bên cạnh tên người dùng
3. Chấm đỏ trên chuông cho biết số thông báo chưa đọc
4. Click vào chuông để xem danh sách thông báo
5. Click vào thông báo để đánh dấu đã đọc
6. Sử dụng nút "Đánh dấu tất cả đã đọc" để xóa tất cả chấm đỏ

Hệ thống thông báo đã sẵn sàng sử dụng!
