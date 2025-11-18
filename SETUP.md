# Hướng dẫn Setup Alice AI

## Bước 1: Cài đặt .NET 8.0 SDK

1. Tải .NET 8.0 SDK từ: https://dotnet.microsoft.com/download/dotnet/8.0
   - Chọn phiên bản phù hợp với hệ thống của bạn (x64 hoặc ARM64)
2. Cài đặt và kiểm tra:
```bash
dotnet --version
```

### Lưu ý cho Windows 11 ARM64

- .NET 8.0 hỗ trợ native ARM64 từ .NET 6+
- WPF chạy native trên ARM64 (không cần emulation)
- Build cho ARM64: `dotnet build -r win-arm64`

## Bước 2: Tải VOSK Model Tiếng Việt

### Option 1: Model nhỏ (Recommended - ~45MB)
1. Truy cập: https://alphacephei.com/vosk/models
2. Tìm và tải: `vosk-model-small-vi-0.4`
3. Giải nén vào thư mục: `Models/vosk-model-small-vi-0.4/`

### Option 2: Model lớn (Chất lượng cao hơn - ~1.5GB)
1. Truy cập: https://alphacephei.com/vosk/models
2. Tìm và tải: `vosk-model-vi-0.4`
3. Giải nén vào thư mục: `Models/vosk-model-vi-0.4/`
4. Sửa đường dẫn trong `MainWindow.xaml.cs`:
```csharp
var speechToTextService = new VoskSpeechToTextService("Models/vosk-model-vi-0.4");
```

### Cấu trúc thư mục sau khi giải nén:
```
AliceAI/
├── Models/
│   └── vosk-model-small-vi-0.4/
│       ├── am/
│       │   ├── final.mdl
│       │   └── ...
│       ├── graph/
│       │   ├── phones.txt
│       │   └── ...
│       └── conf/
│           └── model.conf
```

## Bước 3: Cài đặt giọng nói Tiếng Việt trên Windows

### Cách 1: Qua Settings
1. Mở **Settings** (Windows + I)
2. Chọn **Time & Language** > **Language**
3. Click **Add a language**
4. Tìm và thêm **Tiếng Việt (Vietnamese)**
5. Chọn **Tiếng Việt** > **Options** > **Download** (Speech)
6. Chờ tải xong

### Cách 2: Qua Control Panel
1. Mở **Control Panel** > **Clock and Region** > **Region**
2. Chọn tab **Administrative** > **Change system locale**
3. Chọn **Vietnamese (Vietnam)**
4. Restart máy tính

### Kiểm tra giọng nói đã cài đặt:
```powershell
Add-Type -AssemblyName System.Speech
$synth = New-Object System.Speech.Synthesis.SpeechSynthesizer
$synth.GetInstalledVoices() | Select-Object -ExpandProperty VoiceInfo | Where-Object {$_.Culture.Name -like "vi*"}
```

## Bước 4: Restore NuGet Packages

```bash
dotnet restore
```

## Bước 5: Build Project

```bash
dotnet build
```

## Bước 6: Chạy ứng dụng

```bash
dotnet run
```

## Bước 7: Cấu hình OpenAI API Key

1. Lấy API key từ: https://platform.openai.com/api-keys
2. Mở ứng dụng Alice AI
3. Click nút **🔑 Cài đặt API Key**
4. Nhập API key và click **Lưu**

## Troubleshooting

### Lỗi "VOSK model not found"
- Kiểm tra model đã được tải và giải nén đúng vị trí chưa
- Kiểm tra đường dẫn model trong code
- Đảm bảo cấu trúc thư mục đúng như trên

### Lỗi "No Vietnamese voice found"
- Cài đặt giọng nói Tiếng Việt trên Windows (xem Bước 3)
- Kiểm tra Settings > Time & Language > Language > Speech
- Restart ứng dụng sau khi cài đặt giọng nói

### Lỗi "OpenAI API key is not set"
- Cài đặt API key trong ứng dụng (xem Bước 7)
- Kiểm tra API key có hợp lệ không
- Kiểm tra kết nối internet

### Lỗi microphone không hoạt động
- Kiểm tra microphone đã được kết nối chưa
- Kiểm tra quyền truy cập microphone trong Windows Settings
- Settings > Privacy > Microphone > Allow apps to access your microphone

### Lỗi build
- Kiểm tra .NET 8.0 SDK đã được cài đặt chưa
- Kiểm tra NuGet packages đã được restore chưa
- Xóa thư mục `bin/` và `obj/` và build lại:
```bash
dotnet clean
dotnet restore
dotnet build
```

## Kiểm tra hoạt động

1. **Test STT (Speech-to-Text)**:
   - Click **🎤 Bắt đầu nghe**
   - Nói một câu bằng tiếng Việt
   - Click **⏹ Dừng nghe**
   - Kiểm tra text đã được nhận diện chưa

2. **Test ChatGPT**:
   - Nhập một câu hỏi vào ô text
   - Click **Gửi**
   - Kiểm tra response từ ChatGPT

3. **Test TTS (Text-to-Speech)**:
   - Sau khi nhận response từ ChatGPT
   - Kiểm tra giọng nói đã được phát chưa

## Lưu ý

