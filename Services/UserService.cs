using UserManagementApi.DTOs;
using UserManagementApi.Models;
using UserManagementApi.Repositories;

namespace UserManagementApi.Services;

public class UserService(IUserRepository userRepository) : IUserService
{
    public async Task<IEnumerable<UserReadDto>> GetAllAsync()
    {
        var users = await userRepository.GetAllAsync();
        return users.Select(MapToReadDto);
    }

    public async Task<UserReadDto?> GetByIdAsync(int id)
    {
        var user = await userRepository.GetByIdAsync(id);
        return user is null ? null : MapToReadDto(user);
    }

    public async Task<UserReadDto> CreateAsync(UserCreateDto userDto)
    {
        await EnsureEmailIsUniqueAsync(userDto.Email);

        var user = new User
        {
            FirstName = userDto.FirstName,
            LastName = userDto.LastName,
            Email = userDto.Email,
            Age = userDto.Age
        };

        var createdUser = await userRepository.AddAsync(user);
        return MapToReadDto(createdUser);
    }

    public async Task<bool> UpdateAsync(int id, UserUpdateDto userDto)
    {
        var existingUser = await userRepository.GetByIdAsync(id);
        if (existingUser is null)
        {
            return false;
        }

        if (!string.Equals(existingUser.Email, userDto.Email, StringComparison.OrdinalIgnoreCase))
        {
            await EnsureEmailIsUniqueAsync(userDto.Email);
        }

        existingUser.FirstName = userDto.FirstName;
        existingUser.LastName = userDto.LastName;
        existingUser.Email = userDto.Email;
        existingUser.Age = userDto.Age;

        await userRepository.UpdateAsync(existingUser);
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var existingUser = await userRepository.GetByIdAsync(id);
        if (existingUser is null)
        {
            return false;
        }

        await userRepository.DeleteAsync(existingUser);
        return true;
    }

    private async Task EnsureEmailIsUniqueAsync(string email)
    {
        var existingUser = await userRepository.GetByEmailAsync(email);
        if (existingUser is not null)
        {
            throw new InvalidOperationException("A user with this email already exists.");
        }
    }

    private static UserReadDto MapToReadDto(User user)
    {
        return new UserReadDto
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            Age = user.Age,
            CreatedAtUtc = user.CreatedAtUtc
        };
    }
}
