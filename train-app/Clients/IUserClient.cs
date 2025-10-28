using train_app.Models.DTOs;

namespace train_app.Clients
{
    public interface IUserClient
    {
        Task<List<UserDto>> GetAllUsersAsync();
        //Task<UserDto?> GetUserByIdAsync(int userId);

    }
}
