using FCILibararyManagementSystemReactApp.Server.Dtos.BorrowBook;
using FCILibararyManagementSystemReactApp.Server.Dtos.ReportBook;
using FCILibararyManagementSystemReactApp.Server.Models;

namespace FCILibararyManagementSystemReactApp.Server.Interfaces
{
    public interface IReportBookService
    {
        Task<string> CreateReportBookAsync(CreateReportBookDto createReportBookDto);

        Task<IEnumerable<GetReportBookForStudentDto>?> GetAllReportBooksForStudentAsync(string studentToken, string bookId);

        //Task<IEnumerable<GetBorrowBookForAdminDto>?> SearchOverAllBorrowBooksForAdminUsingBookTitleAsync(string adminToken, string title);

        Task<UpdateReportBookForStudentDto?> GetReportBookByIdAsync(string id, string token);
        //Task<GetBorrowBookForShowDataInUpdatePageForAdminDto?> GetBorrowBookForAdminByIdAsync(string adminToken, string id);

        Task<string> EditReportBookAsync(UpdateReportBookForStudentDto updatedReport, string id);

        Task<string> DeleteReportBookForStudentAsync(string studentToken, string id);

        //Task<int> GetNumberOfBorrowBooksAsync();
    }
}
