# Deploy Backend để Fix Lỗi API

## Vấn đề hiện tại:
- Frontend đang báo lỗi: "API endpoint không tồn tại hoặc lỗi server"
- Backend chưa được build và chạy với migration mới

## Các bước cần làm:

### 1. Fix lỗi build backend
Mở file `QuanLyPhongTro\Controllers\PhongController.cs` và sửa:
```csharp
// Thay thế:
if (request.GiaPhong.HasValue)
// Bằng:
if (request.GiaPhong != null)
```

### 2. Build và chạy migration
```bash
cd "d:\DEMO_DOAN1\DoAn1\QuanLyPhongTro"

# Apply migration để thêm cột ChiSoDienCu, ChiSoNuocCu
dotnet ef database update

# Build project
dotnet build

# Chạy server
dotnet run
```

### 3. Kiểm tra API endpoints
Khi backend chạy, test các endpoint:

#### Lấy chỉ số cũ:
```bash
curl -X GET "http://localhost:5000/api/thanh-toan/chi-so-cu?soPhong=101"
```

#### Cập nhật chỉ số cũ:
```bash
curl -X PUT "http://localhost:5000/api/thanh-toan/cap-nhat-chi-so-cu" \
  -H "Content-Type: application/json" \
  -d '{"soPhong":"101","chiSoDienCu":250,"chiSoNuocCu":150}'
```

### 4. Bật lại API trong frontend
Mở file `frontend/src/pages/ThanhToanPage.jsx` và:
1. Xóa comment block API call
2. Bật lại đoạn code trong `TODO: Bật lại khi backend được deploy`

## Luồng hoạt động sau khi deploy:

1. **Chọn phòng** → Gọi API lấy chỉ số cũ từ database
2. **Nhập chỉ số mới** → Tính tiền tiêu thụ
3. **Tạo phiếu** → Lưu phiếu + Cập nhật chỉ số cũ
4. **Lần sau chọn phòng** → Lấy chỉ số cũ đã cập nhật

## Test case:
1. Chọn phòng 101 → Hiển thị chỉ số cũ hiện tại
2. Nhập chỉ số mới > chỉ số cũ
3. Bấm "Tạo phiếu" → Thành công
4. Chọn lại phòng 101 → Hiển thị chỉ số cũ mới

## Port mặc định:
- Development: `http://localhost:5000` hoặc `http://localhost:7143`
- Frontend: `http://localhost:3000`

## Nếu vẫn lỗi:
1. Kiểm tra port backend có đúng không
2. Kiểm tra CORS có cho phép frontend không
3. Xem logs backend để debug
4. Kiểm tra database connection string

## Files đã thay đổi:
- `Models/Phong.cs` - Thêm ChiSoDienCu, ChiSoNuocCu
- `DTOs/ThanhToanDTOs.cs` - Thêm CapNhatChiSoCuRequest
- `Controllers/ThanhToanController.cs` - Thêm endpoint cap-nhat-chi-so-cu
- `Services/ThanhToanService.cs` - Thêm method CapNhatChiSoCuAsync
- `Migrations/` - AddChiSoCuToPhong migration
