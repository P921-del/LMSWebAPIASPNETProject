using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Net.NetworkInformation;

namespace FCILibararyManagementSystemReactApp.Server.Models
{
    public class Order : BaseModel
    {
        [ForeignKey("User")]
        public string UserId { get; set; }

        [NotMapped]
        public ApplicationUser User { get; set; }

        //[Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        public string Status { get; set; } // Pending | Paid | Cancelled
    }
}
