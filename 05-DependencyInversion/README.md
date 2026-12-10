# Dependency Inversion Principle · Order Repository

Chạy từ thư mục Solution.

```bash
dotnet run --project 05-DependencyInversion
```

Đơn hàng cần tên khách và tổng tiền lớn hơn 0. Khi tạo thành công, ứng dụng trả về đơn có mã riêng để tra cứu. Mã chưa có trả về `null`. Dữ liệu của demo được lưu trong bộ nhớ.

## Before

`OrderService` tự khởi tạo `InMemoryOrderRepository`. Luồng tạo và tra cứu đơn hoạt động, nhưng đổi cách lưu trữ cần sửa service. Caller cũng không thể chọn kho lưu trữ để mô phỏng lỗi lưu.

## After

`OrderService` phụ thuộc vào `IOrderRepository`, hợp đồng mô tả hai thao tác mà luồng nghiệp vụ cần. Chi tiết lưu trong bộ nhớ triển khai chính hợp đồng đó. `Program.cs` khởi tạo và truyền implementation qua constructor.

Constructor injection là cơ chế truyền dependency. DIP thể hiện ở hướng phụ thuộc trong source code. Service và implementation đều biết hợp đồng, còn service dùng hợp đồng để thực hiện luồng đặt hàng. Trong backend .NET, điểm lắp ghép tương ứng thường là nơi đăng ký dependency trong host.

Đổi lại, ứng dụng phải có chỗ chọn và khởi tạo implementation. Hợp đồng nhỏ giúp đổi cách lưu trữ khi các implementation giữ cùng ngữ nghĩa tạo và tra cứu.

Chương trình chạy cùng một kịch bản tạo và tra cứu cho Before và After. After còn dùng một test double báo lỗi khi lưu để kiểm chứng service chỉ trả đơn sau khi lưu thành công.
