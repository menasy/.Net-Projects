using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using train_app.Models.Entities;
using train_app.Models.DTOs;
using train_app.Clients;

namespace train_app.Services;

public class UserService
{
    private readonly IUserClient _userClient;
    private readonly ILogger<UserService> _logger;

    public UserService(IUserClient userClient, ILogger<UserService> logger)
    {
        _userClient = userClient;
        _logger = logger;
    }

    public async Task<List<User>> GetAllUsersAsync()
    {
        try
        {
            List<UserDto> userDtos = await _userClient.GetAllUsersAsync();
            List<User> users = userDtos.Select(dto => new User
            {
                UserKey = dto.Id,
                FullName = dto.Name,
                UserName = dto.Username,
                EmailAddress = dto.Email,
                PhoneNumber = dto.Phone
            }).ToList();

            return users;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while fetching users");
            return new List<User>();
        }
    }
}

