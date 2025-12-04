# Hướng dẫn cài đặt AliceAI WebApp trên IIS (Windows)

## Yêu cầu hệ thống

- Windows 10/11 hoặc Windows Server
- IIS đã được cài đặt
- URL Rewrite Module cho IIS (tùy chọn nhưng khuyến nghị)

---

## Bước 1: Cài đặt IIS (nếu chưa có)

### Windows 10/11:
1. Mở **Control Panel** → **Programs** → **Turn Windows features on or off**
2. Tích chọn:
   - ✅ **Internet Information Services**
   - ✅ **Internet Information Services Hostable Web Core**
   - ✅ **World Wide Web Services** → **Application Development Features** → **ASP.NET 4.8** (hoặc phiên bản mới nhất)
3. Nhấn **OK** và đợi cài đặt xong
4. Khởi động lại máy (nếu được yêu cầu)

### Kiểm tra IIS đã cài:
- Mở trình duyệt, truy cập: `http://localhost`
- Nếu thấy trang "IIS" mặc định → IIS đã cài thành công

---

## Bước 2: Cài đặt URL Rewrite Module (Khuyến nghị)

URL Rewrite Module giúp xử lý routing cho React SPA.

1. Download từ: https://www.iis.net/downloads/microsoft/url-rewrite
2. Chọn **Download** → **IIS Rewrite Module 2.1**
3. Cài đặt file `.msi` vừa tải
4. Khởi động lại IIS (hoặc restart máy)

---

## Bước 3: Copy files lên máy Windows

1. Copy toàn bộ thư mục `AliceAI-WebApp-dist` từ Desktop sang máy Windows
2. Đặt vào vị trí mong muốn, ví dụ:
   ```
   C:\AliceAI-WebApp\dist
   ```
   hoặc
   ```
   C:\inetpub\wwwroot\AliceAI
   ```

---

## Bước 4: Tạo Website trong IIS

### Cách 1: Sử dụng IIS Manager (Giao diện)

1. Mở **IIS Manager**:
   - Nhấn `Win + R` → gõ `inetmgr` → Enter
   - Hoặc tìm "Internet Information Services (IIS) Manager" trong Start Menu

2. Trong cây bên trái, click chuột phải vào **Sites** → **Add Website**

3. Điền thông tin:
   - **Site name**: `AliceAI` (hoặc tên bạn muốn)
   - **Application pool**: Chọn mặc định hoặc tạo mới
   - **Physical path**: Chọn thư mục `dist` đã copy (ví dụ: `C:\AliceAI-WebApp\dist`)
   - **Binding**:
     - **Type**: `http`
     - **IP address**: `All Unassigned` hoặc chọn IP cụ thể
     - **Port**: `8080` (hoặc port khác, ví dụ: 80, 3000, 5000)
     - **Host name**: Để trống (hoặc nhập domain nếu có)

4. Nhấn **OK**

### Cách 2: Sử dụng PowerShell (Nhanh hơn)

Mở PowerShell với quyền Administrator và chạy:

```powershell
# Tạo Application Pool
New-WebAppPool -Name "AliceAI-Pool"

# Tạo Website
New-Website -Name "AliceAI" `
            -Port 8080 `
            -PhysicalPath "C:\AliceAI-WebApp\dist" `
            -ApplicationPool "AliceAI-Pool"
```

---

## Bước 5: Cấu hình Default Document

1. Trong IIS Manager, chọn website **AliceAI** vừa tạo
2. Double-click **Default Document**
3. Đảm bảo `index.html` có trong danh sách và ở vị trí đầu tiên
4. Nếu không có, click **Add** → nhập `index.html` → **OK**

---

## Bước 6: Tạo file web.config (Nếu chưa có)

Nếu trong thư mục `dist` chưa có file `web.config`, tạo file mới:

**Vị trí**: `C:\AliceAI-WebApp\dist\web.config`

**Nội dung**:

```xml
<?xml version="1.0" encoding="UTF-8"?>
<configuration>
  <system.webServer>
    <rewrite>
      <rules>
        <rule name="React Routes" stopProcessing="true">
          <match url=".*" />
          <conditions logicalGrouping="MatchAll">
            <add input="{REQUEST_FILENAME}" matchType="IsFile" negate="true" />
            <add input="{REQUEST_FILENAME}" matchType="IsDirectory" negate="true" />
          </conditions>
          <action type="Rewrite" url="/index.html" />
        </rule>
      </rules>
    </rewrite>
    <staticContent>
      <mimeMap fileExtension=".json" mimeType="application/json" />
      <mimeMap fileExtension=".woff" mimeType="application/font-woff" />
      <mimeMap fileExtension=".woff2" mimeType="application/font-woff2" />
    </staticContent>
    <defaultDocument>
      <files>
        <clear />
        <add value="index.html" />
      </files>
    </defaultDocument>
  </system.webServer>
