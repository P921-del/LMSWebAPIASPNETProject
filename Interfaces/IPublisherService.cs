using FCILibararyManagementSystemReactApp.Server.Dtos.Publisher;
using FCILibararyManagementSystemReactApp.Server.Models;

namespace FCILibararyManagementSystemReactApp.Server.Interfaces
{
    public interface IPublisherService
    {
        Task<string> CreatePublisherAsync(CreatePublisherDto createPublisherDto);

        Task<bool> CheckPublisherNameUniqueForCreate(string adminToken, string publisher_name);

        Task<bool> CheckPublisherNameUniqueForUpdate(string adminToken, string publisherId, string publisher_name);

        Task<IEnumerable<GetPublisherDto>> GetAllPublishersAsync();

        Task<IEnumerable<GetPublisherDto>> SearchOverAllPublishersUsingPublisherNameAsync(string name);

        Task<Publisher?> GetPublisherDetailsByIdAsync(string id);

        Task<GetPublisherDto?> GetPublisherByIdAsync(string id);

        Task<string> DeletePublisherAsync(string adminToken, string id);

        Task<string> EditPublisherAsync(UpdatePublisherDto updatedPublisher, string id);

        Task<int> GetNumberOfPublishersAsync();
    }
}
