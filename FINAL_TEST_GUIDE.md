# 🎯 Hướng dẫn Test và Sửa Lỗi Thông Báo

## ✅ Đã sửa các vấn đề:

### 1. **Chỉ số điện/nước cũ không cập nhật**
- ✅ Thêm logic cập nhật chỉ số cũ sau khi tạo phiếu thành công
- ✅ Reset input số mới để chuẩn bị cho lần nhập tiếp theo
- ✅ Thêm console.log để debug

### 2. **Icon thông báo không hoạt động**
- ✅ Cải thiện NotificationBell với error handling
- ✅ Thêm loading indicator và error states
- ✅ Thêm debug logging chi tiết
- ✅ Thêm CSS cho loading và error messages

### 3. **Công cụ test thông báo**
- ✅ Tạo TestNotification component để test thủ công
- ✅ Inject vào tất cả các trang
- ✅ Cho phép tạo và fetch thông báo test

## 🧪 Hướng dẫn Test:

### Bước 1: Khởi động ứng dụng
```bash
# Backend
cd "d:\DEMO_DOAN1\DoAn1\QuanLyPhongTro"
dotnet run

# Frontend (mở terminal mới)
cd "d:\DEMO_DOAN1\DoAn1\frontend"
npm start
```

### Bước 2: Test chỉ số điện/nước
1. Đăng nhập với tài khoản chủ trọ
2. Vào trang Quản lý Thanh toán
3. Nhập số phòng và xem chỉ số cũ
4. Nhập chỉ số mới và tạo phiếu
5. **Kiểm tra:** Chỉ số cũ phải được cập nhật thành số mới vừa nhập
6. Nhập lần tiếp theo - chỉ số cũ phải là số vừa lưu

### Bước 3: Test thông báo với công cụ test
1. Sau khi đăng nhập, sẽ có popup test ở góc trên phải
2. **Test tạo thông báo:**
   - Nhập nội dung và click "📤 Tạo thông báo"
   - Kiểm tra icon chuông có hiển thị chấm đỏ không
   - Click chuông để xem thông báo mới
3. **Test fetch thông báo:**
   - Click "📥 Lấy thông báo" để kiểm tra API

### Bước 4: Test thông báo tự động
1. **Test thay đổi phòng:**
   - Chủ trọ sửa thông tin phòng
   - Người thuê phòng đó phải nhận thông báo
2. **Test thanh toán:**
   - Người thuê thanh toán
   - Chủ trọ và admin phải nhận thông báo

## 🔍 Kiểm tra Console Logs:

### Frontend (F12 → Console):
```
// Tìm các logs sau:
"NotificationBell mounted for user: [userId]"
"Fetching notifications for userId: [userId]"
"Making API call to: https://localhost:7143/api/thongbao/user/[userId]"
"Received notifications: [array]"
"Unread count: [number]"
"Cập nhật chỉ số cũ: {dienMoiNum: 100, nuocMoiNum: 50}"
```

### Backend (Console output):
```
// Tìm các logs sau:
"Getting notifications for user: [userId]"
"Querying notifications for userId: [userId]"
"Database query returned [count] notifications"
"Creating payment notification for payment: [paymentId]"
"Payment notifications created successfully"
```

## 🐛 Các lỗi thường gặp và cách sửa:

### ❌ "No userId found in localStorage"
**Sửa:** Đăng nhập lại và kiểm tra localStorage

### ❌ API 404/500 errors
**Sửa:** Kiểm tra backend đang chạy và đúng URL

### ❌ Database không có bảng ThongBao
**Sửa:** Chạy `dotnet ef database update`

### ❌ Không có thông báo được tạo
**Sửa:** Kiểm tra console backend có log tạo thông báo không

### ❌ Icon chuông không hiển thị
**Sửa:** Kiểm tra import NotificationBell trong HeaderPanel

## 📋 Checklist trước khi báo hoàn thành:

- [ ] Backend chạy không lỗi
- [ ] Frontend chạy không lỗi
- [ ] Database đã được cập nhật
- [ ] Chỉ số điện/nước cũ cập nhật đúng
- [ ] Icon chuông hiển thị cho user đã đăng nhập
- [ ] Tạo thông báo test thành công
- [ ] Thông báo tự động khi thay đổi phòng
- [ ] Thông báo tự động khi thanh toán
- [ ] Đánh dấu đã đọc hoạt động
- [ ] Responsive trên mobile

## 🚀 Sau khi test xong:

1. Xóa TestNotification khỏi App.js
2. Xóa console.log debug
3. Xóa file test không cần thiết
4. Triển khai production

Hãy test theo các bước trên và báo lại kết quả!
