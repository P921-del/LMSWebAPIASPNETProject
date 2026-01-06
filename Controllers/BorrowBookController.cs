using FCILibararyManagementSystemReactApp.Server.Dtos.BorrowBook;
using FCILibararyManagementSystemReactApp.Server.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FCILibararyManagementSystemReactApp.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BorrowBookController : ControllerBase
    {
        private readonly IBorrowBookService _borrowBookService;

        public BorrowBookController(IBorrowBookService borrowBookService)
        {
            _borrowBookService = borrowBookService;
        }


        [HttpPost]
        [Route("create")]
        public async Task<IActionResult> CreateBorrowBook([FromForm] CreateBorrowBookDto createBorrowBookDto)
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
            await _borrowBookService.CreateBorrowBookAsync(createBorrowBookDto);

            return Ok(new { Message = "BorrowBook created successfully" });
        }

        [HttpGet]
        [Route("borrows")]
        public async Task<ActionResult<IEnumerable<GetBorrowBookForAdminDto>>> GetAllForAdmin([FromQuery] string adminToken)
        {
            return Ok(await _borrowBookService.GetAllBorrowBooksForAdminAsync(adminToken));
        }

        // Route -> Getting the count of all books
        [HttpGet]
        [Route("borrows/count")]
        public async Task<ActionResult<int>> GetBorrowBooksCount()
        {
            return Ok(await _borrowBookService.GetNumberOfBorrowBooksAsync());
        }

        [HttpGet]
        [Route("borrows/admin")]
        public async Task<ActionResult<IEnumerable<GetBorrowBookForAdminDto>>> SearchOverAllBorrowBooksForAdminUsingNameAsync([FromQuery] string adminToken, [FromQuery] string title)
        {
            return Ok(await _borrowBookService.SearchOverAllBorrowBooksForAdminUsingBookTitleAsync(adminToken, title));
        }

        [HttpGet]
        [Route("borrows/{id}")]
        public async Task<ActionResult<GetBorrowBookForShowDataInUpdatePageForAdminDto>?> GetBookDetailsByIdAsync([FromQuery] string adminToken, [FromRoute] string id)
        {
            return Ok(await _borrowBookService.GetBorrowBookForAdminByIdAsync(adminToken, id));
        }

        [HttpPut]
        [Route("delete/{id}")]
        public async Task<ActionResult> DeleteBorrowBook([FromQuery] string adminToken, [FromRoute] string id)
        {

            string deletionMessage = await _borrowBookService.DeleteBorrowBookAsync(adminToken, id);

            if (deletionMessage == string.Empty)
                return BadRequest(new
                {
                    Message = "Unable to delete the borrowBook. You may try again after refreshing the page.",
                    StatusCode = StatusCodes.Status409Conflict
                });

            else if (deletionMessage.Equals("BorrowBook has been successfully deleted."))
                return Ok(new
                {
                    Message = "BorrowBook has been successfully deleted.",
                    StatusCode = StatusCodes.Status204NoContent
                });

            return Ok(new
            {
                Message = "BorrowBook has been successfully deleted.",
                StatusCode = StatusCodes.Status204NoContent
            });
        }

        [HttpPut]
        [Route("update")]
        public async Task<ActionResult> UpdateBorrowBook([FromForm] UpdateBorrowBookDto updatedBorrowBook)
        {

            string updateMessage = await _borrowBookService.EditBorrowBookAsync(updatedBorrowBook);

            if (updateMessage == string.Empty)
                return BadRequest(new
                {
                    Message = "Unable to update the borrowBook. You may try again after refreshing the page.",
                    StatusCode = StatusCodes.Status409Conflict
                });

            else if (updateMessage.Equals("BorrowBook has been successfully updated."))
                return Ok(new
                {
                    Message = "BorrowBook has been successfully updated.",
                    StatusCode = StatusCodes.Status204NoContent
                });

            return Ok(new
            {
                Message = "BorrowBook has been successfully updated.",
                StatusCode = StatusCodes.Status204NoContent
            });

        }
   
    }
}
