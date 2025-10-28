
namespace train_app.Clients;
using train_app.Models.DTOs;

public interface IPostClient
{
    Task<List<PostDto>> GetAllPostsAsync();
    //Task<PostDto?> GetPostByIdAsync(int postId);
   
}
