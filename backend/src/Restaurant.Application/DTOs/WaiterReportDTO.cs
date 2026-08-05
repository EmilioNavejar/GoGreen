namespace Restaurant.Application.DTOs
{
    public class WaiterReportDTO
    {
        public string WaiterName { get; set; } = string.Empty;
        public decimal CashSales { get; set; }
        public decimal CardSales { get; set; }
        public decimal TransferSales { get; set; }
        public decimal TotalTips { get; set; }

        public decimal CashTips { get; set; }
        public decimal CardTips { get; set; }
        public decimal TransferTips { get; set; }

        public decimal TotalSales => CashSales + CardSales + TransferSales;
    }
}