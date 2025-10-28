using train_app.Models.Entities;
using train_app.Models.DTOs;
using train_app.Clients;

namespace train_app.Services;

public class PostServices
{
    private readonly IPostClient _postClient;
    private readonly ILogger<PostServices> _logger;

    public PostServices(IPostClient postClient, ILogger<PostServices> logger)
    {
        _postClient = postClient;
        _logger = logger;
    }

    public async Task<List<Post>> GetAllPostsAsync()
    {
        try
        {
            List<PostDto> postDtos = await _postClient.GetAllPostsAsync();
            List<Post> posts = postDtos.Select(dto => new Post
            {
                PostKey = dto.Id,
                AuthorUserKey = dto.UserId,
                PostTitle = dto.Title,
                PostBody = dto.Body
            }).ToList();

            return posts;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while fetching posts");
            return new List<Post>();
        }
    }

}