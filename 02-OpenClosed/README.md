# Open/Closed Principle · Discount Policy

Chạy từ thư mục Solution.

```bash
dotnet run --project 02-OpenClosed
```

Mỗi đơn áp dụng một chính sách. Khách thường trả đủ. Thành viên được giảm 10% và tiền giảm được làm tròn xuống đến đồng. Voucher giảm 20.000 VND khi tạm tính từ 200.000 VND. Tạm tính phải không âm.

## Before

`DiscountCalculator` chọn công thức qua `switch` theo `DiscountType`. Khi bổ sung voucher vào hai chính sách ban đầu, cần thêm giá trị vào enum và thêm nhánh vào calculator.

## After

`DiscountCalculator` nhận `IDiscountPolicy` và kiểm tra tiền giảm trước khi trừ. `VoucherDiscount` bổ sung công thức qua một implementation. `Program.cs` chọn policy, nên điểm lắp ghép vẫn cần biết về voucher mới.

Đổi lại, mỗi công thức có thêm một class và ứng dụng phải chọn policy ở bên ngoài calculator. Với vài quy tắc cố định, `switch` dễ đọc. Interface có giá trị khi các công thức mới xuất hiện thường xuyên và cùng tuân theo hợp đồng về tiền giảm.

Chương trình kiểm tra hai phiên bản với cùng số tiền mong đợi, gồm đơn rỗng, làm tròn tiền giảm và các mốc dưới, đúng, trên ngưỡng voucher.
