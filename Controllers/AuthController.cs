using FCILibararyManagementSystemReactApp.Server.Constants;
using FCILibararyManagementSystemReactApp.Server.Dtos.Auth;
using FCILibararyManagementSystemReactApp.Server.Dtos.General;
using FCILibararyManagementSystemReactApp.Server.interfaces;
using FCILibararyManagementSystemReactApp.Server.Models;
using FCILibararyManagementSystemReactApp.Server.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;

namespace FCILibararyManagementSystemReactApp.Server.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class AuthController : ControllerBase
	{
		private readonly IAuthService _authService;

		public AuthController(IAuthService authService)
		{
			_authService = authService;
		}

		// Route -> Seed Roles to DB
		[HttpPost]
		[Route("seed-roles")]
		public async Task<IActionResult> SeedRoles()
		{
			var seedResult = await _authService.SeedRolesAsync();
			return StatusCode(seedResult.StatusCode, seedResult.Message);
		}

		// Route -> IsUserNameUniqueForAdd
		[HttpGet]
		[Route("IsUserNameUniqueForAdd/{username}")]
		public async Task<IActionResult> CheckUserNameUniqueForAddUserPageAsync(string username)
		{
			bool checkUserNameUniqueResult = await _authService.CheckUserNameUniqueForAddUserPageAsync(username);

			if (checkUserNameUniqueResult)
				return Ok(true);
			return Ok(false);
		}

		// Route -> IsUserNameUniqueForUpdate
		[HttpGet]
		[Route("IsUserNameUniqueForUpdate")]
		public async Task<IActionResult> CheckUserNameUniqueForUpdateUserPageAsync([FromQuery] string adminToken, [FromQuery(Name = "userName")] string username,
			[FromQuery(Name = "id")] string id)
		{
			bool checkUserNameUniqueResult = await _authService.CheckUserNameUniqueForUpdateUserPageAsync(adminToken, username, id);

			if (checkUserNameUniqueResult)
				return Ok(true);
			return Ok(false);
		}

		// Route -> Register
		[HttpPost]
		[Route("register")]
		public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
		{
			var registerResult = await _authService.RegisterAsync(registerDto);
			return StatusCode(registerResult.StatusCode, registerResult.Message);
		}

		// Route -> Login
		[HttpPost]
		[Route("login")]
		public async Task<ActionResult<LoginServiceResponseDto>> Login(LoginDto loginDto)
		{
			var loginResult = await _authService.LoginAsync(loginDto);

			if(loginResult is null)
			{
				return Unauthorized("Your credentials are invalid, Please contact to an Owner");
			}
			
			return Ok(loginResult);
		}

		// Route -> Update User Role
		// An Owner can change just Admin to Owner
		[HttpPost]
		[Route("update-role")]
		//[Authorize(Roles = StaticUserRole.OWNER)]
		public async Task<ActionResult<GeneralServiceResponseDto>> UpdateRole([FromBody] UpdateRoleDto updateRoleDto)
		{
			var updateRoleResult = await _authService.UpdateRoleAsync(updateRoleDto);//(User, updateRoleDto)

			if (updateRoleResult.IsSucceed)
				return Ok(updateRoleResult.Message);

			return StatusCode(updateRoleResult.StatusCode, updateRoleResult.Message);
		}

		// Route -> Getting data of a user from it's JWT Token
		[HttpPost]
		[Route("me/{token}")]
		//[Authorize]
		public async Task<ActionResult<UserInfoResultDto>> Me(string token)
		{
			try
			{
				var meResult = await _authService.MeAsync(token);

				if (meResult is null)
				{
					return Unauthorized("Token is invalid or has expired. Please login again.");
				}

				return Ok(meResult);
			}
			catch (Exception)
			{
				return Unauthorized("Token is invalid or has expired. Please login again.");

			}
		}

		// Route -> Getting data of all user with details
		[HttpGet]
		[Route("users")]
		public async Task<ActionResult<IEnumerable<UserInfoResultDto>>> GetAllUsers(string adminToken)
		{
			return Ok(await _authService.GetAllUsersAsync(adminToken));
		}

		// Route -> Getting the count of all users
		[HttpGet]
		[Route("users/count")]
		public async Task<ActionResult<int>> GetUsersCount(string adminToken)
		{
			return Ok(await _authService.GetNumberOfUsersAsync(adminToken) );
		}

		// Route -> Getting data of all user with details
		[HttpGet]
		[Route("_users")]
		public async Task<ActionResult<List<GetUserDto>>> GetAll_UsersAsync(string adminToken)
		{
			return Ok(await _authService.GetAll_UsersAsync(adminToken));
		}

		// Route -> Searching over all users using UserName
		[HttpGet]
		[Route("users/{userName}")]
		public async Task<ActionResult<IEnumerable<GetUserDto>>> SearchOverAllUsersUsingUsernameAsync(string adminToken, string username)
		{
			if(string.IsNullOrEmpty(username))
				return Ok(await _authService.GetAllUsersAsync(adminToken) );
			else
				return Ok(await _authService.SearchOverAllUsersUsingEmailAsync(adminToken, username) );
		}

		// Route -> Getting user by Id
		[HttpGet]
		[Route("users/details/{id}")]
		public async Task<ActionResult<GetUserDto?>> GetUserDetailsByID(string id)
		{
			var user = await _authService.GetUserDetailsByIdAsync(id);

			if (user is null)
			{
				return NotFound("User Not Found");
			}

			return Ok(user);
		}

		// Route -> Getting all usernames
		[HttpGet]
		[Route("usernames")]
		public async Task<ActionResult<IEnumerable<string>?>> GetAllUserNames(string adminToken)
		{
			return Ok(await _authService.GetAllUserEmailsAsync(adminToken));
		}

		[HttpPut]
		[Route("user/delete/{id}")]
		public async Task<ActionResult> DeleteUser(string adminToken, string id)
		{

			string deletionMessage = await _authService.DeleteUserAsync(adminToken, id);

			if (deletionMessage == string.Empty)
				return BadRequest(new
				{
					Message = "Unable to delete the user. You may try again after refreshing the page.",
					StatusCode = StatusCodes.Status409Conflict
				});

			else if (deletionMessage.Equals("User has been successfully deleted."))
				return Ok(new
				{
					Message = "User has been successfully deleted.",
					StatusCode = StatusCodes.Status204NoContent
				});

			return Ok(new
			{
				Message = "User has been successfully deleted.",
				StatusCode = StatusCodes.Status204NoContent
			});

		}

		[HttpPut]
		[Route("user/change-username/{id}")]
		public async Task<ActionResult> UpdateUserByChangingUsernameOnlyAsync([FromQuery] string adminToken, [FromQuery(Name = "userName")] string newUsername, string id)
		{

			string updateMessage = await _authService.EditUserByChangingEmailOnlyAsync(adminToken, newUsername, id);

			if (updateMessage == string.Empty)
				return BadRequest(new
				{
					Message = "Unable to update the user. You may try again after refreshing the page.",
					StatusCode = StatusCodes.Status409Conflict
				});

			else if (updateMessage.Equals("User has been successfully updated."))
				return Ok(new
				{
					Message = "User has been successfully updated.",
					StatusCode = StatusCodes.Status204NoContent
				});

			return Ok(new
			{
				Message = "User has been successfully updated.",
				StatusCode = StatusCodes.Status204NoContent
			});

		}

		[HttpPut]
		[Route("user/update/{id}")]
		public async Task<ActionResult> UpdateUserAsync(EditUserDto updateUser)
		{

			string updateMessage = await _authService.EditUserAsync(updateUser);

			if (updateMessage == string.Empty)
				return BadRequest(new
				{
					Message = "Unable to update the user. You may try again after refreshing the page.",
					StatusCode = StatusCodes.Status409Conflict
				});

			else if (updateMessage.Equals("User has been successfully updated."))
				return Ok(new
				{
					Message = "User has been successfully updated.",
					StatusCode = StatusCodes.Status204NoContent
				});

			return Ok(new
			{
				Message = "User has been successfully updated.",
				StatusCode = StatusCodes.Status204NoContent
			});

		}

		[HttpGet]
		[Route("user/is-this-deleted/{id}")]
		public async Task<ActionResult> IsThisUserDeleted(string id)
		{

			string deletionMessage = await _authService.IsThisUserDeleted(id);

			if (deletionMessage == string.Empty)
				return BadRequest(new
				{
					Message = "Unable to find know this user deleted or not. You may try again after refreshing the page.",
					StatusCode = StatusCodes.Status409Conflict
				});

			else if (deletionMessage.Equals("User has been successfully deleted."))
				return Ok(new
				{
					Message = "User has been successfully deleted.",
					StatusCode = StatusCodes.Status204NoContent
				});

			return Ok(new
			{
				Message = "User has been successfully deleted.",
				StatusCode = StatusCodes.Status204NoContent
			});

		}

	}
}
