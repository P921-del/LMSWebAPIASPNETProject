namespace FCILibararyManagementSystemReactApp.Server.Dtos.Auth
{
	public class UserInfoResultDto
	{
		public string Email { get; set; }
		public DateTime CreatedDate { get; set; }
		public string UserId { get; set; }
		public IEnumerable<string> roles { get; set;}
	}
}
