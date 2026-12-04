# EV.Controls — Modern UI Suite for C# Windows Forms (.NET 10)

Bộ thư viện UI Controls nhẹ, hiện đại, viết bằng C# thuần dành cho **Windows Forms (.NET 10)**, giúp làm mới giao diện các phần mềm quản lý doanh nghiệp (ERP, quản lý kho, bán hàng, sản xuất) mà không phụ thuộc vào các thư viện bên thứ ba nặng nề.

---

## ✨ Tính năng nổi bật

- **Đồng bộ Light & Dark Mode:** Chuyển đổi giao diện sáng/tối tức thì cho toàn bộ Form và tất cả control con thông qua thuộc tính `ThemeMode`.
- **EVDataGridView tối ưu cho nhập liệu & báo cáo:**
  - **Thống kê vùng chọn kiểu Excel:** Tự động tính nhanh `Count`, `Sum`, `Avg`, `Min`, `Max` ngay trên thanh footer khi quét chọn nhiều ô số liệu.
  - **Footer ProgressBar tối giản:** Tích hợp thanh tiến trình vuông góc cạnh, siêu mảnh, màu xanh nhạt tự động thích ứng theo Light/Dark Theme.
  - **Double-Buffered & High DPI:** Cuộn mượt mà, chống giật lag và hiển thị sắc nét trên màn hình độ phân giải cao.
- **Trọn bộ 11+ Controls thiết yếu:**
  - `EVForm`, `EVPanel`, `EVCard`
  - `EVDataGridView`
  - `EVButton`, `EVTextBox`, `EVComboBox`
  - `EVCheckBox`, `EVRadioButton`, `EVToggleSwitch`
  - `EVLabel`, `EVProgressBar`

---

## 🚀 Hướng dẫn cài đặt

### Cách 1: Thêm trực tiếp `EV.Controls.dll` vào Visual Studio Toolbox
1. Tải file `EV.Controls.dll` (hoặc gói `.zip`) tại mục [Releases](https://github.com/ericvo-infotech38/EV-Control/releases).
2. Mở project Windows Forms của bạn trong Visual Studio.
3. Mở cửa sổ **Toolbox** (`Ctrl + Alt + X`), chuột phải vào vùng trống chọn **Add Tab** và đặt tên là `EV.Controls`.
4. Chuột phải vào tab `EV.Controls` vừa tạo $\rightarrow$ chọn **Choose Items...** $\rightarrow$ bấm **Browse...** và chọn tới file `EV.Controls.dll`.
5. Nhấn **OK** để hiển thị toàn bộ controls lên Toolbox và kéo thả vào Form.

### Cách 2: Cài đặt qua gói NuGet (`.nupkg`)
Cài đặt thông qua NuGet Package Manager hoặc CLI:
```bash
dotnet add package EV.Controls