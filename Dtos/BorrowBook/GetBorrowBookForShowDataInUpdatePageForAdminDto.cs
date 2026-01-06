namespace FCILibararyManagementSystemReactApp.Server.Dtos.BorrowBook
{
    public class GetBorrowBookForShowDataInUpdatePageForAdminDto
    {
        public string borrowBookId { get; set; }
        public string MemberId { get; set; }
        public string MemberName { get; set; }
        public string BookId { get; set; }
        public string BookTitle { get; set; }
        public string IssueDate { get; set; }
        public string DueDate { get; set; }
    }
}
