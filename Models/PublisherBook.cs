using System.ComponentModel.DataAnnotations.Schema;

namespace FCILibararyManagementSystemReactApp.Server.Models
{
    public class PublisherBook : BaseModel
    {
        public string PublisherId { get; set; }
        [NotMapped]
        public Publisher Publisher { get; set; }

        public string BookId { get; set; }
        [NotMapped]
        public Book Book { get; set; }
    }
}
