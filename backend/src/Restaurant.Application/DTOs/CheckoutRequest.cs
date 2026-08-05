namespace Restaurant.Application.DTOs
{
    public class CheckoutRequest
    {
        public string PaymentMethod { get; set; } = string.Empty;
        public decimal TipAmount { get; set; }
    }
}