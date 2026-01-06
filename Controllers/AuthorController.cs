using FCILibararyManagementSystemReactApp.Server.Dtos.Author;
using FCILibararyManagementSystemReactApp.Server.Interfaces;
using FCILibararyManagementSystemReactApp.Server.Models;
using Microsoft.AspNetCore.Mvc;

namespace FCILibararyManagementSystemReactApp.Server.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class AuthorController : ControllerBase
	{

		private readonly IAuthorService _authorService;

		public AuthorController(IAuthorService authorService)
		{
			_authorService = authorService;
		}

		[HttpPost]
		[Route("create")]
		public async Task<IActionResult> CreateAuthor([FromBody] CreateAuthorDto author)
		{

			// Check model validation
			if(!ModelState.IsValid)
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
			await _authorService.CreateAuthorAsync(author);

			return Ok(new {Message = "Author created successfully"});
		}

        [HttpGet]
        [Route("CheckAuthorNameUniqueForCreate")]
        public async Task<ActionResult<bool>> CheckAuthorNameUniqueForCreate([FromQuery]string adminToken, [FromQuery]string author_name)
        {
			if(await _authorService.CheckAuthorNameUniqueForCreate(adminToken, author_name))
				return Ok(true);
			return BadRequest(false);
        }

        [HttpGet]
        [Route("CheckAuthorNameUniqueForUpdate")]
        public async Task<ActionResult<bool>> CheckAuthorNameUniqueForUpdate([FromRoute]string authorId, [FromQuery] string adminToken, [FromQuery] string author_name)
        {
            return Ok(await _authorService.CheckAuthorNameUniqueForUpdate(adminToken, authorId, author_name));
        }


        [HttpGet]
		[Route("authors")]
		public async Task<ActionResult<IEnumerable<GetAuthorDto>>> GetAll()
		{
			return Ok(await _authorService.GetAllAuthorsAsync());
		}

		// Route -> Getting the count of all authors
		[HttpGet]
		[Route("authors/count")]
		public async Task<ActionResult<int>> GetAuthorsCount()
		{
			return Ok(await _authorService.GetNumberOfAuthorsAsync());
		}

		[HttpGet]
		[Route("authors/name/{Name}")]
		public async Task<ActionResult<IEnumerable<GetAuthorDto>>> SearchOverAllAuthorsUsingNameAsync(string name)
		{
			return Ok(await _authorService.SearchOverAllAuthorsUsingAuthorNameAsync(name));
		}

		[HttpGet]
		[Route("authors/{id}")]
		public async Task<ActionResult<GetAuthorDto>?> GetAuthorDetailsByIdAsync(string id)
		{
			return Ok(await _authorService.GetAuthorByIdAsync(id));
		}

		[HttpPut]
		[Route("delete/{id}")]
		public async Task<ActionResult> DeleteAuthor([FromQuery] string adminToken, [FromRoute] string id)
		{
			
			string deletionMessage = await _authorService.DeleteAuthorAsync(adminToken, id);

			if (deletionMessage == string.Empty)
				return BadRequest(new
				{
					Message = "Unable to delete the author. You may try again after refreshing the page.",
					StatusCode = StatusCodes.Status409Conflict
				});

			else if(deletionMessage.Equals("Author has been successfully deleted."))
				return Ok(new
				{
					Message = "Author has been successfully deleted.",
					StatusCode = StatusCodes.Status204NoContent
				});

			return Ok(new
			{
				Message = "Author has been successfully deleted.",
				StatusCode = StatusCodes.Status204NoContent
			});

		}

		[HttpPut]
		[Route("update/{id}")] 
        public async Task<ActionResult> UpdateAuthor(UpdateAuthorDto updatedAuthor, string id)
		{

			string updateMessage = await _authorService.EditAuthorAsync(updatedAuthor, id);

			if (updateMessage == string.Empty)
				return BadRequest(new
				{
					Message = "Unable to update the author. You may try again after refreshing the page.",
					StatusCode = StatusCodes.Status409Conflict
				});

			else if (updateMessage.Equals("Author has been successfully updated."))
				return Ok(new
				{
					Message = "Author has been successfully updated.",
					StatusCode = StatusCodes.Status204NoContent
				});

			return Ok(new
			{
				Message = "Author has been successfully updated.",
				StatusCode = StatusCodes.Status204NoContent
			});

		}
	}
}
