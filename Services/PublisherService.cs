using FCILibararyManagementSystemReactApp.Server.Constants;
using FCILibararyManagementSystemReactApp.Server.DbContext;
using FCILibararyManagementSystemReactApp.Server.Dtos.Auth;
using FCILibararyManagementSystemReactApp.Server.Dtos.Publisher;
using FCILibararyManagementSystemReactApp.Server.interfaces;
using FCILibararyManagementSystemReactApp.Server.Interfaces;
using FCILibararyManagementSystemReactApp.Server.Models;
using Microsoft.EntityFrameworkCore;

namespace FCILibararyManagementSystemReactApp.Server.Services
{
    public class PublisherService : IPublisherService
    {
        private readonly ApplicationDbContext _context;

        private readonly IAuthService _authService;

        public PublisherService(ApplicationDbContext context, IAuthService authService)
        {
            _context = context;
            _authService = authService;
        }


        public async Task<string> CreatePublisherAsync(CreatePublisherDto createPublisherDto)
        {


            UserInfoResultDto? userInfoResultDto = await _authService.MeAsync(createPublisherDto.adminToken);
            if (userInfoResultDto is not null)
            {
                if (userInfoResultDto.roles.Any(role => role.Equals(StaticUserRole.ADMIN)))
                {
                    Publisher publisher = new Publisher()
                    {
                        PublisherName = createPublisherDto.Name
                    };

                    await _context.Publishers.AddAsync(publisher);
                    await _context.SaveChangesAsync();
                }
                return "Unauthorized User";
            }
            return "User Not Found";

        }

        public async Task<bool> CheckPublisherNameUniqueForCreate(string adminToken, string publisher_name)
        {
            UserInfoResultDto? userInfoResultDto = await _authService.MeAsync(adminToken);
            if (userInfoResultDto is not null)
            {
                if (userInfoResultDto.roles.Any(role => role.Equals(StaticUserRole.ADMIN)))
                {
                    var publisher = await _context.Publishers.Where(publisher => publisher.isDeleted == false)
                                               .FirstOrDefaultAsync(publisher => publisher.PublisherName.Equals(publisher_name));
                    if (publisher == null)
                        return true;
                    return false;
                }
                return false;
            }
            return false;
        }
        public async Task<bool> CheckPublisherNameUniqueForUpdate(string adminToken, string publisherId, string publisher_name)
        {
            UserInfoResultDto? userInfoResultDto = await _authService.MeAsync(adminToken);
            if (userInfoResultDto is not null)
            {
                if (userInfoResultDto.roles.Any(role => role.Equals(StaticUserRole.ADMIN)))
                {
                    var publisher = await _context.Publishers.Where(publisher => publisher.isDeleted == false && publisher.Id != publisherId)
                                               .FirstOrDefaultAsync(publisher => publisher.PublisherName.Equals(publisher_name));
                    if (publisher == null)
                        return true;
                    return false;
                }
                return false;
            }
            return false;
        }


        public async Task<IEnumerable<GetPublisherDto>> GetAllPublishersAsync()
        {

            return await _context.Publishers.OrderBy(publisher => EF.Functions.Random() )
                .Where(publisher => publisher.isDeleted == false)
                .Select(publisher => new GetPublisherDto()
                {
                    Id = publisher.Id,
                    Name = publisher.PublisherName
                })
                .ToListAsync();
        }


        public async Task<IEnumerable<GetPublisherDto>> SearchOverAllPublishersUsingPublisherNameAsync(string name)
        {

            return await _context.Publishers.OrderBy(x => EF.Functions.Random() )
                .Where(publisher => publisher.PublisherName == name.Trim() && publisher.isDeleted == false)
                .Select(publisher => new GetPublisherDto()
                {
                    Id = publisher.Id,
                    Name = publisher.PublisherName
                })
                .ToListAsync();
        }

        public async Task<Publisher?> GetPublisherDetailsByIdAsync(string id)
        {

            Publisher? publisher = await _context.Publishers.FirstOrDefaultAsync(publisher => publisher.Id == id);

            if (publisher is null)
                return null;

            return publisher;
        }

        public async Task<GetPublisherDto?> GetPublisherByIdAsync(string id)
        {

            Publisher? publisher = await _context.Publishers.FirstOrDefaultAsync(publisher => publisher.Id == id);

            if (publisher is null)
                return null;

            return new GetPublisherDto()
            {
                Id = publisher.Id, 
                Name = publisher.PublisherName
            };
        }


        public async Task<string> DeletePublisherAsync(string adminToken, string id)
        {
            UserInfoResultDto? userInfoResultDto = await _authService.MeAsync(adminToken);
            if (userInfoResultDto is not null)
            {
                if (userInfoResultDto.roles.Any(role => role.Equals(StaticUserRole.ADMIN)))
                {
                    Publisher? existingPublisher = await GetPublisherDetailsByIdAsync(id);
                    if (existingPublisher is null)
                        return string.Empty;

                    existingPublisher.isDeleted = true;
                    _context.Publishers.Update(existingPublisher);
                    await _context.SaveChangesAsync();

                    return "Publisher has been successfully deleted.";
                }
                return "Unauthorized User";
            }
            return "User Not Found";
        }

        public async Task<string> EditPublisherAsync(UpdatePublisherDto updatedPublisher, string id)
        {

            UserInfoResultDto? userInfoResultDto = await _authService.MeAsync(updatedPublisher.adminToken);
            if (userInfoResultDto is not null)
            {
                if (userInfoResultDto.roles.Any(role => role.Equals(StaticUserRole.ADMIN)))
                {
                    Publisher? existingPublisher = await GetPublisherDetailsByIdAsync(id);
                    if (existingPublisher is null)
                        return string.Empty;

                    existingPublisher.UpdatedAt = DateTime.Now;
                    existingPublisher.PublisherName = updatedPublisher.newName;

                    _context.Publishers.Update(existingPublisher);
                    await _context.SaveChangesAsync();

                    return "Publisher has been successfully updated.";
                }
                return "Unauthorized User";
            }
            return "User Not Found";
        }

        public async Task<int> GetNumberOfPublishersAsync()
        {
            return await _context.Publishers.Where(publisher => publisher.isDeleted == false).CountAsync();
        }
    }
}
