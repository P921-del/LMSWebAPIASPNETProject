namespace FCILibararyManagementSystemReactApp.Server.Dtos.Cart
{
    public class CartDto
    {
        public string customarToken { get; set; }

        public string bookId { get; set; }
        public byte[] bookCover { get; set; }
        public string bookTitle { get; set; }
        public decimal bookCost { get; set; }
        public int quantity { get; set; }
    }
}
