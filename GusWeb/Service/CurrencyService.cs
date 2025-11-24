using Microsoft.JSInterop;
using System.ComponentModel;

namespace GusWeb.Service
{
    public class CurrencyService
    {
        private IJSRuntime? _jsRuntime;

        public event Action<string>? CurrencyChanged;

        private readonly Dictionary<string, decimal> _exchangeRates = new()
        {
            { "RUB", 1.0m },
            { "USD", 0.011m },
            { "EUR", 0.0098m },
            { "KZT", 4.8m },
            { "BYN", 0.032m }
        };

        private readonly Dictionary<string, string> _currencySymbols = new()
        {
            { "RUB", "₽" },
            { "USD", "$" },
            { "EUR", "€" },
            { "KZT", "₸" },
            { "BYN", "Br" }
        };

        private readonly Dictionary<string, string> _currencyNames = new()
        {
            { "RUB", "Российский рубль" },
            { "USD", "Доллар США" },
            { "EUR", "Евро" },
            { "KZT", "Казахстанский тенге" },
            { "BYN", "Белорусский рубль" }
        };

        private string _currentCurrency = "RUB";

        public string CurrentCurrency
        {
            get => _currentCurrency;
            private set
            {
                if (_currentCurrency != value)
                {
                    _currentCurrency = value;
                    CurrencyChanged?.Invoke(value);
                }
            }
        }

        public IEnumerable<string> AvailableCurrencies => _exchangeRates.Keys;

        public async Task InitializeAsync(IJSRuntime jsRuntime)
        {
            _jsRuntime = jsRuntime;
            await LoadCurrencyPreferenceAsync();
        }

        public string GetCurrencySymbol(string? currency = null)
        {
            var curr = currency ?? CurrentCurrency;
            return _currencySymbols.TryGetValue(curr, out var symbol) ? symbol : "₽";
        }

        public string GetCurrencyName(string? currency = null)
        {
            var curr = currency ?? CurrentCurrency;
            return _currencyNames.TryGetValue(curr, out var name) ? name : "Российский рубль";
        }

        public decimal ConvertFromRubles(decimal rubles, string? targetCurrency = null)
        {
            var currency = targetCurrency ?? CurrentCurrency;
            if (currency == "RUB") return rubles;

            if (_exchangeRates.TryGetValue(currency, out var rate))
            {
                return Math.Round(rubles * rate, 2);
            }

            return rubles;
        }

        public decimal ConvertToRubles(decimal amount, string? fromCurrency = null)
        {
            var currency = fromCurrency ?? CurrentCurrency;
            if (currency == "RUB") return amount;

            if (_exchangeRates.TryGetValue(currency, out var rate) && rate != 0)
            {
                return Math.Round(amount / rate, 2);
            }

            return amount;
        }

        public string FormatPrice(decimal price, string? currency = null)
        {
            var curr = currency ?? CurrentCurrency;
            var convertedPrice = ConvertFromRubles(price, curr);
            var symbol = GetCurrencySymbol(curr);

            if (curr == "RUB" || curr == "KZT")
            {
                return $"{convertedPrice.ToString("N0")} {symbol}";
            }
            else
            {
                return $"{symbol}{convertedPrice.ToString("N2")}";
            }
        }

        public async Task SetCurrencyAsync(string currency)
        {
            if (_exchangeRates.ContainsKey(currency))
            {
                CurrentCurrency = currency;
                // Сохраняем выбор в localStorage
                if (_jsRuntime != null)
                {
                    await SaveCurrencyPreferenceAsync(currency);
                }
            }
        }

        private async Task LoadCurrencyPreferenceAsync()
        {
            if (_jsRuntime == null) return;

            try
            {
                var savedCurrency = await _jsRuntime.InvokeAsync<string>("localStorage.getItem", "selectedCurrency");
                if (!string.IsNullOrEmpty(savedCurrency) && _exchangeRates.ContainsKey(savedCurrency))
                {
                    CurrentCurrency = savedCurrency;
                }
                else
                {
                    CurrentCurrency = "RUB";
                }
            }
            catch
            {
                CurrentCurrency = "RUB";
            }
        }

        private async Task SaveCurrencyPreferenceAsync(string currency)
        {
            if (_jsRuntime == null) return;

            try
            {
                await _jsRuntime.InvokeVoidAsync("localStorage.setItem", "selectedCurrency", currency);
            }
            catch
            {
                // Игнорируем ошибки сохранения
            }
        }
    }
}
