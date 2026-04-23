public interface ICommission
{
    decimal CommissionRate { get; set; }
    decimal TotalSales { get; set; }

    decimal CalculateCommission();
}