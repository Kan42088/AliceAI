# Hướng dẫn cài đặt STT Online miễn phí

Tài liệu này hướng dẫn cách lấy API key cho các dịch vụ STT online miễn phí hỗ trợ tiếng Việt.

## 1. Azure Speech Service (Khuyến nghị) ⭐

### Miễn phí: 5 giờ/tháng

### Cách đăng ký:

1. **Truy cập Azure Portal**: https://portal.azure.com
2. **Đăng nhập** hoặc **Tạo tài khoản miễn phí**
3. **Tạo Speech Service**:
   - Click **Create a resource**
   - Tìm **Speech**
   - Chọn **Speech** từ kết quả
   - Click **Create**
4. **Điền thông tin**:
   - **Subscription**: Chọn subscription (có thể dùng Free tier)
   - **Resource group**: Tạo mới hoặc chọn có sẵn
   - **Region**: Chọn `East Asia` hoặc `Southeast Asia` (gần Việt Nam nhất)
   - **Name**: Đặt tên cho resource (ví dụ: `alice-ai-speech`)
   - **Pricing tier**: Chọn **Free (F0)** - 5 giờ/tháng miễn phí
5. **Click Create** và chờ tạo xong
6. **Lấy API Key**:
   - Vào resource vừa tạo
   - Vào **Keys and Endpoint**
   - Copy **Key 1** hoặc **Key 2**
   - Copy **Region** (ví dụ: `eastasia`, `southeastasia`)

### Sử dụng trong ứng dụng:

1. Mở ứng dụng Alice AI
2. Click **⚙️ Cài đặt STT**
3. Chọn **Azure Speech Service**
4. Nhập **API Key** và **Region**
5. Click **Lưu**

### Lưu ý:

- **Miễn phí**: 5 giờ/tháng (đủ cho sử dụng cá nhân)
- **Region**: Nên chọn `eastasia` hoặc `southeastasia` để có độ trễ thấp
- **Hết hạn**: Sau 5 giờ/tháng, có thể nâng cấp lên Standard tier (có phí)

---

## 2. Google Cloud Speech-to-Text

### Miễn phí: 60 phút/tháng

### Cách đăng ký:

1. **Truy cập Google Cloud Console**: https://console.cloud.google.com
2. **Đăng nhập** hoặc **Tạo tài khoản**
3. **Tạo Project**:
   - Click **Select a project** > **New Project**
   - Đặt tên project (ví dụ: `alice-ai`)
   - Click **Create**
4. **Bật Speech-to-Text API**:
   - Vào **APIs & Services** > **Library**
   - Tìm **Cloud Speech-to-Text API**
   - Click **Enable**
5. **Tạo API Key**:
   - Vào **APIs & Services** > **Credentials**
   - Click **Create Credentials** > **API Key**
   - Copy **API Key**
   - (Optional) Click **Restrict Key** để giới hạn quyền sử dụng

### Sử dụng trong ứng dụng:

1. Mở ứng dụng Alice AI
2. Click **⚙️ Cài đặt STT**
3. Chọn **Google Cloud Speech**
4. Nhập **API Key**
5. Click **Lưu**

### Lưu ý:

- **Miễn phí**: 60 phút/tháng (ít hơn Azure)
- **Bảo mật**: Nên restrict API key để tránh lạm dụng
- **Hết hạn**: Sau 60 phút/tháng, có thể nâng cấp (có phí)

---

## So sánh

| Dịch vụ | Miễn phí | Chất lượng | Dễ sử dụng | Khuyến nghị |
|---------|----------|------------|------------|-------------|
| **Azure Speech** | 5 giờ/tháng | ⭐⭐⭐⭐⭐ | ⭐⭐⭐⭐⭐ | ✅ **Khuyến nghị** |
| **Google Cloud Speech** | 60 phút/tháng | ⭐⭐⭐⭐⭐ | ⭐⭐⭐⭐ | ⚠️ Ít hơn |

---

## Khuyến nghị

### Cho người dùng mới:

1. **Azure Speech Service** - Khuyến nghị nhất
   - Miễn phí nhiều hơn (5 giờ vs 60 phút)
   - Dễ đăng ký và sử dụng
   - Chất lượng tốt
   - Hỗ trợ tiếng Việt tốt

### Khi nào dùng Google Cloud Speech:

- Khi đã có tài khoản Google Cloud
- Khi cần tích hợp với các dịch vụ Google khác
- Khi Azure hết hạn miễn phí và muốn thử dịch vụ khác

---

## Troubleshooting

### Lỗi "API key is invalid"

- Kiểm tra API key đã copy đúng chưa
- Kiểm tra API key có bị restrict không
- Kiểm tra API đã được enable chưa

### Lỗi "Quota exceeded"

- Đã hết hạn miễn phí trong tháng
- Đợi tháng sau hoặc nâng cấp lên paid tier

### Lỗi "Region not found"

- Kiểm tra region đã nhập đúng chưa
- Với Azure: `eastasia`, `southeastasia`
- Với Google: Không cần region (dùng API key)

---

## Tài liệu tham khảo

- **Azure Speech Service**: https://azure.microsoft.com/services/cognitive-services/speech-to-text/
- **Google Cloud Speech**: https://cloud.google.com/speech-to-text
- **Azure Pricing**: https://azure.microsoft.com/pricing/details/cognitive-services/speech-services/
- **Google Cloud Pricing**: https://cloud.google.com/speech-to-text/pricing


