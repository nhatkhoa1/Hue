# Hue Resolve

Hue Resolve là monorepo cho hệ thống tiếp nhận, phân loại và theo dõi phản ánh hiện trường bằng `React + ASP.NET Core + SQL Server + FastAPI`.

## Cấu trúc

- `client`: React + TypeScript + Vite + Ant Design + Leaflet.
- `api`: ASP.NET Core Web API, JWT auth, EF Core, file upload local, queue AI classification.
- `ai-service`: FastAPI service trả về danh mục phản ánh và độ tin cậy.
- `tests`: unit và integration tests cho API.

## Luồng chính

1. Người dân gửi phản ánh với mô tả, số điện thoại, địa chỉ, tọa độ và ảnh.
2. API sinh `trackingCode`, lưu phản ánh ở trạng thái `TiepNhan`, enqueue sang AI worker.
3. AI service phân loại vào `GiaoThong | MoiTruong | HaTang | AnNinh | Khac`.
4. Nếu AI lỗi hoặc confidence thấp hơn `0.60`, phản ánh bị gán `Khac` và `NeedsReview = true`.
5. Cán bộ đăng nhập để xem dashboard, tự nhận xử lý và cập nhật trạng thái.

## Thiết lập nhanh

### API

```powershell
$env:DOTNET_CLI_HOME = "$PWD\\.dotnet"
dotnet restore HueResolve.sln
dotnet run --project api/HueResolve.Api
```

Mặc định:

- `appsettings.Development.json` dùng `Database.Provider = InMemory` để demo nhanh.
- `appsettings.json` đã cấu hình sẵn chuỗi kết nối SQL Server local.

Tài khoản seed sẵn:

- Username: `admin`
- Password: `Admin@123`

### Client

```powershell
cd client
npm install
npm run dev
```

Nếu API không chạy ở `http://localhost:5000`, đặt biến môi trường:

```powershell
$env:VITE_API_BASE_URL = "http://localhost:5100"
```

### AI Service

```powershell
cd ai-service
python -m venv .venv
. .venv\\Scripts\\activate
pip install -r requirements.txt
uvicorn app.main:app --reload --port 8000
```

## Điểm triển khai chính

- Public API:
  - `POST /api/public/reports`
  - `POST /api/public/reports/track`
  - `GET /api/public/map/reports`
  - `GET /api/public/map/hotspots`
- Admin API:
  - `POST /api/admin/auth/login`
  - `GET /api/admin/reports`
  - `GET /api/admin/reports/{id}`
  - `PATCH /api/admin/reports/{id}/status`
  - `PATCH /api/admin/reports/{id}/assign`
  - `GET /api/admin/dashboard/summary`

## Ghi chú vận hành

- Ảnh hiện trường lưu local trong `api/HueResolve.Api/uploads`.
- Bản đồ công khai chỉ hiển thị dữ liệu đã ẩn thông tin cá nhân.
- Để chuyển sang SQL Server thật, đổi `Database.Provider` thành `SqlServer` và chỉnh chuỗi kết nối trong `api/HueResolve.Api/appsettings.json`.
