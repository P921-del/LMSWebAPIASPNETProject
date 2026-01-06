using FCILibararyManagementSystemReactApp.Server.Dtos.Author;
using FCILibararyManagementSystemReactApp.Server.Dtos.Publisher;

namespace FCILibararyManagementSystemReactApp.Server.Dtos.Book
{
    public class UpdateBookDto
    {

        public string adminToken { get; set; }

        public string Id { get; set; }

        public IFormFile? BookCover { get; set; }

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

        public List<string> Authors_Ids { get; set; } = new List<string>();

        public List<string> Publishers_Ids { get; set; } = new List<string>();

    }
}
