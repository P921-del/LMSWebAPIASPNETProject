using FCILibararyManagementSystemReactApp.Server.Dtos.Author;
using FCILibararyManagementSystemReactApp.Server.Models;

namespace FCILibararyManagementSystemReactApp.Server.Interfaces
{
	public interface IAuthorService
	{
		Task<string> CreateAuthorAsync(CreateAuthorDto createAuthorDto);

		Task<bool> CheckAuthorNameUniqueForCreate(string adminToken, string author_name);

        Task<bool> CheckAuthorNameUniqueForUpdate(string adminToken, string authorId, string author_name);

        Task<IEnumerable<GetAuthorDto>> GetAllAuthorsAsync();

		Task<IEnumerable<GetAuthorDto>> SearchOverAllAuthorsUsingAuthorNameAsync(string name);

		Task<Author?> GetAuthorDetailsByIdAsync(string id);

        Task<GetAuthorDto?> GetAuthorByIdAsync(string id);

        Task<string> DeleteAuthorAsync(string adminToken, string id);

		Task<string> EditAuthorAsync(UpdateAuthorDto updatedAuthor, string id);

		Task<int> GetNumberOfAuthorsAsync();

	}
}
