using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace FCILibararyManagementSystemReactApp.Server.Dtos.Auth
{
	public class UpdateRoleDto
	{
		[Required(ErrorMessage = "Email is required")]
		public string Email { get; set; }

		[JsonConverter(typeof(JsonStringEnumConverter))]
		public RoleType newRole { get; set; }

	}
	public enum RoleType
	{
		STUDENT,
		ADMIN
	}
}
