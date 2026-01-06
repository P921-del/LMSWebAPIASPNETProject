
namespace FCILibararyManagementSystemReactApp.Server.Dtos.BorrowBook
{
    public class CreateBorrowBookDto
    {

        public string adminToken { get; set; }

        public string MemberId { get; set; }

        public string BookId { get; set; }
        public string IssueDate { get; set; }
        public string DueDate { get; set; }

    }
}
