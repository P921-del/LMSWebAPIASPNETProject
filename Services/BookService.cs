using FCILibararyManagementSystemReactApp.Server.Constants;
using FCILibararyManagementSystemReactApp.Server.DbContext;
using FCILibararyManagementSystemReactApp.Server.Dtos.Auth;
using FCILibararyManagementSystemReactApp.Server.Dtos.Author;
using FCILibararyManagementSystemReactApp.Server.Dtos.Book;
using FCILibararyManagementSystemReactApp.Server.Dtos.Publisher;
using FCILibararyManagementSystemReactApp.Server.Functions;
using FCILibararyManagementSystemReactApp.Server.interfaces;
using FCILibararyManagementSystemReactApp.Server.Interfaces;
using FCILibararyManagementSystemReactApp.Server.Models;
using Microsoft.EntityFrameworkCore;
using static System.Reflection.Metadata.BlobBuilder;

namespace FCILibararyManagementSystemReactApp.Server.Services
{
    public class BookService : IBookService
    {
        private readonly ApplicationDbContext _context;

        private readonly IAuthService _authService;

        public BookService(ApplicationDbContext context, IAuthService authService)
        {
            _context = context;
            _authService = authService;
        }


        public async Task<string> CreateBookAsync(CreateBookDto createBookDto)
        {


            UserInfoResultDto? userInfoResultDto = await _authService.MeAsync(createBookDto.adminToken);
            if (userInfoResultDto is not null)
            {
                if (userInfoResultDto.roles.Any(role => role.Equals(StaticUserRole.ADMIN)))
                {

                    byte[] bookCover = Image.ConvertImageToByteArray(createBookDto.BookCover);
                    Book book = new Book()
                    {
                        BookCover = bookCover,
                        BookTitle = createBookDto.BookTitle,
                        Language = createBookDto.Language,
                        Edition = createBookDto.Edition,
                        Genre = createBookDto.Genre,
                        BookCost = createBookDto.BookCost,
                        NoOfPages = createBookDto.NoOfPages,
                        ActualStock = createBookDto.ActualStock,
                        PublishDate = createBookDto.PublishDate,
                        CurrentStock = createBookDto.CurrentStock,
                        BookBorrowCost = createBookDto.BookBorrowCost,
                        BookDescription = createBookDto.BookDescription,
                    };

                    await _context.Books.AddAsync(book);
                    await _context.SaveChangesAsync();

                    foreach(string authorId in createBookDto.Authors_Ids)
                    {
                        AuthorBook authorBook = new AuthorBook()
                        {
                            AuthorId = authorId,
                            BookId = book.Id
                        };

                        await _context.AuthorBooks.AddAsync(authorBook);
                        await _context.SaveChangesAsync();
                    }
                   
                    foreach(string publisherId in createBookDto.Publishers_Ids)
                    {
                        PublisherBook publisherBook = new PublisherBook()
                        {
                            PublisherId = publisherId,
                            BookId = book.Id
                        };

                        await _context.PublisherBooks.AddAsync(publisherBook);
                        await _context.SaveChangesAsync();
                    }

                    return "Book has been successfully Added.";

                }
                return "Unbookized User";
            }
            return "User Not Found";

        }

        public async Task<bool> CheckBookTitleUniqueForCreate(string adminToken, string title)
        {
            UserInfoResultDto? userInfoResultDto = await _authService.MeAsync(adminToken);
            if (userInfoResultDto is not null)
            {
                if (userInfoResultDto.roles.Any(role => role.Equals(StaticUserRole.ADMIN)))
                {
                    var book = await _context.Books.Where(book => book.isDeleted == false)
                                               .FirstOrDefaultAsync(book => book.BookTitle.Equals(title));
                    if (book == null)
                        return true;
                    return false;
                }
                return false;
            }
            return false;
        }
        public async Task<bool> CheckBookTitleUniqueForUpdate(string adminToken, string bookId, string title)
        {
            UserInfoResultDto? userInfoResultDto = await _authService.MeAsync(adminToken);
            if (userInfoResultDto is not null)
            {
                if (userInfoResultDto.roles.Any(role => role.Equals(StaticUserRole.ADMIN)))
                {
                    var book = await _context.Books.Where(book => book.isDeleted == false)
                                               .FirstOrDefaultAsync(book => book.Id != bookId && book.BookTitle.Equals(title));
                    if (book == null)
                        return true;
                    return false;
                }
                return false;
            }
            return false;
        }

