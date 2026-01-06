using FCILibararyManagementSystemReactApp.Server.Constants;
using FCILibararyManagementSystemReactApp.Server.DbContext;
using FCILibararyManagementSystemReactApp.Server.Dtos.Auth;
using FCILibararyManagementSystemReactApp.Server.Dtos.Author;
using FCILibararyManagementSystemReactApp.Server.Dtos.BorrowBook;
using FCILibararyManagementSystemReactApp.Server.Dtos.Publisher;
using FCILibararyManagementSystemReactApp.Server.interfaces;
using FCILibararyManagementSystemReactApp.Server.Interfaces;
using FCILibararyManagementSystemReactApp.Server.Models;
using Microsoft.EntityFrameworkCore;

namespace FCILibararyManagementSystemReactApp.Server.Services
{
    public class BorrowBookService : IBorrowBookService
    {
        private readonly ApplicationDbContext _context;

        private readonly IAuthService _authService;

        public BorrowBookService(ApplicationDbContext context, IAuthService authService)
        {
            _context = context;
            _authService = authService;
        }


        public async Task<string> CreateBorrowBookAsync(CreateBorrowBookDto createBorrowBookDto)
        {


            UserInfoResultDto? userInfoResultDto = await _authService.MeAsync(createBorrowBookDto.adminToken);
            if (userInfoResultDto is not null)
            {
                if (userInfoResultDto.roles.Any(role => role.Equals(StaticUserRole.ADMIN)))
                {

                    DateTime issueDate = DateTime.Parse(createBorrowBookDto.IssueDate);
                    DateTime dueDate = DateTime.Parse(createBorrowBookDto.DueDate);
                    if(issueDate <= dueDate)
                    {
                        BorrowBook borrow = new BorrowBook()
                        {
                           BorrowedDate = createBorrowBookDto.IssueDate,
                           ReturnDate = createBorrowBookDto.DueDate,
                           ApplicationUserId = createBorrowBookDto.MemberId,
                           BookId = createBorrowBookDto.BookId
                        };

                        await _context.BorrowBooks.AddAsync(borrow);
                        await _context.SaveChangesAsync();

                        return "BorrowBook has been successfully Added.";
                    }
                    return "Due date cannot be before the issue date!.";

                }
                return "Unbookized User";
            }
            return "User Not Found";

        }



        public async Task<IEnumerable<GetBorrowBookForAdminDto>?> GetAllBorrowBooksForAdminAsync(string adminToken)
        {

            UserInfoResultDto? userInfoResultDto = await _authService.MeAsync(adminToken);
            if (userInfoResultDto is not null)
            {
                if (userInfoResultDto.roles.Any(role => role.Equals(StaticUserRole.ADMIN)))
                {
                    List<BorrowBook> list = await _context.BorrowBooks.Where(borrowed => borrowed.isDeleted == false).ToListAsync();
                    List<GetBorrowBookForAdminDto> BorrowedBooks = new List<GetBorrowBookForAdminDto>();
                    var random = new Random();
                    foreach (BorrowBook borrowedBook in list)
                    {
                        ApplicationUser? user = await _context.Users.Where(u => u.IsDeleted == false).FirstOrDefaultAsync(u => u.Id.Equals(borrowedBook.ApplicationUserId) );
                        if (user == null)
                            continue;
                        Book? book = await _context.Books.Where(b => b.isDeleted == false).FirstOrDefaultAsync(b => b.Id.Equals(borrowedBook.BookId));
                        if(book == null)
                            continue;
                        GetBorrowBookForAdminDto borrowDto = new GetBorrowBookForAdminDto()
                        {
                            borrowBookId = borrowedBook.Id,
                            MemberName = user.FullName,
                            BookTitle = book.BookTitle,
                            IssueDate = borrowedBook.BorrowedDate,
                            DueDate = borrowedBook.ReturnDate
                        };
                        BorrowedBooks.Add(borrowDto);
                    }

                    return BorrowedBooks.OrderBy(book => random.Next()).ToList();
                }
                return null;
            }
            return null;
        }


        public async Task<IEnumerable<GetBorrowBookForAdminDto>?> SearchOverAllBorrowBooksForAdminUsingBookTitleAsync(string adminToken, string title)
        {

            UserInfoResultDto? userInfoResultDto = await _authService.MeAsync(adminToken);
            if (userInfoResultDto is not null)
            {
                if (userInfoResultDto.roles.Any(role => role.Equals(StaticUserRole.ADMIN)))
                {
                    if (title is null || title.Equals(string.Empty))
                    {
                        return await GetAllBorrowBooksForAdminAsync(adminToken);
                    }
                    List<GetBorrowBookForAdminDto> list = await (from borrowedBook in _context.BorrowBooks
                                                          join book in _context.Books on borrowedBook.BookId equals book.Id
                                                          join user in _context.Users on borrowedBook.ApplicationUserId equals user.Id
                                                          where book.BookTitle.Equals(title)
                                                          select new GetBorrowBookForAdminDto
                                                          {
                                                              borrowBookId = borrowedBook.Id,
                                                              MemberName = user.FullName,
                                                              BookTitle = book.BookTitle,
                                                              IssueDate = borrowedBook.BorrowedDate,
                                                              DueDate = borrowedBook.ReturnDate
                                                          }).ToListAsync();
                   

                    var random = new Random();
                    return list.OrderBy(borrow => random.Next()).ToList();
                }
                return null;
            }
            return null;
        }

