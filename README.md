# SOLID

## SOLID là gì?

SOLID gồm năm nguyên lý thiết kế phần mềm hướng đối tượng (OOP). Các nguyên lý này giúp code dễ thay đổi, mở rộng, kiểm thử và bảo trì, đồng thời hạn chế ảnh hưởng đến các thành phần khác trong hệ thống.

SOLID định hướng các quyết định thiết kế. Framework cung cấp công cụ để viết ứng dụng, Design Pattern mô tả một cách giải quyết bài toán thiết kế lặp lại, còn Software Architecture mô tả cách tổ chức hệ thống. Mục tiêu cuối cùng khi học SOLID là kiểm soát độ phức tạp và sự thay đổi của phần mềm.

| Nguyên lý | Vấn đề cần giải quyết |
| --- | --- |
| **S** — Single Responsibility | Một module đảm nhận quá nhiều trách nhiệm |
| **O** — Open/Closed | Thêm chức năng mới liên tục phải sửa logic cũ |
| **L** — Liskov Substitution | Thay kiểu cha bằng kiểu con làm sai hành vi mong đợi |
| **I** — Interface Segregation | Một thành phần bị ép phụ thuộc vào những hành vi nó không dùng |
| **D** — Dependency Inversion | Nghiệp vụ phụ thuộc chặt vào chi tiết triển khai |

## Single Responsibility Principle (SRP)

Một module nên có một nhóm trách nhiệm nhất quán, tương ứng với **một lý do để thay đổi**.

- Đánh giá trách nhiệm dựa trên lý do thay đổi. Số lượng method chỉ giúp mình quan sát kích thước của module.
- Gom những hành vi có liên quan chặt chẽ. Tách các trách nhiệm có lý do thay đổi độc lập.
- Phân biệt giữa thực hiện và điều phối. Một class có thể gọi nhiều thành phần để hoàn thành một luồng nghiệp vụ. Việc điều phối luồng đó có thể là trách nhiệm của class.
- Chia module khi có lý do rõ ràng để tránh Overengineering.

Trong bài giỏ hàng, quy tắc giảm giá và cách in tổng kết có thể thay đổi độc lập. Đây là hai lý do để tách phần tính tiền và phần in khỏi class quản lý giỏ. Sau khi chia trách nhiệm, mình dùng DIP để xem các phần đó nên phụ thuộc vào nhau thế nào. [Shopping Cart](01-SingleResponsibility/README.md)

## Dependency Inversion Principle (DIP)

- High-level module và low-level module nên cùng phụ thuộc vào **abstraction**.
- Abstraction mô tả hành vi cần có. Chi tiết triển khai tuân theo hợp đồng đó.

**High-level** là phần xử lý nghiệp vụ chính, ví dụ luồng đặt hàng biết khi nào cần lưu đơn. **Low-level** là phần thực hiện kỹ thuật cụ thể, ví dụ lưu đơn bằng PostgreSQL hoặc gửi thông báo qua email.

Trong bài Order Repository, `OrderService` gọi `IOrderRepository` để lưu đơn. Khi chạy demo, mình truyền vào repository lưu trong bộ nhớ. Cùng hợp đồng đó cũng cho phép dùng một repository giả để kiểm tra lỗi lưu. [Order Repository](05-DependencyInversion/README.md)

## Interface Segregation Principle (ISP)

Một **Consumer** là thành phần sử dụng interface. Interface nên cung cấp nhóm method phù hợp với việc Consumer cần làm.

Khi một interface gộp nhiều nhóm hành vi, thay đổi ở một nhóm có thể kéo theo các Consumer khác. Interface rộng cũng làm việc viết implementation hoặc fake object để kiểm thử khó hơn vì phải xử lý thêm những method Consumer không dùng.

### Ví dụ

Trước khi áp dụng ISP, cả `ProfileController` và `AdminController` cùng phụ thuộc vào `IUserService`.

```csharp
public interface IUserService
{
    void UpdateProfile();
    void ChangePassword();
    void BanUser();
    void DeleteUser();
}
```

Sau khi tách, `ProfileController` dùng `IProfileAction` và `AdminController` dùng `IAdminAction`.

```csharp
public interface IProfileAction
{
    void UpdateProfile();
    void ChangePassword();
}

public interface IAdminAction
{
    void BanUser();
    void DeleteUser();
}
```

Một class có thể triển khai cả hai interface. Cách này giảm phạm vi phụ thuộc của mỗi Consumer và giúp viết fake object nhỏ hơn. Đổi lại, chương trình có thêm interface để đọc và lắp ghép. Hãy nhóm method theo nhu cầu sử dụng thực tế và xử lý quyền gọi thao tác quản trị ở phần Authorization. [User Management](04-InterfaceSegregation/README.md)

### Phân biệt ISP và SRP

- **SRP** hỏi một module đang đảm nhận những trách nhiệm nào và vì sao nó phải thay đổi.
- **ISP** hỏi một Consumer cần phụ thuộc vào những hành vi nào qua interface.

## Open/Closed Principle (OCP)

Một thành phần nên cho phép **mở rộng hành vi mới** mà hạn chế sửa logic hiện có. Abstraction, Polymorphism và Composition là những cách để bổ sung implementation vào một phần chương trình đã ổn định.

Trong bài tính giảm giá, bản đầu dùng `switch` để chọn công thức. Bản sau nhận `IDiscountPolicy`, nên mình có thể thêm class cho voucher và chọn nó tại nơi gọi. Chọn điểm mở rộng dựa trên nhu cầu thực tế. Khi quy tắc hiện tại thay đổi hoặc có lỗi, mình vẫn sửa phần code liên quan. [Discount Policy](02-OpenClosed/README.md)

## Liskov Substitution Principle (LSP)

Khi một đoạn code dùng kiểu cha, thay đối tượng kiểu cha bằng đối tượng kiểu con vẫn phải giữ đúng các hành vi mà kiểu cha đã cam kết.

Trong bài tài khoản ngân hàng, lớp cha ban đầu cho rút đến hết số dư. Tài khoản tiết kiệm lại phải giữ một mức tối thiểu, nên có thể từ chối yêu cầu mà lớp cha cam kết chấp nhận. Bản sau dùng số tiền **có thể rút** làm giới hạn chung. Mỗi loại tài khoản công bố giới hạn của mình và xử lý yêu cầu rút theo cùng quy tắc. [Bank Account](03-LiskovSubstitution/README.md)

## Chạy ví dụ

Mỗi project có hai bản `Before` và `After`. Mở `Program.cs` để đọc các bước chạy thử.

```bash
dotnet build SOLID-Principles-CSharp.sln
dotnet run --project 01-SingleResponsibility
```

Tham khảo [DemoSOLID](https://github.com/white230906/DemoSOLID/blob/main/README.md).
