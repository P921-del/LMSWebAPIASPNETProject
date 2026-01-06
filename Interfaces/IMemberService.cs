using FCILibararyManagementSystemReactApp.Server.Dtos.Member;
using FCILibararyManagementSystemReactApp.Server.Models;

namespace FCILibararyManagementSystemReactApp.Server.Interfaces
{
    public interface IMemberService
    {

        Task<string> CreateMemberAsync(CreateMemberDto createMemberDto);

        Task<bool> CheckMemberUserNameUniqueForCreate(string adminToken, string member_name);

        Task<bool> CheckMemberUserNameUniqueForUpdate(string adminToken, string memberId, string member_name);

        Task<bool> CheckMemberEmailUniqueForCreate(string adminToken, string member_name);

        Task<bool> CheckMemberEmailUniqueForUpdate(string adminToken, string memberId, string member_name);

        Task<IEnumerable<GetMemberDto>> GetAllMembersAsync(string adminToken);

        Task<IEnumerable<GetMemberDto>?> SearchOverAllMembersUsingMemberEmailAsync(string adminToken, string? email);

        Task<ApplicationUser?> GetMemberDetailsByIdAsync(string id);

        Task<GetMemberDto?> GetMemberByIdAsync(string adminToken, string id);

        Task<string> DeleteMemberAsync(string adminToken, string id);

        Task<string> EditMemberAsync(UpdateMemberDto updatedMember);

        Task<int?> GetNumberOfMembersAsync(string adminToken);

    }
}