        public async Task<IEnumerable<GetBookForAdminDto>?> GetAllBooksForAdminAsync(string adminToken)
        {

            UserInfoResultDto? userInfoResultDto = await _authService.MeAsync(adminToken);
            if (userInfoResultDto is not null)
            {
                if (userInfoResultDto.roles.Any(role => role.Equals(StaticUserRole.ADMIN)))
                {
                    List<Book> list = await _context.Books.Where(book => book.isDeleted == false).ToListAsync();
                    List<GetBookForAdminDto> Books = new List<GetBookForAdminDto>();
                    var random = new Random();
                    foreach (Book book in list)
                    {
                        GetBookForAdminDto bookDto = new GetBookForAdminDto()
                        {
                            Id = book.Id,
                            BookCover = book.BookCover,
                            BookTitle = book.BookTitle,
                            Language = book.Language,
                            Edition = book.Edition,
                            Genre = book.Genre,
                            BookCost = book.BookCost,
                            NoOfPages = book.NoOfPages,
                            ActualStock = book.ActualStock,
                            PublishDate = book.PublishDate,
                            CurrentStock = book.CurrentStock,
                            BookBorrowCost = book.BookBorrowCost,
                            BookDescription = book.BookDescription,
                        };
                        List<AuthorBook>? authorBooks = await _context.AuthorBooks.Where(x => x.BookId == book.Id).ToListAsync();
                        if (authorBooks != null)
                        {
                            foreach (AuthorBook item in authorBooks)
                            {
                                Author? author = await _context.Authors.FirstOrDefaultAsync(x => x.Id == item.AuthorId);
                                if (author != null)
                                {
                                    bookDto.authors.Add(new GetAuthorDto()
                                    {
                                        Id = author.Id,
                                        Name = author.AuthorName
                                    });
                                }
                               
                            }

                        }
                        

                        List<PublisherBook>? publisherBooks = await _context.PublisherBooks.Where(x => x.BookId == book.Id).ToListAsync();
                        if (publisherBooks != null)
                        {
                            foreach (PublisherBook item in publisherBooks)
                            {
                                Publisher? publisher = await _context.Publishers.FirstOrDefaultAsync(x => x.Id == item.PublisherId);
                                if (publisher != null)
                                {
                                    bookDto.publishers.Add(new GetPublisherDto()
                                    {
                                        Id = publisher.Id,
                                        Name = publisher.PublisherName
                                    });
                                }
                               
                            }

                        }
                      
                        Books.Add(bookDto);
                    }

                    return Books.OrderBy(book => random.Next() ).ToList();
                }
                return null;
            }
            return null;
        }


        public async Task<IEnumerable<GetBookForAdminDto>?> SearchOverAllBooksForAdminUsingBookTitleAsync(string adminToken, string title)
        {

            UserInfoResultDto? userInfoResultDto = await _authService.MeAsync(adminToken);
            if (userInfoResultDto is not null)
            {
                if (userInfoResultDto.roles.Any(role => role.Equals(StaticUserRole.ADMIN)))
                {
                    if(title is null || title.Equals(string.Empty))
                    {
                        return await GetAllBooksForAdminAsync(adminToken);
                    }
                    List<Book> list = await _context.Books.Where(book => book.BookTitle.StartsWith(title.Trim()) && book.isDeleted == false).ToListAsync();
                    List<GetBookForAdminDto> Books = new List<GetBookForAdminDto>();
                    foreach (Book book in list)
                    {
                        GetBookForAdminDto bookDto = new GetBookForAdminDto()
                        {
                            Id = book.Id,
                            BookCover = book.BookCover,
                            BookTitle = book.BookTitle,
                            Language = book.Language,
                            Edition = book.Edition,
                            Genre = book.Genre,
                            BookCost = book.BookCost,
                            NoOfPages = book.NoOfPages,
                            ActualStock = book.ActualStock,
                            PublishDate = book.PublishDate,
                            CurrentStock = book.CurrentStock,
                            BookBorrowCost = book.BookBorrowCost,
                            BookDescription = book.BookDescription,
                        };
                        List<AuthorBook>? authorBooks = await _context.AuthorBooks.Where(x => x.BookId == book.Id).ToListAsync();
                        if (authorBooks != null)
                        {
                            foreach (AuthorBook item in authorBooks)
                            {
                                Author? author = await _context.Authors.FirstOrDefaultAsync(x => x.Id == item.AuthorId);
                                if (author != null)
                                {
                                    bookDto.authors.Add(new GetAuthorDto()
                                    {
                                        Id = author.Id,
                                        Name = author.AuthorName
                                    });
                                }
                               
                            }

                        }
                        

                        List<PublisherBook>? publisherBooks = await _context.PublisherBooks.Where(x => x.BookId == book.Id).ToListAsync();
                        if (publisherBooks != null)
                        {
                            foreach (PublisherBook item in publisherBooks)
                            {
                                Publisher? publisher = await _context.Publishers.FirstOrDefaultAsync(x => x.Id == item.PublisherId);
                                if (publisher != null)
                                {
                                    bookDto.publishers.Add(new GetPublisherDto()
                                    {
                                        Id = publisher.Id,
                                        Name = publisher.PublisherName
                                    });
                                }
                               
                            }

                        }
                    
                        Books.Add(bookDto);
                    }
                    var random = new Random();
                    return Books.OrderBy(book => random.Next() ).ToList();
                }
                return null;
            }
            return null;
        }


