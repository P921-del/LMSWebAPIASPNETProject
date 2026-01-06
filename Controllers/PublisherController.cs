using FCILibararyManagementSystemReactApp.Server.Dtos.Publisher;
using FCILibararyManagementSystemReactApp.Server.Interfaces;
using FCILibararyManagementSystemReactApp.Server.Models;
using Microsoft.AspNetCore.Mvc;

namespace FCILibararyManagementSystemReactApp.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PublisherController : ControllerBase
    {
        private readonly IPublisherService _publisherService;

        public PublisherController(IPublisherService publisherService)
        {
            _publisherService = publisherService;
        }


        [HttpPost]
        [Route("create")]
        public async Task<IActionResult> CreatePublisher([FromBody] CreatePublisherDto createPublisherDto)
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
            await _publisherService.CreatePublisherAsync(createPublisherDto);

            return Ok(new { Message = "Publisher created successfully" });
        }

        [HttpGet]
        [Route("CheckPublisherNameUniqueForCreate")]
        public async Task<ActionResult<bool>> CheckPublisherNameUniqueForCreate([FromQuery] string adminToken, [FromQuery] string publisher_name)
        {
            if (await _publisherService.CheckPublisherNameUniqueForCreate(adminToken, publisher_name) )
                return Ok(true);
            return BadRequest(false);
        }

        [HttpGet]
        [Route("CheckPublisherNameUniqueForUpdate")]
        public async Task<ActionResult<bool>> CheckPublisherNameUniqueForUpdate([FromRoute] string publilsherId, [FromQuery] string adminToken, [FromQuery] string publisher_name)
        {
            if(await _publisherService.CheckPublisherNameUniqueForUpdate(adminToken, publilsherId, publisher_name))
                return Ok(true);
            return BadRequest(false);
        }


        [HttpGet]
        [Route("publishers")]
        public async Task<ActionResult<IEnumerable<GetPublisherDto>>> GetAll()
        {
            return Ok(await _publisherService.GetAllPublishersAsync());
        }

        // Route -> Getting the count of all publishers
        [HttpGet]
        [Route("publishers/count")]
        public async Task<ActionResult<int>> GetPublishersCount()
        {
            return Ok(await _publisherService.GetNumberOfPublishersAsync());
        }

        [HttpGet]
        [Route("publishers/name/{Name}")]
        public async Task<ActionResult<IEnumerable<GetPublisherDto>>> SearchOverAllPublishersUsingNameAsync(string name)
        {
            return Ok(await _publisherService.SearchOverAllPublishersUsingPublisherNameAsync(name));
        }

        [HttpGet]
        [Route("publishers/{id}")]
        public async Task<ActionResult<GetPublisherDto>?> GetPublisherDetailsByIdAsync(string id)
        {
            return Ok(await _publisherService.GetPublisherByIdAsync(id));
        }

        [HttpPut]
        [Route("delete/{id}")]
        public async Task<ActionResult> DeletePublisher(string adminToken, string id)
        {

            string deletionMessage = await _publisherService.DeletePublisherAsync(adminToken, id);

            if (deletionMessage == string.Empty)
                return BadRequest(new
                {
                    Message = "Unable to delete the publisher. You may try again after refreshing the page.",
                    StatusCode = StatusCodes.Status409Conflict
                });

            else if (deletionMessage.Equals("Publisher has been successfully deleted."))
                return Ok(new
                {
                    Message = "Publisher has been successfully deleted.",
                    StatusCode = StatusCodes.Status204NoContent
                });

            return Ok(new
            {
                Message = "Publisher has been successfully deleted.",
                StatusCode = StatusCodes.Status204NoContent
            });
        }

        [HttpPut]
        [Route("update/{id}")]
        public async Task<ActionResult> UpdatePublisher(UpdatePublisherDto updatedPublisher, string id)
        {

            string updateMessage = await _publisherService.EditPublisherAsync(updatedPublisher, id);

            if (updateMessage == string.Empty)
                return BadRequest(new
                {
                    Message = "Unable to update the publisher. You may try again after refreshing the page.",
                    StatusCode = StatusCodes.Status409Conflict
                });

            else if (updateMessage.Equals("Publisher has been successfully updated."))
                return Ok(new
                {
                    Message = "Publisher has been successfully updated.",
                    StatusCode = StatusCodes.Status204NoContent
                });

            return Ok(new
            {
                Message = "Publisher has been successfully updated.",
                StatusCode = StatusCodes.Status204NoContent
            });

        }

    }
}