</configuration>
```

**Lưu ý**: File này giúp:
- Redirect tất cả requests về `index.html` (cần cho React SPA)
- Cấu hình MIME types cho các file tĩnh
- Đặt `index.html` làm default document

---

## Bước 7: Cấu hình Application Pool (Tùy chọn)

1. Trong IIS Manager, chọn **Application Pools**
2. Chọn Application Pool của website (ví dụ: `AliceAI-Pool`)
3. Click **Advanced Settings**
4. Điều chỉnh nếu cần:
   - **.NET CLR Version**: `No Managed Code` (vì đây là static site)
   - **Managed Pipeline Mode**: `Integrated`
   - **Start Mode**: `AlwaysRunning` (để website luôn sẵn sàng)

---

## Bước 8: Kiểm tra Firewall (Nếu cần truy cập từ máy khác)

Nếu muốn truy cập từ máy khác trong mạng:

1. Mở **Windows Defender Firewall**
2. Click **Advanced settings**
3. Chọn **Inbound Rules** → **New Rule**
4. Chọn **Port** → **Next**
5. Chọn **TCP**, nhập port (ví dụ: `8080`) → **Next**
6. Chọn **Allow the connection** → **Next**
7. Tích tất cả (Domain, Private, Public) → **Next**
8. Đặt tên: `AliceAI WebApp` → **Finish**

---

## Bước 9: Test Website

1. Mở trình duyệt
2. Truy cập:
   - Local: `http://localhost:8080`
   - Từ máy khác: `http://[IP-máy-chủ]:8080` (ví dụ: `http://192.168.1.100:8080`)

3. Nếu thấy giao diện AliceAI → **Thành công!** ✅

---

## Bước 10: Tạo Shortcut trên Desktop (Tùy chọn)

Để dễ truy cập, tạo shortcut:

1. Click chuột phải trên Desktop → **New** → **Shortcut**
2. Nhập địa chỉ: `http://localhost:8080`
3. Đặt tên: `AliceAI`
4. Click **Finish**

---

## Xử lý lỗi thường gặp

### Lỗi 403 - Forbidden
- **Nguyên nhân**: Quyền truy cập thư mục
- **Giải pháp**: 
  1. Click chuột phải vào thư mục `dist` → **Properties** → **Security**
  2. Thêm user `IIS_IUSRS` với quyền **Read & Execute**

### Lỗi 404 - Not Found
- **Nguyên nhân**: Default document chưa được cấu hình
- **Giải pháp**: Kiểm tra lại Bước 5 và Bước 6

### Lỗi 500 - Internal Server Error
- **Nguyên nhân**: File `web.config` có lỗi hoặc thiếu URL Rewrite Module
- **Giải pháp**: 
  1. Kiểm tra file `web.config` có đúng format không
  2. Cài đặt URL Rewrite Module (Bước 2)

### Website không load được từ máy khác
- **Nguyên nhân**: Firewall chặn
- **Giải pháp**: Kiểm tra lại Bước 8 (Firewall)

### Routing không hoạt động (trang trắng khi refresh)
- **Nguyên nhân**: Thiếu URL Rewrite rules
- **Giải pháp**: Tạo file `web.config` như Bước 6

---

## Cấu hình nâng cao

### Thay đổi Port

1. Trong IIS Manager, chọn website **AliceAI**
2. Click **Bindings** ở bên phải
3. Chọn binding → **Edit**
4. Đổi **Port** → **OK**

### Chạy trên Port 80 (HTTP mặc định)

1. Đảm bảo không có website nào khác đang dùng port 80
2. Trong **Bindings**, đổi port từ `8080` → `80`
3. Truy cập: `http://localhost` (không cần port)

### Cấu hình HTTPS (SSL)

1. Cài đặt SSL certificate
2. Trong **Bindings**, thêm binding mới:
   - **Type**: `https`
   - **Port**: `443`
   - **SSL certificate**: Chọn certificate đã cài

---

## Tóm tắt nhanh

```powershell
# 1. Tạo Application Pool
New-WebAppPool -Name "AliceAI-Pool"

# 2. Tạo Website
New-Website -Name "AliceAI" -Port 8080 -PhysicalPath "C:\AliceAI-WebApp\dist" -ApplicationPool "AliceAI-Pool"

# 3. Set Default Document
Set-WebConfigurationProperty -Filter "system.webServer/defaultDocument/files" -Name "collection" -Value @{value="index.html"} -PSPath "IIS:\Sites\AliceAI"

# 4. Test
Start-Process "http://localhost:8080"
```

---

## Hỗ trợ

Nếu gặp vấn đề, kiểm tra:
1. IIS đã được cài đặt và chạy
2. Port không bị conflict với ứng dụng khác
3. File `web.config` có trong thư mục `dist`
4. Quyền truy cập thư mục đã được cấu hình đúng


