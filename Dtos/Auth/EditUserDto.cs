using System.ComponentModel.DataAnnotations;

namespace FCILibararyManagementSystemReactApp.Server.Dtos.Auth
{
	public class EditUserDto
	{
		public string Id { get; set; }
		public string adminToken { get; set; }

        [Required(ErrorMessage = "Email is required!.")]
		[DataType(DataType.EmailAddress)]
		public string Email { get; set; }
        [Required(ErrorMessage = "UserName is required!.")]
        public string UserName { get; set; }

		[Required(ErrorMessage = "Password is required!.")]
		public string Password { get; set; }
	}
}