        public async Task<IEnumerable<GetBookForPublicDto>> GetAllBooksForPublicAsync()
        {

          
                    List<Book> list = await _context.Books.Where(book => book.isDeleted == false).ToListAsync();
                    List<GetBookForPublicDto> Books = new List<GetBookForPublicDto>();
                    var random = new Random();
                    foreach (Book book in list)
                    {
                        GetBookForPublicDto bookDto = new GetBookForPublicDto()
                        {
                            Id = book.Id,
                            BookCover = book.BookCover,
                            BookTitle = book.BookTitle,                    
                            BookCost = book.BookCost,                       
                            ActualStock = book.ActualStock
                        };
                       
                        Books.Add(bookDto);
                    }

                    return Books.OrderBy(book => random.Next()).ToList();
        
        }


        public async Task<IEnumerable<GetBookForPublicDto>> SearchOverAllBooksForPublicUsingBookTitleAsync(string title)
        {


            if (title is null || title.Equals(string.Empty))
            {
                return await GetAllBooksForPublicAsync();
            }
            List<Book> list = await _context.Books.Where(book => book.BookTitle.StartsWith(title.Trim()) && book.isDeleted == false).ToListAsync();
            List<GetBookForPublicDto> Books = new List<GetBookForPublicDto>();
            foreach (Book book in list)
            {
                GetBookForPublicDto bookDto = new GetBookForPublicDto()
                {
                    Id = book.Id,
                    BookCover = book.BookCover,
                    BookTitle = book.BookTitle,
                    BookCost = book.BookCost,
                    ActualStock = book.ActualStock,
                };

                Books.Add(bookDto);
            }
            var random = new Random();
            return Books.OrderBy(book => random.Next()).ToList();

        }


        public async Task<Book?> GetBookDetailsByIdAsync(string id)
        {

            Book? book = await _context.Books.FirstOrDefaultAsync(book => book.Id == id);

            if (book is null)
                return null;

            return book;
        }

        public async Task<GetBookForAdminDto?> GetBookForAdminByIdAsync(string adminToken, string id)
        {

            UserInfoResultDto? userInfoResultDto = await _authService.MeAsync(adminToken);
            if (userInfoResultDto is not null)
            {
                if (userInfoResultDto.roles.Any(role => role.Equals(StaticUserRole.ADMIN)))
                {

                    Book? book = await _context.Books.FirstOrDefaultAsync(book => book.Id == id && book.isDeleted == false);

                    if (book is null)
                        return null;

                    GetBookForAdminDto bookDto = new GetBookForAdminDto()
                    {
                        BookCover = book.BookCover,
                        BookTitle = book.BookTitle,
                        Language = book.Language,
                        Edition = book.Edition,
                        Genre = book.Genre,
                        BookCost = book.BookCost,
                        NoOfPages = book.NoOfPages,
                        ActualStock = book.ActualStock,
                        PublishDate = book.PublishDate,
                        CurrentStock = book.CurrentStock,
                        BookBorrowCost = book.BookBorrowCost,
                        BookDescription = book.BookDescription,
                    };
                    List<AuthorBook>? authorBooks = await _context.AuthorBooks.Where(x => x.BookId == book.Id).ToListAsync();
                    if (authorBooks != null)
                    {
                        foreach (AuthorBook item in authorBooks)
                        {
                            Author? author = await _context.Authors.FirstOrDefaultAsync(x => x.Id == item.AuthorId);
                            if (author != null)
                            {
                                bookDto.authors.Add(new GetAuthorDto()
                                {
                                    Id = author.Id,
                                    Name = author.AuthorName
                                });
                            }
                            else
                                return null;
                        }

                    }
                    else
                    {
                        return null;
                    }

                    List<PublisherBook>? publisherBooks = await _context.PublisherBooks.Where(x => x.BookId == book.Id).ToListAsync();
                    if (publisherBooks != null)
                    {
                        foreach (PublisherBook item in publisherBooks)
                        {
                            Publisher? publisher = await _context.Publishers.FirstOrDefaultAsync(x => x.Id == item.PublisherId);
                            if (publisher != null)
                            {
                                bookDto.publishers.Add(new GetPublisherDto()
                                {
                                    Id = publisher.Id,
                                    Name = publisher.PublisherName
                                });
                            }
                            else
                                return null;
                        }

                    }
                    else
                    {
                        return null;
                    }

                    return bookDto;
                }
                return null;
            }
            return null;
        }


