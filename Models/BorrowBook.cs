using System.ComponentModel.DataAnnotations.Schema;

namespace FCILibararyManagementSystemReactApp.Server.Models
{
    public class BorrowBook : BaseModel
    {

        public string BorrowedDate { get; set; }
        public string ReturnDate { get; set; }
        // Computed property (not stored in DB)
        [NotMapped]
        public bool expired  => DateTime.Parse(ReturnDate) < DateTime.Now;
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
