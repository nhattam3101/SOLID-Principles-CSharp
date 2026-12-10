namespace _02_OpenClosed.After;

public interface IDiscountPolicy
{
    // Với tạm tính không âm, trả về tiền giảm từ 0 đến tạm tính.
    decimal CalculateDiscount(decimal subtotal);
}
