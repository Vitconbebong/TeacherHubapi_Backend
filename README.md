# TeacherHub API

TeacherHub API là backend cho hệ thống quản lý giáo viên, cung cấp các dịch vụ RESTful API và giao tiếp thời gian thực (Real-time). Dự án được xây dựng bằng .NET 8.0 và sử dụng MongoDB làm cơ sở dữ liệu.

## 🚀 Tính năng

Hệ thống cung cấp các API cho các chức năng chính sau:

*   **Xác thực (Auth):** Đăng ký, đăng nhập, quản lý token (JWT).
*   **Người dùng (User):** Quản lý thông tin người dùng, hồ sơ cá nhân.
*   **Trường học (School):** Quản lý thông tin trường học.
*   **Lớp học (MyClass):** Quản lý lớp học chủ nhiệm/bộ môn.
*   **Thời khóa biểu (Timetable):** Quản lý lịch dạy.
*   **Điểm số (Score):** Quản lý điểm số học sinh.
*   **Tài liệu giảng dạy (TeachingMaterial):** Quản lý tài liệu.
*   **Giao tiếp (Communication):** Chat thời gian thực (SignalR), thông báo.
*   **AI (AiService):** Tích hợp các tính năng AI (Gemini).
*   **Thống kê (Statistics):** Báo cáo và thống kê dữ liệu.

## 🛠 Công nghệ sử dụng

*   **Framework:** .NET 8.0 (ASP.NET Core Web API)
*   **Database:** MongoDB
*   **Authentication:** JWT (JSON Web Tokens)
*   **Real-time:** SignalR
*   **Documentation:** Swagger / OpenAPI
*   **Logging:** Serilog
*   **Containerization:** Docker

## 📋 Yêu cầu hệ thống

*   [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
*   [MongoDB](https://www.mongodb.com/try/download/community) (hoặc MongoDB Atlas)
*   [Docker](https://www.docker.com/products/docker-desktop) (tùy chọn, nếu muốn chạy bằng container)

## ⚙️ Cài đặt & Cấu hình

1.  **Clone repository:**
    ```bash
    git clone <repository-url>
    cd TeacherHub_api
    ```

2.  **Cấu hình `appsettings.json`:**
    Mở file `TeacherHub_api/appsettings.json` và cập nhật các thông tin sau:

    *   **Mongo:** Chuỗi kết nối đến MongoDB.
    *   **Jwt:** Khóa bí mật (Key), Issuer, Audience.
    *   **AI:** Cấu hình model AI (nếu có).

    Ví dụ:
    ```json
    {
      "Mongo": {
        "ConnectionString": "mongodb://localhost:27017",
        "Database": "GiaoVienDB"
      },
      "Jwt": {
        "Key": "YOUR_SECRET_KEY_MUST_BE_LONG_ENOUGH",
        "Issuer": "https://your-domain.com",
        "Audience": "https://your-domain.com"
      },
      "Cors": {
        "AllowedOrigins": [ "http://localhost:5173", "http://localhost:3000" ]
      }
    }
    ```

## ▶️ Hướng dẫn chạy

### Cách 1: Chạy trực tiếp bằng .NET CLI

1.  Di chuyển vào thư mục project:
    ```bash
    cd TeacherHub_api
    ```

2.  Khôi phục các package:
    ```bash
    dotnet restore
    ```

3.  Chạy ứng dụng:
    ```bash
    dotnet run
    ```

    Ứng dụng sẽ khởi chạy tại `http://localhost:5000` (hoặc cổng được cấu hình).
    Truy cập Swagger UI tại: `http://localhost:5000/swagger` (nếu ở môi trường Development).

### Cách 2: Chạy bằng Docker

1.  Build Docker image:
    ```bash
    docker build -t teacherhub-api -f TeacherHub_api/Dockerfile .
    ```

2.  Chạy container:
    ```bash
    docker run -d -p 8080:8080 --name teacherhub-api teacherhub-api
    ```

## 📂 Cấu trúc dự án

```
TeacherHub_api/
├── Controllers/       # Các API Controllers
├── Dtos/              # Data Transfer Objects (Request/Response models)
├── Hubs/              # SignalR Hubs (ChatHub)
├── Models/            # Các Entity models (MongoDB collection mapping)
├── Services/          # Business logic layer
├── wwwroot/           # Static files (uploads, images)
├── Program.cs         # Entry point & Configuration (DI, Middleware)
├── Dockerfile         # Docker configuration
└── appsettings.json   # Configuration settings
```
