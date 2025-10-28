namespace train_app.Models.Entities;

public class User
{
	public int UserKey { get; set; }
	public string FullName { get; set; } = string.Empty;
	public string UserName { get; set; } = string.Empty;
	public string EmailAddress { get; set; } = string.Empty;
	public string PhoneNumber { get; set; } = string.Empty;
}
