# 1. Sử dụng hình ảnh .NET SDK để build app
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy file dự án và khôi phục thư viện
COPY ["TeacherHub.Api.csproj", "./"]
RUN dotnet restore "TeacherHub.Api.csproj"

# Copy toàn bộ source code và build
COPY . .
RUN dotnet publish "TeacherHub.Api.csproj" -c Release -o /app/publish

# 2. Sử dụng hình ảnh .NET Runtime để chạy app (nhẹ hơn)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

# Cấu hình Port cho Render (Render mặc định lắng nghe port 8080)
ENV ASPNETCORE_HTTP_PORTS=8080

# Lệnh chạy app khi khởi động
ENTRYPOINT ["dotnet", "TeacherHub.Api.dll"]