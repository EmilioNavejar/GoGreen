namespace Restaurant.Application.DTOs
{
    public class UpdateProductDTO : CreateProductDTO
    {
        public int Stock { get; set; }
        public bool IsActive { get; set; }
    }
}