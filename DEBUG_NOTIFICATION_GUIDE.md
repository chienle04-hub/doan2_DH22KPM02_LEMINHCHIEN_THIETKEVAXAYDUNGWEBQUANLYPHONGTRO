# 🐛 Hướng dẫn Debug Hệ Thống Thông Báo

## 🔍 Các bước kiểm tra và sửa lỗi

### 1. **Kiểm tra Console Browser**
Mở Developer Tools (F12) và kiểm tra tab Console:

```javascript
// Tìm các log messages sau:
// - "NotificationBell mounted for user: [userId] [userName]"
// - "Fetching notifications for userId: [userId]"
// - "Making API call to: https://localhost:7143/api/thongbao/user/[userId]"
// - "API response: [data]"
// - "Unread count: [count]"
```

### 2. **Kiểm tra Console Backend**
Kiểm tra output của backend khi chạy:

```bash
# Tìm các messages sau:
# - "Getting notifications for user: [userId]"
# - "Querying notifications for userId: [userId]"
# - "Database query returned [count] notifications"
# - "Creating notification: [title] for user [userId]"
# - "Notification saved to database successfully"
```

### 3. **Các lỗi thường gặp và cách sửa**

#### ❌ Lỗi: "No userId found in localStorage"
**Nguyên nhân:** Chưa đăng nhập hoặc userId không được lưu
**Sửa:** Đăng nhập lại và kiểm tra localStorage có `userId` không

#### ❌ Lỗi: API 404 Not Found
**Nguyên nhân:** Backend chưa chạy hoặc sai URL
**Sửa:** 
- Kiểm tra backend đang chạy tại `https://localhost:7143`
- Kiểm tra route `api/thongbao/user/{userId}` có tồn tại không

#### ❌ Lỗi: Database không có bảng ThongBao
**Nguyên nhân:** Chưa chạy migration
**Sửa:** Chạy `dotnet ef database update`

#### ❌ Lỗi: Không có thông báo được tạo
**Nguyên nhân:** Logic tạo thông báo không được gọi
**Sửa:** Kiểm tra console backend có log "Creating notification" không

### 4. **Test thủ công tạo thông báo**

Sử dụng Postman hoặc curl để test API:

```bash
# Tạo thông báo test
POST https://localhost:7143/api/thongbao
Content-Type: application/json

{
    "tieuDe": "Test thông báo",
    "noiDung": "Đây là thông báo test",
    "idUserNhan": "[USER_ID_CUA_BAN]",
    "idUserTao": "SYSTEM",
    "loaiThongBao": "KHAC",
    "duongDan": "/test"
}
```

### 5. **Kiểm tra database**

```sql
-- Kiểm tra bảng ThongBao có tồn tại không
SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'ThongBaos';

-- Kiểm tra dữ liệu thông báo
SELECT TOP 10 * FROM ThongBaos ORDER BY NgayTao DESC;

-- Kiểm tra thông báo của user cụ thể
SELECT * FROM ThongBaos WHERE IdUserNhan = '[USER_ID]';
```

### 6. **Sử dụng component debug**

Tạm thời thay thế NotificationBell bằng NotificationBell_Debug để có thêm thông tin:

```jsx
// Trong HeaderPanel.jsx
import NotificationBell from "./NotificationBell_Debug";
```

### 7. **Kiểm tra các vấn đề về CORS**

Nếu có lỗi CORS, kiểm tra:
- Backend có cho phép origin của frontend không
- Frontend đang gọi đúng URL API không

### 8. **Checklist cuối cùng**

- [ ] Backend đang chạy và không có lỗi
- [ ] Database đã được cập nhật với bảng ThongBao
- [ ] User đã đăng nhập và có userId trong localStorage
- [ ] API endpoint `api/thongbao/user/{userId}` trả về 200 OK
- [ ] Console không có lỗi JavaScript
- [ ] Logic tạo thông báo được gọi khi có thay đổi
- [ ] Component NotificationBell hiển thị đúng userId

## 🚀 Sau khi sửa lỗi

1. Xóa tất cả console.log debug
2. Thay lại NotificationBell gốc
3. Test lại toàn bộ chức năng
4. Kiểm tra trên nhiều vai trò (khách thuê, chủ trọ, admin)

Hãy làm theo các bước trên và báo lại kết quả!
