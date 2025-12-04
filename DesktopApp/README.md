# Alice AI - Voice Assistant

Ứng dụng desktop Windows với chức năng Speech-to-Text, ChatGPT, và Text-to-Speech hỗ trợ tiếng Việt.

## Tính năng

- 🎤 **Speech-to-Text (STT)**: Chuyển giọng nói thành văn bản với nhiều phương thức
  - **Windows Speech Recognition**: Offline, miễn phí, hỗ trợ ARM64
  - **Azure Speech Service**: Online, 5 giờ/tháng miễn phí
  - **Google Cloud Speech**: Online, 60 phút/tháng miễn phí
  - **VOSK**: Offline, miễn phí (chỉ x64)
- 🤖 **ChatGPT Integration**: Kết nối với OpenAI API để trả lời câu hỏi
- 🔊 **Text-to-Speech (TTS)**: Chuyển văn bản thành giọng nói sử dụng Windows TTS (offline, miễn phí)
- 🇻🇳 **Hỗ trợ Tiếng Việt**: Hoàn toàn hỗ trợ tiếng Việt cho cả STT và TTS
- ⚙️ **Cài đặt linh hoạt**: Cho phép chọn phương thức STT phù hợp

## Yêu cầu hệ thống

- Windows 10/11 (x64 hoặc ARM64)
- .NET 8.0 SDK
- Microphone
- OpenAI API Key (để sử dụng ChatGPT)

### Hỗ trợ nền tảng

- ✅ **Windows x64**: Hỗ trợ đầy đủ
- ✅ **Windows ARM64**: Hỗ trợ (Windows 11 ARM)
  - WPF: Native ARM64 support từ .NET 6+
  - System.Speech.Synthesis: Hoạt động (có thể hạn chế một số giọng nói mới)
  - VOSK: Có thể chạy qua x64 emulation hoặc native (cần kiểm tra)
  - NAudio: Hỗ trợ ARM64

## Cài đặt

### 1. Clone repository

```bash
git clone https://github.com/yourusername/AliceAI.git
cd AliceAI
```

### 2. Cài đặt VOSK Model Tiếng Việt

1. Tải model Tiếng Việt từ: https://alphacephei.com/vosk/models
2. Tải model nhỏ (recommended): `vosk-model-small-vi-0.4` (~45MB)
   - Hoặc model lớn: `vosk-model-vi-0.4` (~1.5GB) để có độ chính xác cao hơn
3. Giải nén model vào thư mục `Models/vosk-model-small-vi-0.4/`
4. Cấu trúc thư mục sẽ như sau:
```
AliceAI/
├── Models/
│   └── vosk-model-small-vi-0.4/
│       ├── am/
│       ├── graph/
│       └── ...
```

### 3. Cài đặt giọng nói Tiếng Việt trên Windows

1. Mở **Settings** > **Time & Language** > **Language**
2. Thêm **Tiếng Việt** nếu chưa có
3. Chọn **Tiếng Việt** > **Options** > **Download** (Speech)
4. Hoặc tải từ: https://support.microsoft.com/vi-vn/windows/ph%E1%BB%A5-l%E1%BB%A5c-a-ng%C3%B4n-ng%E1%BB%AF-v%C3%A0-gi%E1%BB%8Dng-n%C3%B3i-%C4%91%C6%B0%E1%BB%A3c-h%E1%BB%97-tr%E1%BB%A3-4486e345-7730-53da-fcfe-55cc64300f01

### 4. Restore NuGet packages

```bash
dotnet restore
```

### 5. Build project

```bash
dotnet build
```

### 6. Chạy ứng dụng

```bash
dotnet run
```

## Cấu hình

### 1. Cài đặt OpenAI API Key

1. Lấy API key từ: https://platform.openai.com/api-keys
2. Mở ứng dụng
3. Click nút **🔑 OpenAI API Key**
4. Nhập API key và click **Lưu**

### 2. Cài đặt Speech-to-Text Provider

1. Mở ứng dụng
2. Click nút **⚙️ Cài đặt STT**
3. Chọn phương thức STT phù hợp:
   - **Windows Speech Recognition**: Offline, miễn phí (cần cài Speech Recognition Language Pack)
   - **Azure Speech Service**: Online, 5 giờ/tháng miễn phí (cần API key)
   - **Google Cloud Speech**: Online, 60 phút/tháng miễn phí (cần API key)
   - **VOSK**: Offline, miễn phí (chỉ x64, cần model)
