using FCILibararyManagementSystemReactApp.Server.Dtos.BorrowBook;
using FCILibararyManagementSystemReactApp.Server.Models;

namespace FCILibararyManagementSystemReactApp.Server.Interfaces
{
    public interface IBorrowBookService
    {
        Task<string> CreateBorrowBookAsync(CreateBorrowBookDto createBorrowBookDto);

        Task<IEnumerable<GetBorrowBookForAdminDto>?> GetAllBorrowBooksForAdminAsync(string adminToken);

        Task<IEnumerable<GetBorrowBookForAdminDto>?> SearchOverAllBorrowBooksForAdminUsingBookTitleAsync(string adminToken, string title);

        Task<BorrowBook?> GetBorrowBookDetailsByIdAsync(string id);
        Task<GetBorrowBookForShowDataInUpdatePageForAdminDto?> GetBorrowBookForAdminByIdAsync(string adminToken, string id);


        Task<string> DeleteBorrowBookAsync(string adminToken, string id);

        Task<string> EditBorrowBookAsync(UpdateBorrowBookDto updatedBook);

        Task<int> GetNumberOfBorrowBooksAsync();
    }
}
