namespace FCILibararyManagementSystemReactApp.Server.Dtos.ReportBook
{
    public class GetReportBookForStudentDto
    {
        public string id { get; set; }

        public string CreatedAt { get; set; }

        public string UserId { get; set; }

        public string UserFullName { get; set;}

        public string UserComment { get; set;}
    }
}
