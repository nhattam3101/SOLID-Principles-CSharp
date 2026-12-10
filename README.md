# SOLID Principles trong C#

SOLID là năm nguyên lý thiết kế phần mềm hướng đối tượng. Mỗi nguyên lý giúp phân tích một câu hỏi cụ thể khi review code, từ việc xác định lý do một module phải sửa đến việc kiểm tra implementation thay thế có giữ đúng hợp đồng hay không.

Các ví dụ dùng C# trên .NET 10. Mỗi project có bản `Before`, bản `After` và `Program.cs` để kiểm chứng hành vi.

| Nguyên lý | Câu hỏi khi review | Bài thực hành |
| --- | --- | --- |
| **S** · Single Responsibility | Những thay đổi độc lập nào đang buộc cùng một module phải sửa? | [Shopping Cart](01-SingleResponsibility/README.md) |
| **O** · Open/Closed | Khi thêm một biến thể nghiệp vụ, những phần ổn định nào phải sửa? | [Discount Policy](02-OpenClosed/README.md) |
| **L** · Liskov Substitution | Implementation thay thế có giữ đúng cam kết mà caller đang dựa vào? | [Bank Account](03-LiskovSubstitution/README.md) |
| **I** · Interface Segregation | Caller thực sự cần những thao tác nào từ interface? | [User Management](04-InterfaceSegregation/README.md) |
| **D** · Dependency Inversion | Luồng nghiệp vụ đang phụ thuộc vào hợp đồng nào để làm việc với hạ tầng? | [Order Repository](05-DependencyInversion/README.md) |

## S · Single Responsibility Principle

Một module nên có **một lý do để thay đổi**. Để xác định trách nhiệm, hãy nhìn vào nguồn phát sinh yêu cầu. Những hành vi phục vụ cùng một quy tắc thường có lý do để ở cùng nhau. Khi quy tắc quản lý dữ liệu, chính sách giá và cách hiển thị thay đổi độc lập, việc đặt chúng chung trong một class khiến nhiều loại yêu cầu cùng chạm vào class đó.

- **Before** — `ShoppingCart` quản lý các dòng hàng, tính tiền và in tổng kết. Đổi ngưỡng giảm giá hoặc đổi cách trình bày đều cần sửa class này.
- **After** — `ShoppingCart` giữ quy tắc thêm và xóa dòng hàng. `CartPricing` tính tổng tiền và tiền giảm. `CartSummaryPrinter` trình bày kết quả.
- **Trade-off** — Bên gọi phải phối hợp thêm hai thành phần. Đổi lại, có thể kiểm chứng chính sách giá bằng danh sách sản phẩm mẫu mà không cần chạy phần in.

## O · Open/Closed Principle

Một module nên **mở cho mở rộng, đóng với sửa đổi**. Khi một nhóm biến thể có xu hướng tăng, hãy giữ phần xử lý chung ổn định và để mỗi biến thể cung cấp hành vi qua cùng một hợp đồng. Phải xác định rõ điểm mở rộng, chẳng hạn công thức giảm giá cho cùng một đơn hàng.

- **Before** — `DiscountCalculator` chọn công thức bằng `switch`. Để hỗ trợ voucher, cần thêm giá trị vào `DiscountType` và thêm nhánh tính voucher.
- **After** — Calculator gọi `IDiscountPolicy`. Công thức voucher nằm trong `VoucherDiscount`. Nơi lắp ghép chọn policy, còn calculator tiếp tục tính số tiền phải trả qua hợp đồng hiện có.
- **Trade-off** — Mỗi policy có thêm một implementation và cần được chọn ở nơi lắp ghép. Một `switch` ngắn vẫn dễ theo dõi khi tập quy tắc nhỏ và ổn định.

## L · Liskov Substitution Principle

