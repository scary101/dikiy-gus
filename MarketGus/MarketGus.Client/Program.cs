using Blazored.LocalStorage;
using MarketGus.Client.Service;
using MarketGus.Client.Service.AuthService;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.Extensions.DependencyInjection;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.Services.AddBlazoredLocalStorage();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<AuthHeaderHandler>();

builder.Services.AddScoped(sp =>
{
    var handler = sp.GetRequiredService<AuthHeaderHandler>();
    return new HttpClient(handler)
    {
        BaseAddress = new Uri("https://localhost:7028/")
    };
});


await builder.Build().RunAsync();
