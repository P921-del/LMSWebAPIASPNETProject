using System.ComponentModel.DataAnnotations.Schema;

namespace FCILibararyManagementSystemReactApp.Server.Models
{
    public class AuthorBook : BaseModel
    {

        public string AuthorId { get; set; }
        [NotMapped]
        public Author Author { get; set; }

        public string BookId { get; set; }
        [NotMapped]
        public Book Book { get; set; }
    }
}
