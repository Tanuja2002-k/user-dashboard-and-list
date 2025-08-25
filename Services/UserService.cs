////using System.Net.Http.Json;
////using ZymrDashboardMvc.Models;

////namespace ZymrDashboardMvc.Services;

////public class UserService(HttpClient http) : IUserService
////{
////    public async Task<List<UserDto>> GetUsersAsync(CancellationToken ct = default)
////    {
////        var url = "api/v1/users";
////        var list = await http.GetFromJsonAsync<List<UserDto>>(url, cancellationToken: ct)
////                   ?? new List<UserDto>();
////        return list;
////    }
////}


//using ZymrDashboardMvc.Models;

//namespace ZymrDashboardMvc.Services;

//public class UserService : IUserService
//{
//    private readonly HttpClient _http;

//    public UserService(HttpClient http)
//    {
//        _http = http;
//    }

//    public async Task<List<UserDto>> GetUsersAsync(CancellationToken ct = default)
//    {
//        var url = "api/v1/users";
//        return await _http.GetFromJsonAsync<List<UserDto>>(url, cancellationToken: ct)
//               ?? new List<UserDto>();
//    }

//    public async Task<UserDto?> GetUserByIdAsync(int id, CancellationToken ct = default)
//    {
//        var url = $"api/v1/users/{id}";
//        return await _http.GetFromJsonAsync<UserDto>(url, cancellationToken: ct);
//    }

//    public async Task AddUserAsync(UserDto user, CancellationToken ct = default)
//    {
//        var url = "api/v1/users";
//        var response = await _http.PostAsJsonAsync(url, user, ct);
//        response.EnsureSuccessStatusCode();
//    }

//    public async Task UpdateUserAsync(UserDto user, CancellationToken ct = default)
//    {
//        var url = $"api/v1/users/{user.id}";
//        var response = await _http.PutAsJsonAsync(url, user, ct);
//        response.EnsureSuccessStatusCode();
//    }

//    public async Task DeleteUserAsync(int id, CancellationToken ct = default)
//    {
//        var url = $"api/v1/users/{id}";
//        var response = await _http.DeleteAsync(url, ct);
//        response.EnsureSuccessStatusCode();
//    }
//}


using System.Net.Http.Json;
using ZymrDashboardMvc.Models;

namespace ZymrDashboardMvc.Services;

public class UserService(HttpClient http) : IUserService
{
    private readonly HttpClient _http = http;

    // ? Get all users
    public async Task<List<UserDto>> GetUsersAsync(CancellationToken ct = default)
    {
        var url = "api/v1/users";
        return await _http.GetFromJsonAsync<List<UserDto>>(url, cancellationToken: ct)
               ?? new List<UserDto>();
    }

    // ? Get single user by ID
    public async Task<UserDto?> GetUserByIdAsync(int id, CancellationToken ct = default)
    {
        var url = $"api/v1/users/{id}";
        return await _http.GetFromJsonAsync<UserDto>(url, cancellationToken: ct);
    }

    // ? Create user
    public async Task AddUserAsync(UserDto user, CancellationToken ct = default)
    {
        var url = "api/v1/users";
        var response = await _http.PostAsJsonAsync(url, user, ct);
        response.EnsureSuccessStatusCode();
    }

    // ? Update user
    public async Task UpdateUserAsync(int id, UserDto user, CancellationToken ct = default)
    {
        var url = $"api/v1/users/{id}";
        var response = await _http.PutAsJsonAsync(url, user, ct);
        response.EnsureSuccessStatusCode();
    }

    // ? Delete user
    public async Task DeleteUserAsync(int id, CancellationToken ct = default)
    {
        var url = $"api/v1/users/{id}";
        var response = await _http.DeleteAsync(url, ct);
        response.EnsureSuccessStatusCode();
    }
}