        public async Task<GetBookForPublicTwoDto?> GetBookForPublicByIdAsync(string id)
        {

            Book? book = await _context.Books.FirstOrDefaultAsync(book => book.Id == id && book.isDeleted == false && book.isActive == true);

            if (book is null)
                return null;

            GetBookForPublicTwoDto bookDto = new GetBookForPublicTwoDto()
            {
                Id = book.Id,
                BookCover = book.BookCover,
                BookTitle = book.BookTitle,
                BookCost = book.BookCost,
                Description = book.BookDescription,
                ActualStock = book.ActualStock,
            };

            return bookDto;

        }


        public async Task<string> DeleteBookAsync(string adminToken, string id)
        {
            UserInfoResultDto? userInfoResultDto = await _authService.MeAsync(adminToken);
            if (userInfoResultDto is not null)
            {
                if (userInfoResultDto.roles.Any(role => role.Equals(StaticUserRole.ADMIN)))
                {
                    Book? existingBook = await GetBookDetailsByIdAsync(id);
                    if (existingBook is null)
                        return string.Empty;

                    existingBook.isDeleted = true;
                    _context.Books.Update(existingBook);
                    await _context.SaveChangesAsync();

                    List<AuthorBook> authorBooks = await _context.AuthorBooks.Where(x => x.BookId == existingBook.Id).ToListAsync();
                    if (authorBooks.Any())
                    {

                        foreach(AuthorBook authorBook in authorBooks)
                        {
                            authorBook.isDeleted = true;
                        }

                        _context.AuthorBooks.UpdateRange(authorBooks);
                        await _context.SaveChangesAsync();
                    }

                    List<PublisherBook> publisherBooks = await _context.PublisherBooks.Where(x => x.BookId == existingBook.Id).ToListAsync();
                    if (publisherBooks.Any())
                    {

                        foreach(PublisherBook publisherBook in publisherBooks)
                        {
                            publisherBook.isDeleted = true;
                        }

                        _context.PublisherBooks.UpdateRange(publisherBooks);
                        await _context.SaveChangesAsync();
                    }

                    return "Book has been successfully deleted.";
                }
                return "Unbookized User";
            }
            return "User Not Found";
        }