        public async Task<BorrowBook?> GetBorrowBookDetailsByIdAsync(string id)
        {

            BorrowBook? borrow = await _context.BorrowBooks.FirstOrDefaultAsync(borrowbook => borrowbook.Id == id);

            if (borrow is null)
                return null;

            return borrow;
        }

        public async Task<GetBorrowBookForShowDataInUpdatePageForAdminDto?> GetBorrowBookForAdminByIdAsync(string adminToken, string id)
        {

            UserInfoResultDto? userInfoResultDto = await _authService.MeAsync(adminToken);
            if (userInfoResultDto is not null)
            {
                if (userInfoResultDto.roles.Any(role => role.Equals(StaticUserRole.ADMIN)))
                {

                    BorrowBook? borrow = await _context.BorrowBooks.FirstOrDefaultAsync(borrowbook => borrowbook.Id == id && borrowbook.isDeleted == false);

                    if (borrow is null)
                        return null;
                    ApplicationUser? user = await _context.Users.Where(u => u.IsDeleted == false).FirstOrDefaultAsync(u => u.Id == borrow.ApplicationUserId);
                    if (user is null)
                        return null;
                    Book? book = await _context.Books.Where(b => b.isDeleted == false).FirstOrDefaultAsync(b => b.Id == borrow.BookId);
                    if(book is null)
                        return null;

                    return new GetBorrowBookForShowDataInUpdatePageForAdminDto()
                    {
                        borrowBookId = borrow.Id,
                        MemberId = user.Id,
                        MemberName = user.FullName,
                        BookId = book.Id,
                        BookTitle = book.BookTitle,
                        IssueDate = borrow.BorrowedDate,
                        DueDate = borrow.ReturnDate
                    };
                }
                return null;
            }
            return null;
        }
        public async Task<string> DeleteBorrowBookAsync(string adminToken, string id)
        {
            UserInfoResultDto? userInfoResultDto = await _authService.MeAsync(adminToken);
            if (userInfoResultDto is not null)
            {
                if (userInfoResultDto.roles.Any(role => role.Equals(StaticUserRole.ADMIN)))
                {
                
                    int rowsAffected = await _context.BorrowBooks.Where(borrow => borrow.isDeleted == false && borrow.Id == id)
                        .ExecuteUpdateAsync(x => x.SetProperty(borrow => borrow.isDeleted, true));

                    if (rowsAffected == 0)
                    {
                        return "BorrowBook not found.";
                    }

                    return "BorrowBook has been successfully deleted.";
                }
                return "Unbookized User";
            }
            return "User Not Found";
        }

        public async Task<string> EditBorrowBookAsync(UpdateBorrowBookDto updatedBorrowBook)
        {

            UserInfoResultDto? userInfoResultDto = await _authService.MeAsync(updatedBorrowBook.adminToken);
            if (userInfoResultDto is not null)
            {
                if (userInfoResultDto.roles.Any(role => role.Equals(StaticUserRole.ADMIN)))
                {

                    int rowsAffected = await _context.BorrowBooks.Where(borrow => borrow.isDeleted == false && borrow.Id == updatedBorrowBook.borrowBookId)
                                               .ExecuteUpdateAsync(item => item.SetProperty(borrow => borrow.ApplicationUserId, updatedBorrowBook.MemberId)
                                                                               .SetProperty(borrow => borrow.BookId, updatedBorrowBook.BookId)
                                                                                .SetProperty(borrow => borrow.BorrowedDate, updatedBorrowBook.IssueDate)
                                                                                .SetProperty(borrow => borrow.ReturnDate, updatedBorrowBook.DueDate)
                                                                                );
                    
                    if (rowsAffected == 0)
                    {
                        return "BorrowBook not found.";
                    }
                  
                    return "BorrowBook has been successfully updated.";
                    
                }
                return "Unbookized User";
            }
            return "User Not Found";
        }

        public async Task<int> GetNumberOfBorrowBooksAsync()
        {
            return await _context.BorrowBooks.Where(borrow => borrow.isDeleted == false).CountAsync();
        }

    }
}
