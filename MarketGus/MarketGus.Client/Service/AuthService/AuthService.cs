using Blazored.LocalStorage;
using MarketGus.Client.Service.AuthService;

public class AuthService : IAuthService
{
    private readonly ILocalStorageService _localStorage;

    private const string TokenKey = "jwt_token";

    public AuthService(ILocalStorageService localStorage)
    {
        _localStorage = localStorage;
    }

    public async Task<string?> GetTokenAsync()
    {
        return await _localStorage.GetItemAsStringAsync(TokenKey);
    }

    public async Task SetTokenAsync(string token)
    {
        await _localStorage.SetItemAsStringAsync(TokenKey, token);
    }

    public async Task ClearTokenAsync()
    {
        await _localStorage.RemoveItemAsync(TokenKey);
    }
}
