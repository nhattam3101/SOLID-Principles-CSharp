# Liskov Substitution Principle · Bank Account

Chạy từ thư mục Solution.

```bash
dotnet run --project 03-LiskovSubstitution
```

Tài khoản thanh toán cho rút hết số dư. Tài khoản tiết kiệm giữ lại một số dư tối thiểu. Yêu cầu rút bị từ chối phải giữ nguyên số dư.

## Before

`BankAccount.TryWithdraw` cam kết rút được mọi số tiền dương đến hết `Balance`. `SavingsAccount` ghi đè phương thức và đặt thêm điều kiện giữ số dư tối thiểu. Với số dư 250.000 VND và mức tối thiểu 100.000 VND, caller dùng kiểu `BankAccount` yêu cầu rút 250.000 VND theo hợp đồng nhưng bị từ chối khi nhận `SavingsAccount`.

## After

Hợp đồng chung công bố `AvailableToWithdraw`. Mỗi subtype cung cấp giới hạn từ 0 đến `Balance`. Phương thức `TryWithdraw` dùng quy tắc chung và giảm số dư đúng bằng số tiền rút khi thành công. Tài khoản tiết kiệm trong ví dụ công bố 150.000 VND, nên caller có thể chọn một số tiền hợp lệ qua cùng API.

Trade-off của việc sửa hợp đồng là caller cũ phải dùng `AvailableToWithdraw` khi quyết định số tiền rút. Nếu một caller thực sự yêu cầu rút toàn bộ `Balance`, kiểu tham số của caller cần thể hiện khả năng nghiệp vụ đó.

Chương trình tái hiện điểm vi phạm ở Before, sau đó dùng cùng một phép kiểm chứng cho hai subtype ở After, gồm rút tới đúng giới hạn, từ chối số tiền vượt giới hạn, giữ nguyên số dư khi thất bại và nạp thêm tiền.
