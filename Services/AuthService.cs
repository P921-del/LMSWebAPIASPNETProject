using FCILibararyManagementSystemReactApp.Server.Constants;
using FCILibararyManagementSystemReactApp.Server.DbContext;
using FCILibararyManagementSystemReactApp.Server.Dtos.Auth;
using FCILibararyManagementSystemReactApp.Server.Dtos.General;
using FCILibararyManagementSystemReactApp.Server.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using FCILibararyManagementSystemReactApp.Server.interfaces;
using FCILibararyManagementSystemReactApp.Server.Dtos.Cart;
using Stripe;
using Stripe.Checkout;
using Stripe.Forwarding;

namespace FCILibararyManagementSystemReactApp.Server.Services
{
	public class AuthService : IAuthService
	{
		private readonly UserManager<ApplicationUser> _userManager;
		private readonly RoleManager<IdentityRole> _roleManager;
		private readonly IConfiguration _configuration;
		private readonly ApplicationDbContext _context;

		public AuthService(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager, IConfiguration configuration, ApplicationDbContext context)
		{
			_userManager = userManager;
			_roleManager = roleManager;
			_configuration = configuration;
			_context = context;
		}

		public async Task<GeneralServiceResponseDto> SeedRolesAsync()
		{
			bool isOwnerRoleExists = await _roleManager.RoleExistsAsync(StaticUserRole.ADMIN);
			bool isAdminRoleExists = await _roleManager.RoleExistsAsync(StaticUserRole.STUDENT);
			if(isOwnerRoleExists && isAdminRoleExists)
			{
				return new GeneralServiceResponseDto()
				{
					IsSucceed = true,
					StatusCode = 200,
					Message = "Role Seeding is Already Done."
				};
			}

			await _roleManager.CreateAsync(new IdentityRole(StaticUserRole.ADMIN));
			await _roleManager.CreateAsync(new IdentityRole(StaticUserRole.STUDENT));
			return new GeneralServiceResponseDto()
			{
				IsSucceed = true,
				StatusCode = 201,
				Message = "Role Seeding is Done Successfully."
			};
		}

		public async Task<bool> CheckUserNameUniqueForAddUserPageAsync(string username)
		{
			ApplicationUser? ExistingUser = await _userManager.Users
				.FirstOrDefaultAsync(user => user.UserName == username);

			if(ExistingUser is null)
			{
				return true;
			}

			return false;
		}

		public async Task<bool> CheckUserNameUniqueForUpdateUserPageAsync(string adminToken, string username, string id)
		{
            UserInfoResultDto? userInfoResultDto = await MeAsync(adminToken);
			if (userInfoResultDto is not null)
			{
				if (userInfoResultDto.roles.Any(role => role.Equals(StaticUserRole.ADMIN)))
				{
					ApplicationUser? ExistingUser = await _userManager.Users
				.FirstOrDefaultAsync(user => user.Id != id && user.UserName.Equals(username));

					if (ExistingUser is null)
					{
						return true;
					}

					return false;
				}
				return false;
			}
			return false;
		}

