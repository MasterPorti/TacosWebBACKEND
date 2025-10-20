using System.ComponentModel.DataAnnotations.Schema;

namespace BACKEND.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string CustomerName { get; set; }
        public DateTime OrderDate { get; set; }

        public int quantity { get; set; }
        public int FlavorId { get; set; }

        [ForeignKey("FlavorId")]
        public virtual Flavor Flavor { get; set; }
    }
}
