using Blazored.LocalStorage;
using GusWeb;

using GusWeb.Client.ViewModel;
using GusWeb.Client.ViewModels;
using GusWeb.Service;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddBlazoredLocalStorage();

builder.Services.AddScoped<AccountViewModel>();
builder.Services.AddScoped<AuditViewModel>();
builder.Services.AddScoped<AuthViewModel>();
builder.Services.AddScoped<CartViewModel>();
builder.Services.AddScoped<CategoriesViewModel>();
builder.Services.AddScoped<CharacteristicViewModel>();
builder.Services.AddScoped<FavoritesViewModel>();
builder.Services.AddScoped<OrderViewModel>();
builder.Services.AddScoped<ProductViewModel>();
builder.Services.AddScoped<ProfileViewModel>();
builder.Services.AddScoped<ReviewViewModel>();
builder.Services.AddScoped<SellerViewModel>();
builder.Services.AddScoped<SupplyViewModel>();
builder.Services.AddScoped<WalletViewModel>();
builder.Services.AddScoped<CatalogViewModel>();
builder.Services.AddScoped<DataViewModel>();

builder.Services.AddBlazoredLocalStorage();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<GusWeb.Service.ThemeService>();
builder.Services.AddScoped<GusWeb.Service.CurrencyService>();
builder.Services.AddScoped<GusWeb.Service.IRoutePermissionsService, GusWeb.Service.RoutePermissionsService>();

builder.Services.AddScoped<AuthorizationMessageHandler>();


builder.Services.AddScoped(sp =>
    new HttpClient { BaseAddress = new Uri("http://localhost:7027") });



await builder.Build().RunAsync();