		public async Task<GeneralServiceResponseDto> RegisterAsync(RegisterDto registerDto)
		{
			ApplicationUser? ExistingUser = await _userManager.Users
				.FirstOrDefaultAsync(user => user.UserName == registerDto.UserName || user.Email == registerDto.Email);
			if (ExistingUser is not null)
			{
				return new GeneralServiceResponseDto()
				{
					IsSucceed = false,
					StatusCode = 409,
					Message = "UserName is Already Exist."
				};
			}
			ApplicationUser newUser = new ApplicationUser() { 
				Id = Guid.NewGuid().ToString(),
				UserName = registerDto.UserName,
				DateOfBirth = registerDto.DateOfBirth,
				State = registerDto.State,
				PhoneNumber = registerDto.ContactNumber,
				City = registerDto.City,
				FullName = registerDto.FullName,
                Email = registerDto.Email,
                PINCODE = registerDto.PIN,
				FullAddress = registerDto.FullAddress,
				SecurityStamp = Guid.NewGuid().ToString()
			};
			IdentityResult createUserResult = await _userManager.CreateAsync(newUser, registerDto.Password);
			if (!createUserResult.Succeeded)
			{
				var errorString = "User Creation failed because: \n";	

				for(int i = 0; i < createUserResult.Errors.Count(); i++)
				{
					if(i != createUserResult.Errors.Count() - 1)
					{
						errorString += createUserResult.Errors.ElementAt(i).Description + "\n";
					}
					else
					errorString += createUserResult.Errors.ElementAt(i).Description + ".";
				}

				return new GeneralServiceResponseDto() {
					IsSucceed = false,
					StatusCode = 400,
					Message = errorString
				};
			}

			// Add a Default ADMIN Role to all users
			await _userManager.AddToRoleAsync(newUser, StaticUserRole.STUDENT);
			//await _logService.SaveNewLogAsync(newUser.UserName, "New Register To Our System");
			return new GeneralServiceResponseDto()
			{
				IsSucceed = true,
				StatusCode = 201,
				Message = "User Created Successfully"
			};
		}
		public async Task<LoginServiceResponseDto?> LoginAsync(LoginDto loginDto)
		{
			// Find User using username
			var user = await _userManager.Users
				//.Where(user => user.isDeleted == false)
				.FirstOrDefaultAsync(user => user.Email == loginDto.Email); ;
			if (user is null)
				return null;
			// Check Password with this user
			var isPasswordCorrect = await _userManager.CheckPasswordAsync(user, loginDto.Password);
			if (!isPasswordCorrect)
				return null;
			// Return Token to front-end
			string newToken = await GenerateJWTTokenAsync(user);
			//await _logService.SaveNewLogAsync(user.UserName, "New Login");

			return new LoginServiceResponseDto()
			{
				newToken = newToken
			};

		}
		//GenerateJWTTokenAsync
		private async Task<string> GenerateJWTTokenAsync(ApplicationUser user)
		{
			var userRoles = await _userManager.GetRolesAsync(user);
			List<Claim> authClaims = new List<Claim>
			{
				new Claim(ClaimTypes.NameIdentifier, user.Id),
				new Claim(ClaimTypes.Email, user.Email)
			};

			foreach (var userRole in userRoles) 
			{ 
				authClaims.Add(new Claim(ClaimTypes.Role, userRole));
			}
	
			var authSecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT:Secret"]));
			var signingCredentials = new SigningCredentials(authSecurityKey, SecurityAlgorithms.HmacSha256);
			var tokenObject = new JwtSecurityToken(
				issuer: _configuration["JWT:ValidIssuer"],
				audience: _configuration["JWT:ValidAudience"],
				claims: authClaims,
				expires: DateTime.Now.AddDays(20),
				signingCredentials: signingCredentials						
				);
			var tokenHandler = new JwtSecurityTokenHandler();
			string token = tokenHandler.WriteToken(tokenObject);
			return token;
		}
		//public async Task<UserInfoResultDto?> GetUserDetailsByIdAsync(string Id)
		//{
		//	ApplicationUser? applicationUser = await _userManager.FindByIdAsync(Id);
		//	if(applicationUser is null)
		//	{
		//		return null;
		//	}
		//	else
		//	{
		//		var userRoles = await _userManager.GetRolesAsync(applicationUser);
		//		return new UserInfoResultDto()
		//		{
		//			UserName = applicationUser.UserName,
		//			CreatedDate = applicationUser.CreatedAt,
		//			roles = userRoles
		//		};

