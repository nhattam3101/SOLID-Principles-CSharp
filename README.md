# SOLID-Principles-CSharp

Năm bài thực hành SOLID bằng C# trên .NET 10. Mỗi Console Project có bản Before, bản After và kịch bản kiểm chứng chạy từ `Program.cs`. README của từng bài ghi lại hợp đồng nghiệp vụ và trade-off của thiết kế.

| Nguyên lý | Bài thực hành |
| --- | --- |
| Single Responsibility Principle | [Shopping Cart](01-SingleResponsibility/README.md) |
| Open/Closed Principle | [Discount Policy](02-OpenClosed/README.md) |
| Liskov Substitution Principle | [Bank Account](03-LiskovSubstitution/README.md) |
| Interface Segregation Principle | [User Management](04-InterfaceSegregation/README.md) |
| Dependency Inversion Principle | [Order Repository](05-DependencyInversion/README.md) |

Build toàn bộ Solution và chạy một bài từ thư mục gốc.

```bash
dotnet build SOLID-Principles-CSharp.sln
dotnet run --project 02-OpenClosed
```
