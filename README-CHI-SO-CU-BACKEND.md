# Backend Implementation: Chỉ Số Điện Nước Cũ

## Đã implement:

### 1. Model Update (Phong.cs)
```csharp
public class Phong
{
    // ... existing properties
    
    // Chỉ số điện nước cũ cho phòng
    public int? ChiSoDienCu { get; set; }
    public int? ChiSoNuocCu { get; set; }
}
```

### 2. DTOs (ThanhToanDTOs.cs)
```csharp
public class CapNhatChiSoCuRequest
{
    [Required(ErrorMessage = "Số phòng không được để trống")]
    public required string SoPhong { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Chỉ số điện cũ phải >= 0")]
    public required int ChiSoDienCu { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Chỉ số nước cũ phải >= 0")]
    public required int ChiSoNuocCu { get; set; }
}
```

### 3. Controller (ThanhToanController.cs)
```csharp
// Lấy chỉ số cũ theo phòng
[HttpGet("chi-so-cu")]
public async Task<IActionResult> LayChiSoCu([FromQuery] string soPhong)

// Cập nhật chỉ số cũ cho phòng
[HttpPut("cap-nhat-chi-so-cu")]
public async Task<IActionResult> CapNhatChiSoCu([FromBody] CapNhatChiSoCuRequest request)
```

### 4. Service (ThanhToanService.cs)
```csharp
// Ưu tiên lấy từ bảng Phong trước
public async Task<(int chiSoDienCu, int chiSoNuocCu)> LayChiSoCuAsync(string soPhong)
{
    var phong = await _context.Phongs.FirstOrDefaultAsync(p => p.SoPhong == soPhong);
    if (phong != null && phong.ChiSoDienCu.HasValue && phong.ChiSoNuocCu.HasValue)
    {
        return (phong.ChiSoDienCu.Value, phong.ChiSoNuocCu.Value);
    }
    // Fallback to SuDungs if not found in Phong
}

// Cập nhật chỉ số cũ trong database
public async Task CapNhatChiSoCuAsync(string soPhong, int chiSoDienCu, int chiSoNuocCu)
{
    var phong = await _context.Phongs.FirstOrDefaultAsync(p => p.SoPhong == soPhong);
    phong.ChiSoDienCu = chiSoDienCu;
    phong.ChiSoNuocCu = chiSoNuocCu;
    await _context.SaveChangesAsync();
}
```

## Migration:
- Created: `AddChiSoCuToPhong`
- Adds columns: `ChiSoDienCu`, `ChiSoNuocCu` to `Phongs` table

## Luồng hoạt động:

### 1. Khi chọn phòng:
```
Frontend → GET /api/thanh-toan/chi-so-cu?soPhong=101
Backend → Check Phong.ChiSoDienCu first
If null → Check SuDungs (old logic)
Return JSON: { chiSoDienCu: 150, chiSoNuocCu: 80 }
```

### 2. Khi tạo phiếu thanh toán:
```
Frontend → POST /api/thanh-toan/tao-phieu
Backend → Create payment record
Frontend → PUT /api/thanh-toan/cap-nhat-chi-so-cu
Backend → Update Phong.ChiSoDienCu = newDien
Backend → Update Phong.ChiSoNuocCu = newNuoc
```

### 3. Lần sau chọn phòng:
```
Frontend → GET /api/thanh-toan/chi-so-cu?soPhong=101
Backend → Return Phong.ChiSoDienCu, Phong.ChiSoNuocCu
Frontend → Display updated values
```

## API Endpoints:

### GET /api/thanh-toan/chi-so-cu
**Query:** `?soPhong=101`
**Response:**
```json
{
    "chiSoDienCu": 150,
    "chiSoNuocCu": 80
}
```

### PUT /api/thanh-toan/cap-nhat-chi-so-cu
**Request Body:**
```json
{
    "soPhong": "101",
    "chiSoDienCu": 250,
    "chiSoNuocCu": 150
}
```
**Response:**
```json
{
    "message": "Cập nhật chỉ số cũ thành công!",
    "data": {
        "soPhong": "101",
        "chiSoDienCu": 250,
        "chiSoNuocCu": 150
    }
}
```

## Database Schema:

### Phongs Table:
```sql
CREATE TABLE Phongs (
    SoPhong NVARCHAR(6) PRIMARY KEY,
    GiaPhong FLOAT NOT NULL,
    TinhTrang BIT NOT NULL,
    TrangThai BIT NOT NULL,
    ChiSoDienCu INT NULL,        -- NEW
    ChiSoNuocCu INT NULL         -- NEW
);
```

## Testing:

1. **Run migration:**
```bash
dotnet ef database update
```

2. **Test API:**
```bash
# Get chi so cu
curl -X GET "https://localhost:7143/api/thanh-toan/chi-so-cu?soPhong=101"

# Update chi so cu
curl -X PUT "https://localhost:7143/api/thanh-toan/cap-nhat-chi-so-cu" \
  -H "Content-Type: application/json" \
  -d '{"soPhong":"101","chiSoDienCu":250,"chiSoNuocCu":150}'
```

## Benefits:

1. **Persistent storage**: Chỉ số cũ được lưu trong database
2. **Fast lookup**: Query trực tiếp từ bảng Phong thay vì join nhiều bảng
3. **Data integrity**: Không bị mất data khi restart server
4. **Fallback support**: Vẫn support logic cũ từ SuDungs
5. **Scalable**: Dễ dàng mở rộng cho các chỉ số khác

## Next Steps:

1. Run `dotnet ef database update` to apply migration
2. Test frontend integration
3. Monitor performance
4. Add validation for chi so (không được giảm)
