using System.ComponentModel.DataAnnotations.Schema;
using static System.Net.Mime.MediaTypeNames;

namespace FCILibararyManagementSystemReactApp.Server.Models
{
    public class Payment : BaseModel
    {

        [ForeignKey("order")]
        public string OrderId { get; set; }

        [NotMapped]
        public Order order { get; set; }
        public string PaymentMethod { get; set; } // Stripe / PayPal / Visa / Cash

        public string? StripeSessionId { get; set; }
        public string TransactionId { get; set; }

        //[Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        public string Status { get; set; } // Success / Failed / Pending
    }
}