		//	}
		//}
		public async Task<GeneralServiceResponseDto> UpdateRoleAsync(UpdateRoleDto updateRoleDto)//(ClaimsPrincipal User, UpdateRoleDto updateRoleDto)
		{
			var updatedUser = await _userManager.Users
				.FirstOrDefaultAsync(user => user.Email == updateRoleDto.Email); ;
			if(updatedUser is null)
			{
				return new GeneralServiceResponseDto()
				{
					IsSucceed = false,
					StatusCode = 404,
					Message = "Invaild User"
				};
			}
			// Just OWNER can update roles
			//if (User.IsInRole(StaticUserRole.OWNER))
			//{
				var updatedUserRoles = await _userManager.GetRolesAsync(updatedUser);
				if(updatedUserRoles.Any(role => role.Equals(StaticUserRole.ADMIN)))
				{
					return new GeneralServiceResponseDto()
					{
						IsSucceed = false,
						StatusCode = 403,
						Message = "Your are not allowed to change the role of this user!."
					};
				}
				else
				{
					await _userManager.RemoveFromRolesAsync(updatedUser, updatedUserRoles);
					await _userManager.AddToRoleAsync(updatedUser, updateRoleDto.newRole.ToString());
					//await _logService.SaveNewLogAsync(updatedUser.UserName, "Updated role successfully.");
					return new GeneralServiceResponseDto()
					{
						IsSucceed = true,
						StatusCode = 200,
						Message = "Role updated successfully."
					};
				}
			//}
			//else 
			//{
			//	return new GeneralServiceResponseDto()
			//	{
			//		IsSucceed = false,
			//		StatusCode = 403,
			//		Message = "Your are not allowed to change the role of this user!."
			//	};
			//}
		}

		public async Task<UserInfoResultDto?> MeAsync(string token)
		{
			JwtSecurityTokenHandler handler = new JwtSecurityTokenHandler();
			ClaimsPrincipal User = handler.ValidateToken(token, new TokenValidationParameters()
			{
				ValidateIssuer = true,
				ValidateAudience = true,
				ValidateLifetime = true,
				ValidateIssuerSigningKey = true,
				ValidIssuer = _configuration["JWT:ValidIssuer"],
				ValidAudience = _configuration["JWT:ValidAudience"],
				IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT:Secret"]))
			}, out SecurityToken securityToken);
			string decodedUserId = User.Claims.First(user => user.Type == ClaimTypes.NameIdentifier).Value;
			ApplicationUser? user = await _context.Users.Where(user => user.IsDeleted == false).FirstOrDefaultAsync(user => user.Id == decodedUserId);
			if (user is null)
				return null;
			IList<string> userRoles = await _userManager.GetRolesAsync(user);
			return new UserInfoResultDto()
			{
				CreatedDate = user.CreatedAt,
				Email = user.Email,
				UserId = user.Id,
				roles = userRoles
			};
		}
		public async Task<IEnumerable<string?>?> GetAllUserEmailsAsync(string adminToken)
		{
            UserInfoResultDto? userInfoResultDto = await MeAsync(adminToken);
			if (userInfoResultDto is not null)
			{
				if (userInfoResultDto.roles.Any(role => role.Equals(StaticUserRole.ADMIN)))
				{
					return await _userManager.Users.Where(user => user.IsDeleted == false).Select(user => user.Email).ToListAsync();
				}
				return null;
			}
			return null;
		}
		public async Task<IEnumerable<UserInfoResultDto>?> GetAllUsersAsync(string adminToken)
		{
            UserInfoResultDto? userInfoResultDto = await MeAsync(adminToken);
			if (userInfoResultDto is not null)
			{
				if (userInfoResultDto.roles.Any(role => role.Equals(StaticUserRole.ADMIN)))
				{
					IEnumerable<ApplicationUser> users = await _userManager.Users.Where(user => user.IsDeleted == false).OrderByDescending(user => user.CreatedAt).ToListAsync();
					IEnumerable<UserInfoResultDto> result = new List<UserInfoResultDto>();
					foreach (ApplicationUser user in users)
					{
						IList<string> userRoles = await _userManager.GetRolesAsync(user);
						result.ToList().Add(new UserInfoResultDto()
						{
							CreatedDate = user.CreatedAt,
							Email = user.Email,
							roles = userRoles
						});
					}
					return result;
				}
				return null;
			}
			return null;
		}

		public async Task<List<GetUserDto>?> GetAll_UsersAsync(string adminToken)
		{
            UserInfoResultDto? userInfoResultDto = await MeAsync(adminToken);
			if (userInfoResultDto is not null)
			{
				if (userInfoResultDto.roles.Any(role => role.Equals(StaticUserRole.ADMIN)))
				{
					List<ApplicationUser> users = await _userManager.Users.Where(user => user.IsDeleted == false).OrderByDescending(user => user.CreatedAt).ToListAsync();
					List<GetUserDto> result = new List<GetUserDto>();
					foreach (ApplicationUser user in users)
					{
						result.Add(new GetUserDto()
						{
							Id = user.Id,
							email = user.Email
						});
					}
					return result;
				}
				return null;
			}
			return null;
		}
	
