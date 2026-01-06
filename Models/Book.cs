using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc;
namespace FCILibararyManagementSystemReactApp.Server.Models
{
    public class Book : BaseModel
    {
        public byte[] BookCover { get; set; }

        public string BookTitle { get; set; }

        public string Language { get; set; }
        public string Edition { get; set; } = "First";
        public string Genre { get; set; }
        public decimal BookCost { get; set; } = 0.0m;
        public int NoOfPages { get; set; }
        public int? ActualStock { get; set; }
        public string PublishDate { get; set; }

        public int? CurrentStock { get; set; }
        public decimal BookBorrowCost { get; set; } = 0.0m;
        public string? BookDescription { get; set; } = string.Empty;

        [NotMapped]
        public virtual IList<AuthorBook> AuthorBooks { get; set; } = new List<AuthorBook>();
        [NotMapped]
        public virtual IList<PublisherBook> PublisherBooks { get; set; } = new List<PublisherBook>();
        [NotMapped]
        public virtual ICollection<BorrowBook> BorrowedBooks { get; set; } = new List<BorrowBook>();
        [NotMapped]
        public virtual ICollection<ReportForBook> ReportedBooks { get; set; } = new List<ReportForBook>();
    }
}
