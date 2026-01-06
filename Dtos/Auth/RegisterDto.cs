using System.ComponentModel.DataAnnotations;
namespace FCILibararyManagementSystemReactApp.Server.Dtos.Auth
{
	public class RegisterDto
	{

        public string UserName { get; set; }

        public string DateOfBirth { get; set; }

        public string State { get; set; }

        public string Password { get; set; }
        public string ContactNumber { get; set; }

        public string City { get; set; }

        public string FullName { get; set; }
        public string Email { get; set; }

		public string PIN { get; set; }

		public string FullAddress { get; set; }
	}
}