		public async Task<IEnumerable<GetUserDto>?> SearchOverAllUsersUsingEmailAsync(string adminToken, string email)
		{
            UserInfoResultDto? userInfoResultDto = await MeAsync(adminToken);
			if (userInfoResultDto is not null)
			{
				if (userInfoResultDto.roles.Any(role => role.Equals(StaticUserRole.ADMIN)))
				{
					List<ApplicationUser> users = await _userManager.Users
				.Where(user => user.IsDeleted == false && user.Email.Equals(email))
				.OrderByDescending(user => user.CreatedAt).ToListAsync();
					List<GetUserDto> result = new List<GetUserDto>();
					foreach (ApplicationUser user in users)
					{
						result.Add(new GetUserDto()
						{
							Id = user.Id,
							email = user.Email
						});
					}
					return result;
				}
				return null;
			}
			return null;
		}

		public async Task<GetUserDto?> GetUserDetailsByIdAsync(string id)
		{
			ApplicationUser? user = await _userManager.Users
				.FirstOrDefaultAsync(user => user.IsDeleted == false && user.Id.Equals(id));
			if (user is null)
			{
				return null;
			}

			return new GetUserDto()
			{
				Id = user.Id,
				email = user.Email
			};
		}

		public async Task<string> DeleteUserAsync(string adminToken, string id)
		{
            UserInfoResultDto? userInfoResultDto = await MeAsync(adminToken);
            if (userInfoResultDto is not null)
            {
                if (userInfoResultDto.roles.Any(role => role.Equals(StaticUserRole.ADMIN)))
                {
                    ApplicationUser? existingUser = await _userManager.Users
				.FirstOrDefaultAsync(user => user.IsDeleted == false && user.Id.Equals(id));
			if (existingUser is null)
				return string.Empty;

			existingUser.IsDeleted = true;
			await _userManager.UpdateAsync(existingUser);

			return "User has been successfully deleted.";
                }
                return "Unauthorized User";
            }
            return "User Not Found";
        }

		public async Task<string> EditUserByChangingEmailOnlyAsync(string adminToken, string newEmail, string id)
		{
            UserInfoResultDto? userInfoResultDto = await MeAsync(adminToken);
            if (userInfoResultDto is not null)
            {
                if (userInfoResultDto.roles.Any(role => role.Equals(StaticUserRole.ADMIN)))
                {
                    ApplicationUser? existingUser = await _userManager.Users
																	  .FirstOrDefaultAsync(user => user.IsDeleted == false && user.Id.Equals(id));
					if (existingUser is null)
						return string.Empty;

					existingUser.UpdatedAt = DateTime.Now;
					existingUser.Email = newEmail;

					await _userManager.UpdateAsync(existingUser);

					return "User has been successfully updated.";
                }
                return "Unauthorized User";
            }
            return "User Not Found";
        }

		public async Task<string> EditUserAsync(EditUserDto updatedUser)
		{
            UserInfoResultDto? userInfoResultDto = await MeAsync(updatedUser.adminToken);
            if (userInfoResultDto is not null)
            {
                if (userInfoResultDto.roles.Any(role => role.Equals(StaticUserRole.ADMIN)))
                {
                    ApplicationUser? existingUser = await _userManager.Users
																	  .FirstOrDefaultAsync(user => user.IsDeleted == false && user.Id.Equals(updatedUser.Id));
					if (existingUser is null)
						return string.Empty;

				    existingUser.UpdatedAt = DateTime.Now;
					existingUser.Email = updatedUser.Email;
					var result = await _userManager.RemovePasswordAsync(existingUser);
					if (result.Succeeded)
					{
						result = await _userManager.AddPasswordAsync(existingUser, updatedUser.Password);
						if(result.Succeeded)
						{
							await _userManager.UpdateAsync(existingUser);

							return "User has been successfully updated.";
						}
						else
						{
							return string.Empty;
						}
					}
					else
					{
						return string.Empty;
					}
                }
                return "Unauthorized User";
            }
            return "User Not Found";

        }

