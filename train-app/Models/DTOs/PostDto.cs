namespace train_app.Models.DTOs;

public class PostDto
{
	public int UserId { get; set; }
	public int Id { get; set; }
	public string Title { get; set; } = string.Empty;
	public string Body { get; set; } = string.Empty;
}
