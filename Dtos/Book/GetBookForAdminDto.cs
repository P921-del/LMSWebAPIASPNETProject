using FCILibararyManagementSystemReactApp.Server.Dtos.Author;
using FCILibararyManagementSystemReactApp.Server.Dtos.Publisher;

namespace FCILibararyManagementSystemReactApp.Server.Dtos.Book
{
    public class GetBookForAdminDto
    {
        public string Id { get; set; }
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

        public List<GetAuthorDto> authors { get; set; } = new List<GetAuthorDto>();

        public List<GetPublisherDto> publishers { get; set; } = new List<GetPublisherDto>();
    }
}