4. Nhập API key nếu chọn online service
5. Click **Lưu**

### 3. Hướng dẫn lấy API Key

Xem file **ONLINE_STT_SETUP.md** để biết cách lấy API key cho Azure Speech Service và Google Cloud Speech.

### 4. Cấu hình VOSK Model Path (nếu cần)

Nếu bạn đặt model ở vị trí khác, sửa trong `MainWindow.xaml.cs` hoặc sử dụng Settings dialog.

## Sử dụng

1. **Cài đặt STT**: Click nút **⚙️ Cài đặt STT** để chọn phương thức STT
2. **Cài đặt OpenAI API Key**: Click nút **🔑 OpenAI API Key** để nhập API key
3. **Bắt đầu nghe**: Click nút **🎤 Bắt đầu nghe** và nói câu hỏi của bạn
4. **Dừng nghe**: Click nút **⏹ Dừng nghe** sau khi nói xong
5. **Gửi tin nhắn**: Nhập tin nhắn vào ô text và click **Gửi**
6. **Xem lịch sử**: Lịch sử hội thoại sẽ hiển thị trong phần Messages

## Cấu trúc project

```
AliceAI/
├── Services/              # Business logic services
│   ├── ISpeechToTextService.cs
│   ├── VoskSpeechToTextService.cs
│   ├── IChatGptService.cs
│   ├── ChatGptService.cs
│   ├── ITextToSpeechService.cs
│   └── WindowsTextToSpeechService.cs
├── ViewModels/           # MVVM ViewModels
│   ├── MainViewModel.cs
│   ├── ViewModelBase.cs
│   └── RelayCommand.cs
├── Models/               # Data models
│   └── ConversationMessage.cs
├── Converters/           # XAML value converters
│   ├── MessageTypeToBrushConverter.cs
│   ├── MessageTypeToAlignmentConverter.cs
│   ├── MessageTypeToForegroundConverter.cs
│   ├── BoolToVisibilityConverter.cs
│   └── BoolToInverseVisibilityConverter.cs
├── Dialogs/              # Dialog windows
│   ├── ApiKeyDialog.xaml
│   └── ApiKeyDialog.xaml.cs
├── MainWindow.xaml       # Main UI
├── MainWindow.xaml.cs
├── App.xaml
├── App.xaml.cs
└── AliceAI.csproj
```

## Dependencies

- **NAudio**: Xử lý audio recording/playback
- **Vosk**: Speech recognition engine
- **Newtonsoft.Json**: JSON serialization
- **System.Speech**: Windows TTS (built-in)

## Lưu ý

- **VOSK Model**: Cần tải model Tiếng Việt trước khi chạy ứng dụng
- **Windows TTS**: Cần cài đặt giọng nói Tiếng Việt trên Windows
- **OpenAI API**: Cần API key để sử dụng ChatGPT (có phí theo usage)
- **Microphone**: Cần microphone để sử dụng tính năng STT

## Build cho Windows ARM64

Để build cho Windows ARM64:

```bash
dotnet build -r win-arm64
```

Hoặc build cho cả hai nền tảng:

```bash
dotnet build -r win-x64
dotnet build -r win-arm64
```

## Troubleshooting

### Lỗi "VOSK model not found"

- Kiểm tra model đã được tải và đặt đúng vị trí chưa
- Kiểm tra đường dẫn model trong code

### Lỗi "No Vietnamese voice found"

- Cài đặt giọng nói Tiếng Việt trên Windows
- Kiểm tra Settings > Time & Language > Language > Speech
- Trên Windows 11 ARM, một số giọng nói tự nhiên mới có thể không hoạt động với System.Speech.Synthesis

### Lỗi "OpenAI API key is not set"

- Cài đặt API key trong ứng dụng
- Kiểm tra API key có hợp lệ không

### Lỗi microphone không hoạt động

- Kiểm tra microphone đã được kết nối chưa
- Kiểm tra quyền truy cập microphone trong Windows Settings

### Vấn đề trên Windows 11 ARM64

- **VOSK**: Có thể cần chạy qua x64 emulation nếu VOSK chưa có native ARM64 build
- **System.Speech.Synthesis**: Hoạt động nhưng có thể hạn chế một số giọng nói mới
- **Performance**: Native ARM64 build sẽ có hiệu suất tốt hơn so với x64 emulation

## License

MIT License

## Tác giả

Alice AI Team

