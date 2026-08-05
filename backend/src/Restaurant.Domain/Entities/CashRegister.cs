using System.ComponentModel.DataAnnotations;

namespace Restaurant.Domain.Entities
{
    public class CashRegister
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public User? User { get; set; }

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

        [MaxLength(20)]
        public string Status { get; set; } = "Open";
    }
}