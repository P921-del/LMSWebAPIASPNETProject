using System.ComponentModel.DataAnnotations.Schema;

namespace FCILibararyManagementSystemReactApp.Server.Models
{
    public class OrderItems : BaseModel
    {

        [ForeignKey("order")]
        public string OrderId { get; set; }

        [NotMapped]
        public Order order { get; set; }

        [ForeignKey("book")]
        public string BookId { get; set; }

        [NotMapped]
        public Book book { get; set; }

        public int Quantity { get; set; }

        //[Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

    }
}
