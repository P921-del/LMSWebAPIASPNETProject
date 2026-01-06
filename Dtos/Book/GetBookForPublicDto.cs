namespace FCILibararyManagementSystemReactApp.Server.Dtos.Book
{
    public class GetBookForPublicDto
    {
        public string Id { get; set; }
        public byte[] BookCover { get; set; }

        public string BookTitle { get; set; }
        public decimal BookCost { get; set; } = 0.0m;

        public int? ActualStock { get; set; }

    }
}
