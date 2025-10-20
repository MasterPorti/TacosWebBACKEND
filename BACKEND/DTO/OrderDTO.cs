namespace BACKEND.DTO
{
    public class OrderDTO
    {
        public int Id { get; set; }
        public string CustomerName { get; set; }
        public DateTime OrderDate { get; set; }
        public int quantity { get; set; }
        public int FlavorId { get; set; }
    }
}
