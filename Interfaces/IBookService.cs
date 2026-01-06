using FCILibararyManagementSystemReactApp.Server.Dtos.Book;
using FCILibararyManagementSystemReactApp.Server.Dtos.Member;
using FCILibararyManagementSystemReactApp.Server.Models;

namespace FCILibararyManagementSystemReactApp.Server.Interfaces
{
    public interface IBookService
    {
        Task<string> CreateBookAsync(CreateBookDto createBookDto);

        Task<bool> CheckBookTitleUniqueForCreate(string adminToken, string title);

        Task<bool> CheckBookTitleUniqueForUpdate(string adminToken, string bookId, string title);

        Task<IEnumerable<GetBookForAdminDto>> GetAllBooksForAdminAsync(string adminToken);

        Task<IEnumerable<GetBookForAdminDto>?> SearchOverAllBooksForAdminUsingBookTitleAsync(string adminToken, string title);

        Task<IEnumerable<GetBookForPublicDto>> GetAllBooksForPublicAsync();

        Task<IEnumerable<GetBookForPublicDto>> SearchOverAllBooksForPublicUsingBookTitleAsync(string title);

        Task<Book?> GetBookDetailsByIdAsync(string id);
        Task<GetBookForAdminDto?> GetBookForAdminByIdAsync(string adminToken, string id);
        Task<GetBookForPublicTwoDto?> GetBookForPublicByIdAsync(string id);

        Task<string> DeleteBookAsync(string adminToken, string id);

        Task<string> EditBookAsync(UpdateBookDto updatedBook);

        Task<int> GetNumberOfBooksAsync();
    }
}
