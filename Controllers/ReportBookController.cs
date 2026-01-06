using FCILibararyManagementSystemReactApp.Server.Constants;
using FCILibararyManagementSystemReactApp.Server.Dtos.BorrowBook;
using FCILibararyManagementSystemReactApp.Server.Dtos.ReportBook;
using FCILibararyManagementSystemReactApp.Server.Interfaces;
using FCILibararyManagementSystemReactApp.Server.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;

namespace FCILibararyManagementSystemReactApp.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportBookController : ControllerBase
    {

        private readonly IReportBookService _reportBookService;

        public ReportBookController(IReportBookService reportBookService)
        {
            _reportBookService = reportBookService;
        }


        [HttpPost]
        [Route("create")]
        public async Task<IActionResult> CreateBorrowBook([FromBody] CreateReportBookDto createReportBookDto)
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
            string result = await _reportBookService.CreateReportBookAsync(createReportBookDto);

            if(result == "Report has been successfully Added.")
                return Ok(new { Message = "Report created successfully" });

            return BadRequest(new { ErrorMessage = result });
        }

        [HttpGet]
        [Route("reports/{bookId}")]
        public async Task<ActionResult<IEnumerable<GetReportBookForStudentDto>>> GetAllReportsForStudent([FromRoute]string bookId, [FromQuery] string studentToken)
        {
            return Ok(await _reportBookService.GetAllReportBooksForStudentAsync(studentToken, bookId));
        }

        [HttpPatch]
        [Route("update/{id}")]
        public async Task<ActionResult> UpdateReport([FromRoute]string id, [FromQuery] string studentToken, [FromBody] JsonPatchDocument<UpdateReportBookForStudentDto> patchDoc)
        {

            if (patchDoc == null)
                return BadRequest();

            var ReportEntity = await _reportBookService.GetReportBookByIdAsync(id, studentToken);
            if (ReportEntity == null)
                return NotFound();

            patchDoc.ApplyTo(ReportEntity, ModelState);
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

            string updateMessage = await _reportBookService.EditReportBookAsync(ReportEntity, id);

            if (updateMessage == string.Empty)
                return BadRequest(new
                {
                    Message = StaticReportMessages.UPDATEREPORTFAILEDMESSAGE,
                    StatusCode = StatusCodes.Status409Conflict
                });

            else if (updateMessage.Equals(StaticReportMessages.UPDATEREPORTSUCCESSFULLMESSAGE))
                return Ok(new
                {
                    Message = StaticReportMessages.UPDATEREPORTSUCCESSFULLMESSAGE,
                    StatusCode = StatusCodes.Status204NoContent
                });

            return Ok(new
            {
                Message = StaticReportMessages.UPDATEREPORTSUCCESSFULLMESSAGE,
                StatusCode = StatusCodes.Status204NoContent
            });

        }

        [HttpDelete]
        [Route("delete/{id}")]
        public async Task<ActionResult> DeleteBorrowBook([FromQuery] string studentToken, [FromRoute] string id)
        {

            string deletionMessage = await _reportBookService.DeleteReportBookForStudentAsync(studentToken, id);

            if (deletionMessage == string.Empty)
                return BadRequest(new
                {
                    Message = StaticReportMessages.DELETEREPORTFAILEDMESSAGE,
                    StatusCode = StatusCodes.Status409Conflict
                });

            else if (deletionMessage.Equals(StaticReportMessages.DELETEREPORTSUCCESSFULLMESSAGE))
                return Ok(new
                {
                    Message = StaticReportMessages.DELETEREPORTSUCCESSFULLMESSAGE,
                    StatusCode = StatusCodes.Status204NoContent
                });

            return Ok(new
            {
                Message = StaticReportMessages.DELETEREPORTSUCCESSFULLMESSAGE,
                StatusCode = StatusCodes.Status204NoContent
            });
        }

    }
}
