using UserManagementApi.DTOs;

namespace UserManagementApi.Services;

public interface IUserService
{
    Task<IEnumerable<UserReadDto>> GetAllAsync();
    Task<UserReadDto?> GetByIdAsync(int id);
    Task<UserReadDto> CreateAsync(UserCreateDto userDto);
    Task<bool> UpdateAsync(int id, UserUpdateDto userDto);
    Task<bool> DeleteAsync(int id);
}
