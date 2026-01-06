namespace FCILibararyManagementSystemReactApp.Server.Dtos.Book
{
    public class GetBookForPublicTwoDto
    {
        public string Id { get; set; }
        public byte[] BookCover { get; set; }

        public string BookTitle { get; set; }
        public decimal BookCost { get; set; } = 0.0m;

        public string? Description { get; set; }

        public int? ActualStock { get; set; }
    }
}
