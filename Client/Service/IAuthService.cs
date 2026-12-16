using JwtDemo.Shared.Models;
using JwtDemo.Shared;

namespace JwtDemo.Client.Services;

public interface IAuthService
{
    Task<RegisterResult> Register(RegisterModel registerModel);
    Task<LoginResult> Login(LoginModel loginModel);
    Task Logout();
}
