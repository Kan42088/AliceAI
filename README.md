# AliceAI Monorepo

AliceAI hiện gồm hai phương án triển khai độc lập:

| Folder | Công nghệ | Mục tiêu |
|--------|-----------|----------|
| `DesktopApp/` | WPF (.NET 8) + VOSK/Windows Speech + Azure/Google STT | Ứng dụng desktop Windows (x64 & ARM64) |
| `WebApp/` | React + Vite + Web Speech API | Ứng dụng web chạy trực tiếp trên trình duyệt |

## DesktopApp
- Mã nguồn WPF đầy đủ đã được di chuyển sang `DesktopApp/`
- Hỗ trợ nhiều phương thức STT (Windows, Azure, Google, VOSK)
- Xem `DesktopApp/README.md`, `DesktopApp/SETUP.md`, `DesktopApp/ONLINE_STT_SETUP.md` để biết chi tiết

## WebApp
- Mã nguồn Vite React trong `WebApp/`
- Hỗ trợ Web Speech API (offline, miễn phí) + tùy chọn custom REST endpoint
- ChatGPT được gọi trực tiếp từ frontend (sử dụng OpenAI API Key cục bộ)
- Cách chạy:
  ```bash
  cd WebApp
  npm install
  npm run dev
  ```
- Cấu hình môi trường: tạo file `.env` trong `WebApp/` (hoặc dùng biến `VITE_OPENAI_API_KEY`)

## Ghi chú
- DesktopApp là phương án giàu tính năng nhất (STT online/offline, TTS).
- WebApp phù hợp cho demo nhanh, tận dụng Web Speech API và Web Speech Synthesis.
- Có thể phát triển thêm backend riêng để proxy các dịch vụ STT online nhằm bảo vệ API key.
