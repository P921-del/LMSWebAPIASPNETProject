using FCILibararyManagementSystemReactApp.Server.Dtos.Author;
using FCILibararyManagementSystemReactApp.Server.Dtos.Publisher;

namespace FCILibararyManagementSystemReactApp.Server.Dtos.BorrowBook
{
    public class GetBorrowBookForAdminDto
    {
        public string borrowBookId { get; set; }
        public string MemberName { get; set; }

        public string BookTitle { get; set; }
        public string IssueDate { get; set; }
        public string DueDate { get; set; }
    }
}
