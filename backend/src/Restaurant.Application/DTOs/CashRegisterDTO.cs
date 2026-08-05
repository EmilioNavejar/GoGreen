using System.ComponentModel.DataAnnotations;

namespace Restaurant.Application.DTOs
{
    public class CashRegisterDTO
    {
        public int Id { get; set; }
        public string CashierName { get; set; } = string.Empty;
        public DateTime OpenTime { get; set; }
        public DateTime? CloseTime { get; set; }
        public decimal StartingCash { get; set; }
        public decimal CashSales { get; set; }
        public decimal CardSales { get; set; }
        public decimal ExpectedCash { get; set; }
        public decimal? ActualCash { get; set; }
        public decimal? Difference { get; set; }

        public decimal TransferSales { get; set; }
        public decimal CourtesySales { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}