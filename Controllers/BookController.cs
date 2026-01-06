using FCILibararyManagementSystemReactApp.Server.Dtos.Book;
using FCILibararyManagementSystemReactApp.Server.Interfaces;
using FCILibararyManagementSystemReactApp.Server.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FCILibararyManagementSystemReactApp.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {

        private readonly IBookService _bookService;

        public BookController(IBookService bookService)
        {
            _bookService = bookService;
        }


        [HttpPost]
        [Route("create")]
        public async Task<IActionResult> CreateBook([FromForm] CreateBookDto createBookDto)
        {

            // Check model validation
            if (!ModelState.IsValid)
            {
                var errors = ModelState
                    .Where(ms => ms.Value.Errors.Count > 0)
                    .Select(ms => new {
                        Field = ms.Key,
                        Errors = ms.Value.Errors.Select(e => e.ErrorMessage).ToArray()
                    });

                return BadRequest(new { Message = "Validation failed!.", Errors = errors });
            }

            // Insert into database
            await _bookService.CreateBookAsync(createBookDto);

            return Ok(new { Message = "Book created successfully" });
        }

        [HttpGet]
        [Route("CheckBookTitleUniqueForCreate")]
        public async Task<ActionResult<bool>> CheckBookTitleUniqueForCreate([FromQuery] string adminToken, [FromQuery] string title)
        {
            if (await _bookService.CheckBookTitleUniqueForCreate(adminToken, title))
                return Ok(true);
            return BadRequest(false);
        }

        [HttpGet]
        [Route("CheckBookTitleUniqueForUpdate/{bookId}")]
        public async Task<ActionResult<bool>> CheckBookTitleUniqueForUpdate([FromRoute] string bookId, [FromQuery] string adminToken, [FromQuery] string title)
        {
            return Ok(await _bookService.CheckBookTitleUniqueForUpdate(adminToken, bookId, title));
        }

        [HttpGet]
        [Route("books")]
        public async Task<ActionResult<IEnumerable<GetBookForAdminDto>>> GetAllForAdmin([FromQuery] string adminToken)
        {
            return Ok(await _bookService.GetAllBooksForAdminAsync(adminToken));
        }

        [HttpGet]
        [Route("public/books")]
        public async Task<ActionResult<IEnumerable<GetBookForPublicDto>>> GetAllForpublic()
        {
            return Ok(await _bookService.GetAllBooksForPublicAsync());
        }


        // Route -> Getting the count of all books
        [HttpGet]
        [Route("books/count")]
        public async Task<ActionResult<int>> GetBooksCount()
        {
            return Ok(await _bookService.GetNumberOfBooksAsync());
        }

        [HttpGet]
        [Route("books/admin/title")]
        public async Task<ActionResult<IEnumerable<GetBookForAdminDto>>> SearchOverAllBooksForAdminUsingNameAsync([FromQuery] string adminToken, [FromQuery] string title)
        {
            return Ok(await _bookService.SearchOverAllBooksForAdminUsingBookTitleAsync(adminToken, title) );
        }


        [HttpGet]
        [Route("public/books/title")]
        public async Task<ActionResult<IEnumerable<GetBookForPublicDto>>> SearchOverAllBooksForPublicUsingNameAsync([FromQuery] string title)
        {
            return Ok(await _bookService.SearchOverAllBooksForPublicUsingBookTitleAsync(title));
        }

        [HttpGet]
        [Route("books/{id}")]
        public async Task<ActionResult<GetBookForAdminDto>?> GetBookDetailsByIdAsync([FromQuery] string adminToken, [FromRoute] string id)
        {
            return Ok(await _bookService.GetBookForAdminByIdAsync(adminToken, id));
        }

        [HttpGet]
        [Route("public/books/{id}")]
        public async Task<ActionResult<GetBookForPublicTwoDto>?> GetBookForPublicByIdAsync([FromRoute] string id)
        {
            return Ok(await _bookService.GetBookForPublicByIdAsync(id));
        }

        [HttpPut]
        [Route("delete/{id}")]
        public async Task<ActionResult> DeleteBook([FromQuery] string adminToken, [FromRoute] string id)
        {

            string deletionMessage = await _bookService.DeleteBookAsync(adminToken, id);

            if (deletionMessage == string.Empty)
                return BadRequest(new
                {
                    Message = "Unable to delete the book. You may try again after refreshing the page.",
                    StatusCode = StatusCodes.Status409Conflict
                });

            else if (deletionMessage.Equals("Book has been successfully deleted."))
                return Ok(new
                {
                    Message = "Book has been successfully deleted.",
                    StatusCode = StatusCodes.Status204NoContent
                });

            return Ok(new
            {
                Message = "Book has been successfully deleted.",
                StatusCode = StatusCodes.Status204NoContent
            });
        }

        [HttpPut]
        [Route("update")]
        public async Task<ActionResult> UpdateBook([FromForm] UpdateBookDto updatedBook)
        {

            string updateMessage = await _bookService.EditBookAsync(updatedBook);

            if (updateMessage == string.Empty)
                return BadRequest(new
                {
                    Message = "Unable to update the book. You may try again after refreshing the page.",
                    StatusCode = StatusCodes.Status409Conflict
                });

            else if (updateMessage.Equals("Book has been successfully updated."))
                return Ok(new
                {
                    Message = "Book has been successfully updated.",
                    StatusCode = StatusCodes.Status204NoContent
                });

            return Ok(new
            {
                Message = "Book has been successfully updated.",
                StatusCode = StatusCodes.Status204NoContent
            });

        }

    }
}
