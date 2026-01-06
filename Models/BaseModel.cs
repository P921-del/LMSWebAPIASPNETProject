namespace FCILibararyManagementSystemReactApp.Server.Models
{
	public class BaseModel
	{
		public string Id { get; set; } = Guid.NewGuid().ToString();

		public DateTime CreatedAt { get; set; } = DateTime.Now;

		public DateTime UpdatedAt { get; set; } = DateTime.Now;

		public bool isActive { get; set; } = true;

		public bool isDeleted { get; set; } = false;
	}
}
