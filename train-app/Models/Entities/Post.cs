namespace train_app.Models.Entities;

public class Post
{
    public int PostKey { get; set; }
    public int AuthorUserKey { get; set; }
    public string? PostTitle { get; set; }
    public string? PostBody { get; set; }
}
