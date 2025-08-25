using ZymrDashboardMvc.Models;

namespace ZymrDashboardMvc.Services;
public interface IUserService
{
    Task<List<UserDto>> GetUsersAsync(CancellationToken ct = default);
    Task<UserDto?> GetUserByIdAsync(int id, CancellationToken ct = default);
    Task AddUserAsync(UserDto user, CancellationToken ct = default);
    Task UpdateUserAsync(int id, UserDto user, CancellationToken ct = default);
    Task DeleteUserAsync(int id, CancellationToken ct = default);
}