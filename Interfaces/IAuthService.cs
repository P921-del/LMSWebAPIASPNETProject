using FCILibararyManagementSystemReactApp.Server.Dtos.Auth;
using FCILibararyManagementSystemReactApp.Server.Dtos.Cart;
using FCILibararyManagementSystemReactApp.Server.Dtos.General;

namespace FCILibararyManagementSystemReactApp.Server.interfaces
{
	public interface IAuthService
	{
		Task<GeneralServiceResponseDto> SeedRolesAsync();

		Task<bool> CheckUserNameUniqueForAddUserPageAsync(string username);

		Task<bool> CheckUserNameUniqueForUpdateUserPageAsync(string adminToken, string username, string id);

		Task<GeneralServiceResponseDto> RegisterAsync(RegisterDto registerDto);

		Task<LoginServiceResponseDto?> LoginAsync(LoginDto loginDto);

		Task<GeneralServiceResponseDto> UpdateRoleAsync(UpdateRoleDto updateRoleDto);//(ClaimsPrincipal User, UpdateRoleDto updateRoleDto);

		Task<UserInfoResultDto?> MeAsync(string Token);

		Task<IEnumerable<UserInfoResultDto>> GetAllUsersAsync(string adminToken);

		Task<List<GetUserDto>> GetAll_UsersAsync(string adminToken);

		Task<IEnumerable<GetUserDto>> SearchOverAllUsersUsingEmailAsync(string adminToken, string email);

		Task<GetUserDto?> GetUserDetailsByIdAsync(string id);

		Task<IEnumerable<string?>> GetAllUserEmailsAsync(string adminToken);

		Task<string> DeleteUserAsync(string adminToken, string id);

		Task<string> EditUserByChangingEmailOnlyAsync(string adminToken, string newEmail, string id);

		Task<string> EditUserAsync(EditUserDto updatedUser);

		Task<string> IsThisUserDeleted(string id);

		Task<int?> GetNumberOfUsersAsync(string adminToken);
		Task<string> CreateOrderAsync(CartDto[] cartDtos, string customarToken);
	}
}