		public async Task<string> IsThisUserDeleted(string id)
		{
			ApplicationUser? existingUser = await _userManager.Users
				.FirstOrDefaultAsync(user => user.IsDeleted == true && user.Id.Equals(id));
			if (existingUser is null)
				return string.Empty;

			return "User has been successfully Deleted.";
		}

		public async Task<int?> GetNumberOfUsersAsync(string adminToken)
		{
            UserInfoResultDto? userInfoResultDto = await MeAsync(adminToken);
            if (userInfoResultDto is not null)
            {
                if (userInfoResultDto.roles.Any(role => role.Equals(StaticUserRole.ADMIN)))
                {
                    IdentityRole? role = _roleManager.Roles.FirstOrDefault(role => role.Name.Equals(StaticUserRole.STUDENT));

					var bridgeTableList = await _context.UserRoles.Where(record => record.RoleId == role.Id).ToListAsync();
					int count = 0;
					foreach(var record in bridgeTableList)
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

		public async Task<string>? CreateOrderAsync(CartDto[] cartDtos, string customarToken)
		{

			UserInfoResultDto? userInfoResultDto = await MeAsync(customarToken);
			if (userInfoResultDto is not null)
			{
				if (userInfoResultDto.roles.Any(role => role.Equals(StaticUserRole.STUDENT) || role.Equals(StaticUserRole.ADMIN)))
				{

                    StripeConfiguration.ApiKey = _configuration["Stripe:Secret_key"];
                    List<SessionLineItemOptions> list = new List<SessionLineItemOptions>();
					decimal totalAmount = 0;

                    foreach (var cartDto in cartDtos)
                    {
                        list.Add(new SessionLineItemOptions
                        {
                            PriceData = new SessionLineItemPriceDataOptions()
                            {
                                Currency = "usd",
                                ProductData = new SessionLineItemPriceDataProductDataOptions()
                                {
                                    Name = cartDto.bookTitle,
                                },
                                UnitAmount = (long)(cartDto.bookCost * 100),
                                Product = cartDto.bookId
                            },
                            Quantity = cartDto.quantity
                        });
						totalAmount += cartDto.bookCost * cartDto.quantity;
                    }
                    var options = new SessionCreateOptions
                    {
                        PaymentMethodTypes = new List<string> { "card" },
                        LineItems = list,
                        Mode = "payment",
                        SuccessUrl = $"http://localhost:5174/checkout/success",
                        CancelUrl = $"http://localhost:5174/checkout/cancel",
                    };
                    var service = new SessionService();
                    var session = service.Create(options);

                    if(!string.IsNullOrEmpty(session.Id))
					{

						await using var transaction = await _context.Database.BeginTransactionAsync();
						try
						{
                            Order order = new Order()
                            {
                                UserId = userInfoResultDto.UserId,
                                TotalAmount = totalAmount,
                                Status = "Pending"
                            };
                            await _context.Orders.AddAsync(order);
                            await _context.SaveChangesAsync();
                            List<OrderItems> orderItemsList = new List<OrderItems>();
                            foreach (var cartDto in cartDtos)
                            {
                                OrderItems orderItems = new OrderItems()
                                {
                                    OrderId = order.Id,
                                    BookId = cartDto.bookId,
                                    Quantity = cartDto.quantity,
                                    Price = cartDto.bookCost
                                };
                                orderItemsList.Add(orderItems);
                            }

                            await _context.OrderItems.AddRangeAsync(orderItemsList);
                            await _context.SaveChangesAsync();

                            Payment payment = new Payment()
                            {
								OrderId = order.Id,
								PaymentMethod = "Stripe",
                                StripeSessionId = session.Id,
                                TransactionId = session.PaymentIntentId,
								Amount = totalAmount,
								Status = "Pending"
                            };

							await _context.Payments.AddAsync(payment);
                            await _context.SaveChangesAsync();

                            // Commit transaction if all commands succeed, transaction will auto-rollback
                            // when disposed if either commands fails
                            await transaction.CommitAsync();

                            return session.Id;
                        }
						catch(Exception ex)
						{
							Console.WriteLine("An error occurs: ", ex);
							return null;
						}
                    }
                }

				return null;
			}
			return null;

		}
    }
}