        public async Task<string> EditBookAsync(UpdateBookDto updatedBook)
        {

            UserInfoResultDto? userInfoResultDto = await _authService.MeAsync(updatedBook.adminToken);
            if (userInfoResultDto is not null)
            {
                if (userInfoResultDto.roles.Any(role => role.Equals(StaticUserRole.ADMIN)))
                {
                    
                    Book? existingBook = await GetBookDetailsByIdAsync(updatedBook.Id);
                    if (existingBook is null)
                        return string.Empty;
                    if (updatedBook.BookCover != null)
                        existingBook.BookCover = Image.ConvertImageToByteArray(updatedBook.BookCover);
                    existingBook.UpdatedAt = DateTime.Now;
                    existingBook.BookTitle = updatedBook.BookTitle;
                    existingBook.Language = updatedBook.Language;
                    existingBook.Edition = updatedBook.Edition;
                    existingBook.Genre = updatedBook.Genre;
                    existingBook.BookCost = updatedBook.BookCost;
                    existingBook.NoOfPages = updatedBook.NoOfPages;
                    existingBook.ActualStock = updatedBook.ActualStock;
                    existingBook.PublishDate = updatedBook.PublishDate;
                    existingBook.CurrentStock = updatedBook.CurrentStock;
                    existingBook.BookBorrowCost = updatedBook.BookBorrowCost;
                    existingBook.BookDescription = updatedBook.BookDescription;
                    int rowsAffected = 0;
                    if (updatedBook.BookCover != null)
                    {
                        rowsAffected = await _context.Books.Where(book => book.isDeleted == false && book.Id == updatedBook.Id)
                                               .ExecuteUpdateAsync(item => item.SetProperty(book => book.BookCover, Image.ConvertImageToByteArray(updatedBook.BookCover) )
                                                                                .SetProperty(book => book.UpdatedAt, DateTime.Now)
                                                                                .SetProperty(book => book.BookTitle, updatedBook.BookTitle)
                                                                                .SetProperty(book => book.Language, updatedBook.Language)
                                                                                .SetProperty(book => book.Edition, updatedBook.Edition)
                                                                                .SetProperty(book => book.Genre, updatedBook.Genre)
                                                                                .SetProperty(book => book.BookCost, updatedBook.BookCost)
                                                                                .SetProperty(book => book.NoOfPages, updatedBook.NoOfPages)
                                                                                .SetProperty(book => book.ActualStock, updatedBook.ActualStock)
                                                                                .SetProperty(book => book.PublishDate, updatedBook.PublishDate)
                                                                                .SetProperty(book => book.CurrentStock, updatedBook.CurrentStock)
                                                                                .SetProperty(book => book.BookBorrowCost, updatedBook.BookBorrowCost)
                                                                                .SetProperty(book => book.BookDescription, updatedBook.BookDescription)
                                                                                );
                    }
                    else
                    {
                        rowsAffected = await _context.Books.Where(book => book.isDeleted == false && book.Id == updatedBook.Id)
                                                                       .ExecuteUpdateAsync(item => item.SetProperty(book => book.UpdatedAt, DateTime.Now)
                                                                                                       .SetProperty(book => book.BookTitle, updatedBook.BookTitle)
                                                                                                       .SetProperty(book => book.Language, updatedBook.Language)
                                                                                                       .SetProperty(book => book.Edition, updatedBook.Edition)
                                                                                                       .SetProperty(book => book.Genre, updatedBook.Genre)
                                                                                                       .SetProperty(book => book.BookCost, updatedBook.BookCost)
                                                                                                       .SetProperty(book => book.NoOfPages, updatedBook.NoOfPages)
                                                                                                       .SetProperty(book => book.ActualStock, updatedBook.ActualStock)
                                                                                                       .SetProperty(book => book.PublishDate, updatedBook.PublishDate)
                                                                                                       .SetProperty(book => book.CurrentStock, updatedBook.CurrentStock)
                                                                                                       .SetProperty(book => book.BookBorrowCost, updatedBook.BookBorrowCost)
                                                                                                       .SetProperty(book => book.BookDescription, updatedBook.BookDescription)
                                                                                                       );
                    } 
                    if (rowsAffected == 0)
                    {
                        return "Book not found.";
                    }
                    else
                    {
                        List<AuthorBook> authorBooks = await _context.AuthorBooks.Where(x => x.BookId == existingBook.Id).ToListAsync();
                        if (authorBooks.Any())
                        {

                            _context.AuthorBooks.RemoveRange(authorBooks);
                            await _context.SaveChangesAsync();

                            foreach (string authorId in updatedBook.Authors_Ids)
                            {
                                Author? author = await _context.Authors.FirstOrDefaultAsync(a => a.Id == authorId);
                                if (author is not null)
                                {
                                    AuthorBook authorBook = new AuthorBook()
                                    {
                                        AuthorId = author.Id,
                                        BookId = existingBook.Id
                                    };
                                    await _context.AuthorBooks.AddAsync(authorBook);
                                    await _context.SaveChangesAsync();
                                }
                            }

                        }

                        List<PublisherBook> publisherBooks = await _context.PublisherBooks.Where(x => x.BookId == existingBook.Id).ToListAsync();
                        if (publisherBooks.Any())
                        {

                            _context.PublisherBooks.RemoveRange(publisherBooks);
                            await _context.SaveChangesAsync();

                            foreach (string publisherId in updatedBook.Publishers_Ids)
                            {
                                Publisher? publisher = await _context.Publishers.FirstOrDefaultAsync(p => p.Id == publisherId);
                                if (publisher is not null)
                                {
                                    PublisherBook publisherBook = new PublisherBook()
                                    {
                                        PublisherId = publisher.Id,
                                        BookId = existingBook.Id
                                    };
                                    await _context.PublisherBooks.AddAsync(publisherBook);
                                    await _context.SaveChangesAsync();
                                }
                            }
                        }

                        return "Book has been successfully updated.";
                    }
                }
                return "Unbookized User";
            }
            return "User Not Found";
        }

        public async Task<int> GetNumberOfBooksAsync()
        {
            return await _context.Books.Where(book => book.isDeleted == false).CountAsync();
        }

    }
}
