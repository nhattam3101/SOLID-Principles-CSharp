# Interface Segregation Principle · User Management

Chạy từ thư mục Solution.

```bash
dotnet run --project 04-InterfaceSegregation
```

Hồ sơ tìm người dùng theo ID và hiển thị tên, kể cả khi tài khoản đã bị vô hiệu hóa. Luồng quản trị có thể vô hiệu hóa tài khoản. Nếu ID không tồn tại, thao tác trả về thất bại. Vô hiệu hóa lại một tài khoản đã bị vô hiệu hóa vẫn thành công.

## Before

`UserProfile` chỉ gọi `FindById` nhưng nhận cả `IUserManagement`. `UserDirectory` vì thế phải triển khai `TryDisable` bằng cách ném `NotSupportedException`. Luồng quản trị hợp lệ dùng `UserAdministration` và vẫn hoạt động.

## After

`UserProfile` nhận `IUserLookup`. Luồng quản trị nhận `IUserAdministration`. Mỗi caller có API đúng với nhu cầu của nó. Cả hai luồng dùng cùng dữ liệu trong bộ nhớ, nên trạng thái mới xuất hiện ngay khi tra cứu.

Cái giá của việc tách là có thêm interface và một caller cần cả hai khả năng phải khai báo cả hai dependency. Các interface ở đây bám theo hai luồng sử dụng thực tế.

Chương trình kiểm tra hành vi giống nhau ở hai phiên bản, gồm tra cứu ID chưa tồn tại, vô hiệu hóa lặp lại và giữ nguyên người dùng khác.
