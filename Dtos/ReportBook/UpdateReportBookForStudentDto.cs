using System.ComponentModel.DataAnnotations;

namespace FCILibararyManagementSystemReactApp.Server.Dtos.ReportBook
{
    public class UpdateReportBookForStudentDto
    {
        [Required]
        public string StudentToken { get; set; }

        [Required]
        public string BookId { get; set; }

        [Required]
        public string Comment { get; set; }
    }
}
