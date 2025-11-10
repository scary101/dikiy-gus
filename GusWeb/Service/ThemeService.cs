using Blazored.LocalStorage;
using Microsoft.JSInterop;

namespace GusWeb.Service;

public class ThemeService
{
    private readonly ILocalStorageService _localStorage;
    private readonly IJSRuntime _jsRuntime;
    private bool _isDarkMode = false;

    public event Action<bool>? ThemeChanged;

    public ThemeService(ILocalStorageService localStorage, IJSRuntime jsRuntime)
    {
        _localStorage = localStorage;
        _jsRuntime = jsRuntime;
    }

    public bool IsDarkMode => _isDarkMode;

    public async Task InitializeThemeAsync()
    {
        var savedTheme = await _localStorage.GetItemAsStringAsync("theme");
        if (string.IsNullOrEmpty(savedTheme))
        {
            savedTheme = "light";
        }
        
        _isDarkMode = savedTheme == "dark";
        await ApplyThemeAsync(_isDarkMode);
    }

    public async Task ToggleThemeAsync()
    {
        _isDarkMode = !_isDarkMode;
        await ApplyThemeAsync(_isDarkMode);
        await _localStorage.SetItemAsStringAsync("theme", _isDarkMode ? "dark" : "light");
        ThemeChanged?.Invoke(_isDarkMode);
    }

    private async Task ApplyThemeAsync(bool isDark)
    {
        await _jsRuntime.InvokeVoidAsync("applyTheme", isDark);
    }
}

