# 🏪 Warehouse Management System - WinForms C#

[![.NET](https://img.shields.io/badge/.NET-6.0-blue.svg)](https://dotnet.microsoft.com/)
[![SQL Server](https://img.shields.io/badge/SQL%20Server-2019+-red.svg)](https://www.microsoft.com/en-us/sql-server)
[![License](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)

> Hệ thống quản lý kho hàng hoàn chỉnh được phát triển bằng C# WinForms với SQL Server

## 📸 Screenshots

### 🔐 Login Form
![Login](https://via.placeholder.com/600x400/007bff/ffffff?text=Login+Form)

### 🏠 Main Dashboard
![Dashboard](https://via.placeholder.com/600x400/28a745/ffffff?text=Main+Dashboard)

### 📦 Product Management
![Products](https://via.placeholder.com/600x400/ffc107/000000?text=Product+Management)

## ✨ Tính năng chính

### 🔐 Hệ thống xác thực
- ✅ Đăng nhập/đăng ký với mã hóa SHA256
- ✅ Phân quyền Admin/Staff
- ✅ Quản lý người dùng

### 📦 Quản lý sản phẩm
- ✅ CRUD sản phẩm hoàn chỉnh
- ✅ Quản lý danh mục và đơn vị tính
- ✅ Thiết lập ngưỡng tồn kho tối thiểu

### 📊 Quản lý tồn kho
- ✅ Theo dõi tồn kho real-time
- ✅ Cảnh báo sản phẩm sắp hết (màu đỏ)
- ✅ Lịch sử cập nhật tồn kho

### 📥📤 Nhập xuất kho
- 🚧 Tạo phiếu nhập kho từ nhà cung cấp
- 🚧 Tạo phiếu xuất kho cho khách hàng
- 🚧 Tự động cập nhật tồn kho

### 👥 Quản lý đối tác
- 🚧 Quản lý nhà cung cấp
- 🚧 Quản lý khách hàng
- 🚧 Lưu trữ thông tin liên hệ

## 🛠️ Công nghệ sử dụng

- **Framework:** .NET 6.0 Windows Forms
- **Database:** SQL Server 2019+
- **ORM:** ADO.NET với SqlClient
- **Security:** SHA256 Password Hashing
- **Architecture:** 3-Layer (Presentation, Business, Data)

## 🚀 Cài đặt và chạy

### Yêu cầu hệ thống
- Windows 10/11
- .NET 6.0 Runtime
- SQL Server 2019+ hoặc SQL Server Express
- Visual Studio 2022 (để phát triển)

### Bước 1: Clone repository
```bash
git clone https://github.com/yourusername/warehouse-management-winforms.git
cd warehouse-management-winforms
```

### Bước 2: Cài đặt SQL Server
- Tải và cài [SQL Server Express](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (miễn phí)
- Hoặc sử dụng SQL Server hiện có

### Bước 3: Chạy ứng dụng
```bash
cd WarehouseManagement
dotnet restore
dotnet build
dotnet run
```

### Bước 4: Đăng nhập
- **Username:** `admin`
- **Password:** `admin123`

> 💡 Database và bảng sẽ được tự động tạo khi chạy lần đầu!

## 📁 Cấu trúc dự án

```
WarehouseManagement/
├── 📁 Data/
│   └── DatabaseHelper.cs          # Kết nối và quản lý database
├── 📁 Models/
│   └── User.cs                    # Các model entities
├── 📁 Services/
│   ├── UserService.cs             # Logic xử lý user
│   ├── ProductService.cs          # Logic xử lý sản phẩm
│   └── InventoryService.cs        # Logic xử lý tồn kho
├── 📁 Forms/
│   ├── LoginForm.cs               # Form đăng nhập
│   ├── MainForm.cs                # Form chính
│   ├── ProductForm.cs             # Quản lý sản phẩm
│   └── InventoryForm.cs           # Quản lý tồn kho
└── Program.cs                     # Entry point
```

## 🗄️ Database Schema

### Bảng chính
- **Users** - Quản lý người dùng hệ thống
- **Products** - Thông tin sản phẩm
- **Categories** - Danh mục sản phẩm
- **Units** - Đơn vị tính
- **Inventories** - Tồn kho hiện tại
- **Suppliers** - Nhà cung cấp
- **Customers** - Khách hàng

### Connection String
```csharp
Server=localhost;Database=WarehouseManagement;Integrated Security=true;TrustServerCertificate=true;
```

## 🎯 Roadmap

### ✅ Đã hoàn thành
- [x] Hệ thống đăng nhập/đăng ký
- [x] Quản lý sản phẩm cơ bản
- [x] Quản lý tồn kho
- [x] Cảnh báo tồn kho thấp

### 🚧 Đang phát triển
- [ ] Nhập/xuất kho hoàn chỉnh
- [ ] Quản lý nhà cung cấp/khách hàng
- [ ] Báo cáo thống kê
- [ ] In phiếu nhập/xuất

### 🔮 Tương lai
- [ ] API REST
- [ ] Mobile app
- [ ] Barcode scanning
- [ ] Multi-warehouse support

## 🤝 Đóng góp

1. Fork repository
2. Tạo feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to branch (`git push origin feature/AmazingFeature`)
5. Tạo Pull Request

## 📝 License

Dự án này được phân phối dưới MIT License. Xem `LICENSE` để biết thêm thông tin.

## 📞 Liên hệ

- **Author:** Your Name
- **Email:** your.email@example.com
- **Project Link:** [https://github.com/yourusername/warehouse-management-winforms](https://github.com/yourusername/warehouse-management-winforms)

## 🙏 Acknowledgments

- [.NET Foundation](https://dotnetfoundation.org/)
- [Microsoft SQL Server](https://www.microsoft.com/en-us/sql-server)
- [Visual Studio](https://visualstudio.microsoft.com/)

---

⭐ **Nếu project này hữu ích, hãy cho một star nhé!** ⭐