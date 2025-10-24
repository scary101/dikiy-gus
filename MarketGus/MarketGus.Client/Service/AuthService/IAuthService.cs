namespace MarketGus.Client.Service.AuthService
{
    public interface IAuthService
    {
        Task<string?> GetTokenAsync();
        Task SetTokenAsync(string token);
        Task ClearTokenAsync();
    }

}
