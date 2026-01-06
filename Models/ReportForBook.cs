using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FCILibararyManagementSystemReactApp.Server.Models
{
    public class ReportForBook : BaseModel
    {

        public string report { get; set; }
        [ForeignKey("ApplicationUser")]
        public string ApplicationUserId { get; set; }

        [ForeignKey("Book")]
        public string BookId { get; set; }

        [NotMapped]
        public virtual ApplicationUser ApplicationUser { get; set; }
        [NotMapped]
        public virtual Book Book { get; set; }
    }
}
