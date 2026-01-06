using FCILibararyManagementSystemReactApp.Server.Constants;
using FCILibararyManagementSystemReactApp.Server.DbContext;
using FCILibararyManagementSystemReactApp.Server.Dtos.Auth;
using FCILibararyManagementSystemReactApp.Server.Dtos.Member;
using FCILibararyManagementSystemReactApp.Server.interfaces;
using FCILibararyManagementSystemReactApp.Server.Interfaces;
using FCILibararyManagementSystemReactApp.Server.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Data.SqlTypes;

namespace FCILibararyManagementSystemReactApp.Server.Services
{
    public class MemberService : IMemberService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ApplicationDbContext _context;
        private readonly IAuthService _authService;

        public MemberService(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager, ApplicationDbContext context, IAuthService authService)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _context = context;
            _authService = authService;
        }


        public async Task<string> CreateMemberAsync(CreateMemberDto createMemberDto)
        {


            UserInfoResultDto? userInfoResultDto = await _authService.MeAsync(createMemberDto.adminToken);
            if (userInfoResultDto is not null)
            {
                if (userInfoResultDto.roles.Any(role => role.Equals(StaticUserRole.ADMIN)))
                {
                    ApplicationUser? ExistingUser = await _userManager.Users
                 .FirstOrDefaultAsync(user => user.UserName == createMemberDto.UserName || user.Email == createMemberDto.Email);
                    if (ExistingUser is not null)
                    {
                        return "UserName is Already Exist.";
                    }
                    ApplicationUser newUser = new ApplicationUser()
                    {
                        Id = Guid.NewGuid().ToString(),
                        UserName = createMemberDto.UserName,
                        IsActive = createMemberDto.isActive,
                        DateOfBirth = createMemberDto.DateOfBirth,
                        State = createMemberDto.State,
                        PhoneNumber = createMemberDto.ContactNumber,
                        City = createMemberDto.City,
                        FullName = createMemberDto.FullName,
                        Email = createMemberDto.Email,
                        PINCODE = createMemberDto.PIN,
                        FullAddress = createMemberDto.FullAddress,
                        SecurityStamp = Guid.NewGuid().ToString()
                    };
                    IdentityResult createUserResult = await _userManager.CreateAsync(newUser, createMemberDto.Password);
                    if (!createUserResult.Succeeded)
                    {
                        var errorString = "Member Creation failed because: \n";

                        for (int i = 0; i < createUserResult.Errors.Count(); i++)
                        {
                            if (i != createUserResult.Errors.Count() - 1)
                            {
                                errorString += createUserResult.Errors.ElementAt(i).Description + "\n";
                            }
                            else
                                errorString += createUserResult.Errors.ElementAt(i).Description + ".";
                        }

                        return errorString;
                    }

                    // Add a Default ADMIN Role to all users
                    await _userManager.AddToRoleAsync(newUser, StaticUserRole.STUDENT);
                    //await _logService.SaveNewLogAsync(newUser.UserName, "New Register To Our System");
                    return "Member has been successfully Added.";

                }
                return "Unauthorized User";
            }
            return "User Not Found";

        }

        public async Task<bool> CheckMemberUserNameUniqueForCreate(string adminToken, string memberUsername_name)
        {
            UserInfoResultDto? userInfoResultDto = await _authService.MeAsync(adminToken);
            if (userInfoResultDto is not null)
            {
                if (userInfoResultDto.roles.Any(role => role.Equals(StaticUserRole.ADMIN)))
                {
                    var member = await _context.Users.Where(member => member.IsDeleted == false)
                                               .FirstOrDefaultAsync(member => member.UserName.Equals(memberUsername_name));
                    if (member == null)
                        return true;
                    return false;
                }
                return false;
            }
            return false;
        }

        public async Task<bool> CheckMemberEmailUniqueForCreate(string adminToken, string email)
        {
            UserInfoResultDto? userInfoResultDto = await _authService.MeAsync(adminToken);
            if (userInfoResultDto is not null)
            {
                if (userInfoResultDto.roles.Any(role => role.Equals(StaticUserRole.ADMIN)))
                {
                    var member = await _context.Users.Where(member => member.IsDeleted == false)
                                               .FirstOrDefaultAsync(member => member.Email.Equals(email));
                    if (member == null)
                        return true;
                    return false;
                }
                return false;
            }
            return false;
        }

        public async Task<bool> CheckMemberUserNameUniqueForUpdate(string adminToken, string memberId, string memberUsername_name)
        {
            UserInfoResultDto? userInfoResultDto = await _authService.MeAsync(adminToken);
            if (userInfoResultDto is not null)
            {
                if (userInfoResultDto.roles.Any(role => role.Equals(StaticUserRole.ADMIN)))
                {
                    var member = await _context.Users.Where(member => member.IsDeleted == false && member.Id != memberId)
                                               .FirstOrDefaultAsync(member => member.UserName.Equals(memberUsername_name));
                    if (member == null)
                        return true;
                    return false;
                }
                return false;
            }
            return false;
        }

        public async Task<bool> CheckMemberEmailUniqueForUpdate(string adminToken, string memberId, string email)
        {
            UserInfoResultDto? userInfoResultDto = await _authService.MeAsync(adminToken);
            if (userInfoResultDto is not null)
            {
                if (userInfoResultDto.roles.Any(role => role.Equals(StaticUserRole.ADMIN)))
                {
                    var member = await _context.Users.Where(member => member.IsDeleted == false && member.Id != memberId)
                                               .FirstOrDefaultAsync(member => member.UserName.Equals(email));
                    if (member == null)
                        return true;
                    return false;
                }
                return false;
            }
            return false;
        }

        public async Task<IEnumerable<GetMemberDto>?> GetAllMembersAsync(string adminToken)
        {
            UserInfoResultDto? userInfoResultDto = await _authService.MeAsync(adminToken);
            if (userInfoResultDto is not null)
            {
                if (userInfoResultDto.roles.Any(role => role.Equals(StaticUserRole.ADMIN)))
                {
                    return await _context.Users.OrderBy(member => EF.Functions.Random()) // SQLite-friendly random ordering
                                                 .Where(member => member.IsDeleted == false)
                                                 .Select(member => new GetMemberDto()
                                                 {
                                                     Id = member.Id,
                                                     UserName = member.UserName,
                                                     isActive = member.IsActive,
                                                     DateOfBirth = member.DateOfBirth,
                                                     State = member.State,
                                                     ContactNumber = member.PhoneNumber,
                                                     City = member.City,
                                                     FullName = member.FullName,
                                                     Email = member.Email,
                                                     PIN = member.PINCODE,
                                                     FullAddress = member.FullAddress

                                                 })
                                                 .ToListAsync();
                }
                return null;
            }
            return null;
                   
        }


        public async Task<IEnumerable<GetMemberDto>?> SearchOverAllMembersUsingMemberEmailAsync(string adminToken, string? email)
        {

            UserInfoResultDto? userInfoResultDto = await _authService.MeAsync(adminToken);
            if (userInfoResultDto is not null)
            {
                if (userInfoResultDto.roles.Any(role => role.Equals(StaticUserRole.ADMIN)))
                {
                    if(string.IsNullOrEmpty(email))
                    {
                        IEnumerable<GetMemberDto>? result =  await GetAllMembersAsync(adminToken);
                        return result;
                    }
                    return await _context.Users.OrderBy(member => EF.Functions.Random()) // SQLite-friendly random ordering
                                                 .Where(member => member.IsDeleted == false && member.Email == email)
                                                 .Select(member => new GetMemberDto()
                                                 {
                                                     Id = member.Id,
                                                     UserName = member.UserName,
                                                     isActive = member.IsActive,
                                                     DateOfBirth = member.DateOfBirth,
                                                     State = member.State,
                                                     ContactNumber = member.PhoneNumber,
                                                     City = member.City,
                                                     FullName = member.FullName,
                                                     Email = member.Email,
                                                     PIN = member.PINCODE,
                                                     FullAddress = member.FullAddress

                                                 })
                                                 .ToListAsync();
                }
                return null;
            }
            return null;
        }

        public async Task<ApplicationUser?> GetMemberDetailsByIdAsync(string id)
        {

            ApplicationUser? member = await _context.Users.FirstOrDefaultAsync(member => member.Id == id && member.IsDeleted == false);

            if (member is null)
                return null;

            return member;
        }

        public async Task<GetMemberDto?> GetMemberByIdAsync(string adminToken, string id)
        {

            UserInfoResultDto? userInfoResultDto = await _authService.MeAsync(adminToken);
            if (userInfoResultDto is not null)
            {
                if (userInfoResultDto.roles.Any(role => role.Equals(StaticUserRole.ADMIN)))
                {

                    ApplicationUser? member = await _context.Users.FirstOrDefaultAsync(member => member.Id == id && member.IsDeleted == false);

                    if (member is null)
                        return null;

                    return new GetMemberDto()
                    {
                        Id = member.Id,
                        UserName = member.UserName,
                        isActive = member.IsActive,
                        DateOfBirth = member.DateOfBirth,
                        State = member.State,
                        ContactNumber = member.PhoneNumber,
                        City = member.City,
                        FullName = member.FullName,
                        Email = member.Email,
                        PIN = member.PINCODE,
                        FullAddress = member.FullAddress

                    };
                }
                return null;
            }
            return null;
        }


        public async Task<string> DeleteMemberAsync(string adminToken, string id)
        {
            UserInfoResultDto? userInfoResultDto = await _authService.MeAsync(adminToken);
            if (userInfoResultDto is not null)
            {
                if (userInfoResultDto.roles.Any(role => role.Equals(StaticUserRole.ADMIN)))
                {
                    int rowsAffected = await _context.Users.Where(member => member.Id == id && member.IsDeleted == false)
                         .ExecuteUpdateAsync(member => member.SetProperty(member => member.IsDeleted, true));

                    if (rowsAffected == 0)
                    {
                        return "Member not found.";
                    }

                    return "Member has been successfully deleted.";
                }
                return "Unauthorized User";
            }
            return "User Not Found";
        }

        public async Task<string> EditMemberAsync(UpdateMemberDto updatedMember)
        {

            UserInfoResultDto? userInfoResultDto = await _authService.MeAsync(updatedMember.adminToken);
            if (userInfoResultDto is not null)
            {
                if (userInfoResultDto.roles.Any(role => role.Equals(StaticUserRole.ADMIN)))
                {
                    ApplicationUser? existingMember = await GetMemberDetailsByIdAsync(updatedMember.Id);
                    if (existingMember is null)
                        return string.Empty;

                    int rowsAffected = await _context.Users.Where(member => member.Id == updatedMember.Id && member.IsDeleted == false)
                        .ExecuteUpdateAsync(user => 
                            user.SetProperty(member => member.UpdatedAt, DateTime.Now)
                                .SetProperty(member => member.UserName, updatedMember.UserName)
                                .SetProperty(member => member.IsActive, updatedMember.isActive)
                                .SetProperty(member => member.DateOfBirth, updatedMember.DateOfBirth)
                                .SetProperty(member => member.State, updatedMember.State)
                                .SetProperty(member => member.PhoneNumber, updatedMember.ContactNumber)
                                .SetProperty(member => member.City, updatedMember.City)
                                .SetProperty(member => member.FullName, updatedMember.FullName)
                                .SetProperty(member => member.Email, updatedMember.Email)
                                .SetProperty(member => member.PINCODE, updatedMember.PIN)
                                .SetProperty(member => member.FullAddress, updatedMember.FullAddress)

                        );

                    if (rowsAffected == 0)
                    {
                        return "Member not found.";
                    }
                    else
                    {
                        var result = await _userManager.RemovePasswordAsync(existingMember);
                        if(result.Succeeded)
                        {
                            result = await _userManager.AddPasswordAsync(existingMember, updatedMember.Password);
                            if (result.Succeeded)
                            {
                                return "Member has been successfully updated.";
                            }
                            return string.Empty;
                        }
                        return string.Empty;
                    }


                }
                return "Unmemberized User";
            }
            return "User Not Found";
        }

        public async Task<int?> GetNumberOfMembersAsync(string adminToken)
        {
            UserInfoResultDto? userInfoResultDto = await _authService.MeAsync(adminToken);
            if (userInfoResultDto is not null)
            {
                if (userInfoResultDto.roles.Any(role => role.Equals(StaticUserRole.ADMIN)))
                {
                    IdentityRole? role = _roleManager.Roles.FirstOrDefault(role => role.Name.Equals(StaticUserRole.STUDENT));

                    if (role is null)
                        return null;

                    var bridgeTableList = await _context.UserRoles.Where(record => record.RoleId == role.Id).ToListAsync();
                    int count = 0;
                    foreach (var record in bridgeTableList)
                    {
                        if ((await _userManager.FindByIdAsync(record.UserId))?.IsDeleted == false)
                        {
                            count++;
                        }
                    }

                    return count;
                }
                return null;
            }
            return null;
        }

    }
}