Một subtype phải dùng được ở vị trí của kiểu cơ sở mà vẫn giữ **hợp đồng hành vi** của kiểu đó. Subtype phải chấp nhận các đầu vào mà kiểu cơ sở cam kết xử lý, đáp ứng các kết quả đã cam kết và giữ các invariant chung. Caller có thể dựa vào cả kết quả trả về, trạng thái sau thao tác và cách xử lý thất bại.

- **Before** — Hợp đồng của `BankAccount` cho rút mọi khoản dương đến hết số dư. `SavingsAccount` tự đặt thêm điều kiện giữ lại số dư tối thiểu. Với số dư 250.000 VND, yêu cầu rút 250.000 VND hợp lệ theo kiểu cơ sở nhưng bị tài khoản tiết kiệm từ chối.
- **After** — Hợp đồng chung dùng `AvailableToWithdraw`. Cả hai loại tài khoản chấp nhận khoản rút dương đến đúng giới hạn đã công bố. Số dư giảm đúng bằng khoản rút khi thành công và giữ nguyên khi giao dịch bị từ chối.
- **Trade-off** — Khi đổi hợp đồng, caller cũ phải dùng số tiền khả dụng để quyết định mức rút. Giới hạn mới cần được biểu diễn rõ trong API để caller sử dụng được với mọi subtype.

## I · Interface Segregation Principle

Caller chỉ nên phụ thuộc vào **những thao tác nó cần**. Hãy xác định phạm vi interface từ các luồng sử dụng. Một dấu hiệu interface quá rộng là implementation phải ném `NotSupportedException` cho một phần API mà kiểu của nó buộc phải cung cấp.

- **Before** — `UserProfile` chỉ cần tra cứu tên nhưng nhận `IUserManagement`, trong đó có cả thao tác vô hiệu hóa. Vì dùng chung interface này, `UserDirectory` phải triển khai thao tác vô hiệu hóa dù danh bạ chỉ hỗ trợ đọc.
- **After** — `UserProfile` nhận `IUserLookup`. Luồng vô hiệu hóa nhận `IUserAdministration`. Mỗi interface thể hiện một khả năng mà caller thực sự sử dụng.
- **Trade-off** — Caller cần cả hai khả năng phải khai báo cả hai dependency. Có thể giữ những phương thức thường được cùng một nhóm caller sử dụng trong một interface.

## D · Dependency Inversion Principle

Module nghiệp vụ và chi tiết hạ tầng nên **cùng phụ thuộc vào abstraction**. Hợp đồng mô tả những gì nghiệp vụ cần. Chi tiết lưu trữ hoặc tích hợp triển khai hợp đồng đó. Hướng phụ thuộc ở đây là quan hệ giữa các kiểu trong source code, dù lúc chạy service vẫn gọi implementation cụ thể.

- **Before** — `OrderService` tự khởi tạo `InMemoryOrderRepository`, nên việc đổi cách lưu đơn đòi hỏi sửa service.
- **After** — `OrderService` dùng `IOrderRepository` để thêm và tra cứu đơn. Repository trong bộ nhớ triển khai interface, còn `Program.cs` tạo và truyền repository vào service. Demo thay repository bằng một test double để kiểm chứng cách service xử lý lỗi lưu.
- **Trade-off** — Ứng dụng cần nơi lắp ghép các implementation và duy trì cùng ngữ nghĩa nghiệp vụ giữa chúng. Constructor injection là cơ chế truyền dependency. DIP được thể hiện ở việc service phụ thuộc vào hợp đồng do luồng nghiệp vụ cần.

## Chạy bài thực hành

Từ thư mục gốc, build Solution và chạy project muốn đọc.

```bash
dotnet build SOLID-Principles-CSharp.sln
dotnet run --project 02-OpenClosed
```

Khi review một bài, đọc `Program.cs` để biết hành vi mong đợi, rồi đối chiếu `Before` và `After`. README của từng project ghi rõ quy tắc nghiệp vụ và tình huống kiểm chứng của bài đó.
