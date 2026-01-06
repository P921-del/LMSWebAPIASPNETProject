using FCILibararyManagementSystemReactApp.Server.Dtos.Author;
using FCILibararyManagementSystemReactApp.Server.Dtos.Publisher;

namespace FCILibararyManagementSystemReactApp.Server.Dtos.BorrowBook
{
    public class UpdateBorrowBookDto
    {

        public string adminToken { get; set; }
        public string borrowBookId { get; set; }
        public string MemberId { get; set; }

        public string BookId { get; set; }
        public string IssueDate { get; set; }
        public string DueDate { get; set; }

    }
}
