namespace BACKEND.DTO
{
    public class OrderInsertDTO
    {
        public string? CustomerName { get; set; }
        public int quantity { get; set; }
        public int FlavorId { get; set; }
    }
}
