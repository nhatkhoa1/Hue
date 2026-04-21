# Hue Resolve AI Service

FastAPI service nhận mô tả phản ánh và trả về `category` + `confidence`.

## Chạy local

```bash
python -m venv .venv
. .venv/Scripts/activate
pip install -r requirements.txt
uvicorn app.main:app --reload --port 8000
```

## Ghi chú

- Mặc định service dùng rule-based classifier để dễ chạy demo.
- Nếu muốn dùng mô hình Transformer/PhoBERT, đặt `ENABLE_TRANSFORMER=true` và chuẩn bị model tương thích với nhãn:
  - `GiaoThong`
  - `MoiTruong`
  - `HaTang`
  - `AnNinh`
  - `Khac`
