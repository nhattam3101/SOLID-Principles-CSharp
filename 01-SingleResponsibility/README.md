# Single Responsibility Principle · Shopping Cart

Chạy từ thư mục Solution.

```bash
dotnet run --project 01-SingleResponsibility
```

`Program.cs` chạy cùng một kịch bản cho hai phiên bản và so sánh đầu ra. Kịch bản kiểm chứng việc gộp sản phẩm trùng mã, tính tiền dưới và đúng ngưỡng 500.000 VND, làm tròn tiền giảm, xóa cả dòng, giữ nguyên giỏ sau thao tác lỗi và xử lý giỏ trống. Mỗi phiên bản in bản tổng kết khi vừa đạt ngưỡng, thông báo thao tác lỗi và bản tổng kết khi giỏ trống.

## Before

`Before.ShoppingCart` giữ trạng thái giỏ, kiểm tra thao tác thêm và xóa, tính tổng tiền và in tổng kết. Phiên bản này đáp ứng nghiệp vụ hiện tại. Cùng một class phải sửa khi quy tắc quản lý giỏ, chính sách giá hoặc cách trình bày thay đổi.

## After

| Nếu yêu cầu thay đổi | Nơi sửa chính |
| --- | --- |
| Giới hạn số lượng của mỗi sản phẩm trong giỏ | `After.ShoppingCart` |
| Đổi ngưỡng hoặc phần trăm giảm giá | `After.CartPricing` |
| Đổi nhãn hoặc thứ tự các dòng trong bản tổng kết | `After.CartSummaryPrinter` |

`Program.cs` nối ba phần lại. Hai phiên bản dùng chung `Product` và `ShoppingCartItem`. Giỏ công khai danh sách chỉ đọc và thay dòng bằng một record mới khi cộng số lượng, nên thao tác thay đổi số lượng đi qua quy tắc của giỏ.

After có thêm hai class và bên gọi phải truyền danh sách cùng kết quả tính tiền khi in. Khi thay quy tắc giảm giá, có thể kiểm chứng `CartPricing` bằng các dòng hàng mẫu mà không cần console. Logic quản lý giỏ giống nhau ở hai thư mục để mỗi phiên bản minh họa đầy đủ thiết kế của nó.
