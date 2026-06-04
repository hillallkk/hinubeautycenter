using HinuBeautyCenter.Maui.Models;

namespace HinuBeautyCenter.Maui.Services;

public class SessionService
{
    public UserDto? CurrentUser { get; private set; }
    public bool IsAdmin => CurrentUser?.Role == UserRole.Admin;
    public void SignIn(UserDto user) => CurrentUser = user;
    public void SignOut() => CurrentUser = null;
}