- **VOSK Model**: Cần tải model Tiếng Việt trước khi chạy ứng dụng
- **Windows TTS**: Cần cài đặt giọng nói Tiếng Việt trên Windows
- **OpenAI API**: Cần API key để sử dụng ChatGPT (có phí theo usage)
- **Microphone**: Cần microphone để sử dụng tính năng STT
- **Internet**: Cần internet để sử dụng ChatGPT API

## Windows 11 ARM64

### Hỗ trợ nền tảng

- ✅ **WPF**: Native ARM64 support (từ .NET 6+)
- ✅ **System.Speech.Synthesis**: Hoạt động (có thể hạn chế một số giọng nói mới)
- ❌ **VOSK**: **KHÔNG hỗ trợ Windows ARM64** - Ứng dụng tự động sử dụng Windows Speech Recognition thay thế
- ✅ **Windows Speech Recognition**: Hỗ trợ ARM64 (cần cài đặt)
- ✅ **NAudio**: Hỗ trợ ARM64

### Build cho ARM64

```bash
# Build cho ARM64
dotnet build -r win-arm64

# Hoặc publish
dotnet publish -r win-arm64 -c Release
```

### Cài đặt Windows Speech Recognition cho ARM64

Vì VOSK không hỗ trợ Windows ARM64, ứng dụng sẽ tự động sử dụng **Windows Speech Recognition** thay thế.

**Các bước cài đặt Speech Recognition Language Pack:**

1. **Mở Windows Settings** (Windows + I)
2. Chọn **Time & Language** > **Language & region**
3. **Thêm ngôn ngữ** (nếu chưa có):
   - Click **Add a language**
   - Tìm và thêm **Tiếng Việt (Vietnamese)** hoặc **English (United States)**
4. **Cài đặt Speech Recognition Pack**:
   - Click vào ngôn ngữ đã thêm > **Options** (hoặc **Language options**)
   - Trong phần **Speech**, click **Download** để tải Speech recognition pack
   - Chờ tải và cài đặt hoàn tất
5. **Kiểm tra quyền microphone**:
   - Settings > **Privacy & Security** > **Microphone**
   - Đảm bảo **Microphone access** đã được bật
   - Đảm bảo **Let apps access your microphone** đã được bật

**Lưu ý quan trọng:**
- Trên Windows 11, **Windows Speech Recognition** không có trong "Turn Windows features on or off"
- Bạn cần cài đặt **Speech Recognition đầy đủ**, không chỉ "Basic speech recognition"
- Nếu chỉ có "Basic speech recognition", System.Speech.Recognition có thể không hoạt động
- Trên Windows 11 ARM64, System.Speech.Recognition có thể không được hỗ trợ đầy đủ
- **Giải pháp thay thế**: Sử dụng Azure Speech Service hoặc Google Cloud Speech (cần API key, có free tier)

**Kiểm tra Speech Recognition đã cài đặt:**

Mở PowerShell và chạy:
```powershell
Add-Type -AssemblyName System.Speech
$engines = [System.Speech.Recognition.SpeechRecognitionEngine]::InstalledRecognizers()
if ($engines.Count -eq 0) {
    Write-Host "Chưa có Speech Recognition Engine nào được cài đặt"
    Write-Host "Vui lòng cài đặt Speech Recognition Language Pack từ Settings > Language"
} else {
    Write-Host "Đã tìm thấy $($engines.Count) Speech Recognition Engine(s):"
    $engines | Format-Table -AutoSize
}
```

### Lỗi "Speech Recognition Engine chưa được khởi tạo"

Nếu gặp lỗi này, hãy làm theo các bước sau:

1. **Cài đặt Speech Recognition Language Pack (QUAN TRỌNG):**
   - Mở **Settings** (Windows + I)
   - Chọn **Time & Language** > **Language & region**
   - Nếu chưa có ngôn ngữ, click **Add a language** và thêm **English (United States)** hoặc **Tiếng Việt**
   - Click vào ngôn ngữ > **Options** (Language options)
   - Trong phần **Speech**, click **Download** để tải Speech recognition pack
   - **Chờ tải và cài đặt hoàn tất** (có thể mất vài phút)
   - **Restart máy tính** sau khi cài đặt xong

2. **Kiểm tra Speech Recognition đã được cài đặt:**
   - Mở PowerShell và chạy lệnh kiểm tra (xem phần trên)
   - Nếu vẫn không có engine, thử cài đặt lại Speech Recognition Language Pack

3. **Kiểm tra quyền microphone:**
   - Settings > **Privacy & Security** > **Microphone**
   - Đảm bảo **Microphone access** đã được bật
   - Đảm bảo **Let apps access your microphone** đã được bật

4. **Lưu ý:**
   - Trên Windows 11, **KHÔNG có** Windows Speech Recognition trong "Turn Windows features on or off"
   - Bạn **CHỈ CẦN** cài đặt Speech Recognition Language Pack từ Settings > Language
   - Nếu tiếng Việt không hoạt động, hãy cài đặt **English (United States)** Speech Recognition Pack
   - Ứng dụng sẽ tự động fallback sang English nếu tiếng Việt không khả dụng

## Hỗ trợ

Nếu gặp vấn đề, vui lòng tạo issue trên GitHub hoặc liên hệ qua email.

