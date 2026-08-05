namespace Restaurant.Domain.Enums
{
    public enum OrderStatus
    {
        Pending = 1,   
        InProcess = 2, 
        Ready = 3,     
        Served = 4,  
        WaitingForPayment = 5,
        Paid = 6,  
        Cancelled = 0  
    }
}