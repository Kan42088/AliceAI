# Alice AI Web App

Ứng dụng web Voice Assistant với Speech-to-Text, ChatGPT, và Text-to-Speech.

## Tính năng

- 🎤 **Speech-to-Text (STT)**:
  - **Web Speech API**: Miễn phí, offline, chạy trên trình duyệt (Chrome/Edge)
  - **Custom Endpoint**: Gửi audio tới backend REST API của bạn
- 🤖 **ChatGPT Integration**: Kết nối trực tiếp với OpenAI API
- 🔊 **Text-to-Speech (TTS)**: Web Speech Synthesis (hỗ trợ tất cả trình duyệt hiện đại)
- 🇻🇳 **Hỗ trợ Tiếng Việt**: Hoàn toàn hỗ trợ tiếng Việt

## Hỗ trợ trình duyệt

### ✅ Hỗ trợ đầy đủ (Web Speech Recognition + Synthesis):
- **Chrome** (khuyến nghị) - Hỗ trợ tốt nhất
- **Edge** - Hỗ trợ tốt

### ⚠️ Hỗ trợ một phần (chỉ Speech Synthesis):
- **Safari** - Không hỗ trợ Web Speech Recognition API
  - Có thể dùng Custom Endpoint với Azure/Google Speech Service
  - Xem hướng dẫn trong `DesktopApp/ONLINE_STT_SETUP.md`

### ❌ Không khuyến nghị:
- **Firefox** - Không hỗ trợ Web Speech Recognition API

## Cài đặt và chạy

### 1. Cài đặt dependencies

```bash
cd WebApp
npm install
```

### 2. Cấu hình OpenAI API Key (tùy chọn)

Cách 1: Tạo file `.env` trong thư mục `WebApp/`:
```
VITE_OPENAI_API_KEY=sk-your-api-key-here
```

Cách 2: Nhập trực tiếp trong ứng dụng (Settings panel)

### 3. Chạy ứng dụng

```bash
npm run dev
```

Ứng dụng sẽ mở tại: http://localhost:5173

### 4. Build cho production

```bash
npm run build
```

File build sẽ nằm trong thư mục `dist/`

## Sử dụng

### Với Chrome/Edge (Web Speech API):

1. Click **⚙️ Cài đặt** để cấu hình
2. Chọn **Web Speech API** làm phương thức STT
3. Nhập **OpenAI API Key**
4. Click **🎤 Bắt đầu nghe** và nói
5. Ứng dụng sẽ tự động nhận diện và gửi tới ChatGPT

### Với Safari (Custom Endpoint):

1. Click **⚙️ Cài đặt**
2. Chọn **Custom Endpoint** làm phương thức STT
3. Nhập **Custom Endpoint URL** (ví dụ: backend của bạn)
4. (Tùy chọn) Nhập **Custom API Key** nếu cần
5. Nhập **OpenAI API Key**
6. Click **🎤 Bắt đầu nghe** để ghi âm
7. Audio sẽ được gửi tới Custom Endpoint để nhận diện

### Custom Endpoint Format:

**Request:**
```json
{
  "audio": "<base64-encoded-audio>",
  "format": "webm",
  "sampleRate": 48000,
  "language": "vi-VN"
}
```

**Headers:**
```
Content-Type: application/json
Authorization: Bearer <api-key> (nếu có)
```

**Response:**
```json
{
  "text": "văn bản đã nhận diện"
}
```

hoặc

```json
{
  "transcript": "văn bản đã nhận diện"
}
```

## Lưu ý

### Safari:
- ❌ **Không hỗ trợ Web Speech Recognition API**
- ✅ **Hỗ trợ Web Speech Synthesis** (đọc văn bản)
- 💡 **Giải pháp**: Dùng Custom Endpoint với Azure Speech Service hoặc Google Cloud Speech
- 📝 Xem hướng dẫn lấy API key trong `DesktopApp/ONLINE_STT_SETUP.md`

### Bảo mật:
- OpenAI API Key được lưu trong localStorage (chỉ trên máy người dùng)
- Với production, nên tạo backend proxy để bảo vệ API key
- Custom Endpoint cũng có thể dùng để proxy các dịch vụ STT

### HTTPS:
- Web Speech API yêu cầu HTTPS (hoặc localhost)
- Cần HTTPS khi deploy lên production

## So sánh với DesktopApp

| Tính năng | WebApp | DesktopApp |
|-----------|--------|------------|
| **Platform** | Web (mọi OS) | Windows only |
| **STT Offline** | Chrome/Edge only | Windows Speech / VOSK |
| **STT Online** | Custom Endpoint | Azure / Google / Windows |
| **TTS** | Web Speech Synthesis | Windows TTS |
| **Cài đặt** | Không cần | Cần .NET 8.0 |
| **Safari** | Cần Custom Endpoint | N/A |

## Khuyến nghị

- **Chrome/Edge**: Dùng WebApp với Web Speech API (miễn phí, offline)
- **Safari**: Dùng WebApp với Custom Endpoint + Azure/Google Speech Service
- **Windows**: Có thể dùng cả WebApp hoặc DesktopApp (DesktopApp có nhiều tính năng hơn)

## Troubleshooting

### Lỗi "Trình duyệt không hỗ trợ Web Speech API"
- **Safari/Firefox**: Chuyển sang Custom Endpoint hoặc dùng Chrome/Edge
- **Chrome/Edge**: Kiểm tra microphone permissions trong Settings

### Lỗi "Chưa cấu hình OpenAI API key"
- Nhập API key trong Settings panel
- Hoặc tạo file `.env` với `VITE_OPENAI_API_KEY=sk-...`

### Lỗi microphone permissions
- Kiểm tra quyền truy cập microphone trong Settings của trình duyệt
- Chrome: Settings > Privacy and security > Site settings > Microphone

## License

MIT License



