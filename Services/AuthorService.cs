using FCILibararyManagementSystemReactApp.Server.Constants;
using FCILibararyManagementSystemReactApp.Server.DbContext;
using FCILibararyManagementSystemReactApp.Server.Dtos.Auth;
using FCILibararyManagementSystemReactApp.Server.Dtos.Author;
using FCILibararyManagementSystemReactApp.Server.interfaces;
using FCILibararyManagementSystemReactApp.Server.Interfaces;
using FCILibararyManagementSystemReactApp.Server.Models;
using Microsoft.EntityFrameworkCore;

namespace FCILibararyManagementSystemReactApp.Server.Services
{
	public class AuthorService : IAuthorService
	{

		private readonly ApplicationDbContext _context;

		private readonly IAuthService _authService;

        public AuthorService(ApplicationDbContext context, IAuthService authService)
		{
			_context = context;
			_authService = authService;
		}


        public async Task<string> CreateAuthorAsync(CreateAuthorDto createAuthorDto)
		{

   
            UserInfoResultDto? userInfoResultDto = await _authService.MeAsync(createAuthorDto.adminToken);
			if (userInfoResultDto is not null)
			{
				if (userInfoResultDto.roles.Any(role => role.Equals(StaticUserRole.ADMIN)))
				{
					Author author = new Author()
					{
						AuthorName = createAuthorDto.Name
					};

                    await _context.Authors.AddAsync(author);
                    await _context.SaveChangesAsync();
                    return "Author has been successfully Added.";

                }
                return "Unauthorized User";
            }
            return "User Not Found";

        }

		public async Task<bool> CheckAuthorNameUniqueForCreate(string adminToken, string author_name)
		{
            UserInfoResultDto? userInfoResultDto = await _authService.MeAsync(adminToken);
			if (userInfoResultDto is not null)
			{
				if (userInfoResultDto.roles.Any(role => role.Equals(StaticUserRole.ADMIN)))
				{
					var author = await _context.Authors.Where(author => author.isDeleted == false)
											   .FirstOrDefaultAsync(author => author.AuthorName.Equals(author_name));
					if (author == null)
						return true;
					return false;
				}
				return false;
			}
			return false;
		}
        public async Task<bool> CheckAuthorNameUniqueForUpdate(string adminToken, string authorId, string author_name)
		{
            UserInfoResultDto? userInfoResultDto = await _authService.MeAsync(adminToken);
            if (userInfoResultDto is not null)
            {
                if (userInfoResultDto.roles.Any(role => role.Equals(StaticUserRole.ADMIN)))
                {
                    var author = await _context.Authors.Where(author => author.isDeleted == false && author.Id != authorId)
                                               .FirstOrDefaultAsync(author => author.AuthorName.Equals(author_name));
                    if (author == null)
                        return true;
                    return false;
                }
                return false;
            }
            return false;
        }
        public async Task<IEnumerable<GetAuthorDto>> GetAllAuthorsAsync()
		{

			return await _context.Authors.OrderBy(author => EF.Functions.Random() ) // SQLite-friendly random ordering
				.Where(author => author.isDeleted == false)
				.Select(author => new GetAuthorDto()
				{
					Id = author.Id,
					Name = author.AuthorName
				})
				.ToListAsync();
		}


		public async Task<IEnumerable<GetAuthorDto>> SearchOverAllAuthorsUsingAuthorNameAsync(string name)
		{

			return await _context.Authors.OrderBy(x => EF.Functions.Random() )
				.Where(author => author.AuthorName == name.Trim() && author.isDeleted == false)
				.Select(author => new GetAuthorDto()
				{
					Id = author.Id,
					Name = author.AuthorName
				})
				.ToListAsync();
		}

		public async Task<Author?> GetAuthorDetailsByIdAsync(string id)
		{

			Author? author = await _context.Authors.FirstOrDefaultAsync(author => author.Id == id);

			if ( author is null)
				return null;

			return author;
		}

        public async Task<GetAuthorDto?> GetAuthorByIdAsync(string id)
        {

            Author? author = await _context.Authors.FirstOrDefaultAsync(author => author.Id == id);

            if (author is null)
                return null;

            return new GetAuthorDto
			{
				Id = author.Id,
				Name = author.AuthorName
			};
        }


        public async Task<string> DeleteAuthorAsync(string adminToken, string id)
		{
            UserInfoResultDto? userInfoResultDto = await _authService.MeAsync(adminToken);
			if (userInfoResultDto is not null)
			{
				if (userInfoResultDto.roles.Any(role => role.Equals(StaticUserRole.ADMIN)))
				{
                   int rowsAffected = await _context.Authors.Where(author => author.Id == id && author.isDeleted == false)
						.ExecuteUpdateAsync(aurthor => aurthor.SetProperty(author => author.isDeleted, true) );

					if(rowsAffected == 0)
					{
						return "Author not found.";
					}

					return "Author has been successfully deleted.";
				}
                return "Unauthorized User";
            }
            return "User Not Found";
        }

		public async Task<string> EditAuthorAsync(UpdateAuthorDto updatedAuthor, string id)
		{

            UserInfoResultDto? userInfoResultDto = await _authService.MeAsync(updatedAuthor.adminToken);
            if (userInfoResultDto is not null)
            {
                if (userInfoResultDto.roles.Any(role => role.Equals(StaticUserRole.ADMIN)))
                {
                    Author? existingAuthor = await GetAuthorDetailsByIdAsync(id);
					if (existingAuthor is null)
						return string.Empty;

					existingAuthor.UpdatedAt = DateTime.Now;
					existingAuthor.AuthorName = updatedAuthor.newName;
	
					_context.Authors.Update(existingAuthor);
					await _context.SaveChangesAsync();

					return "Author has been successfully updated.";
                }
                return "Unauthorized User";
            }
            return "User Not Found";
        }

		public async Task<int> GetNumberOfAuthorsAsync()
		{
			return await _context.Authors.Where(author => author.isDeleted == false).CountAsync();
		}

    }
}
