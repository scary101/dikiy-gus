using MarketGus.Client.Service.AuthService;

namespace MarketGus.Client.Service
{
    public class AuthHeaderHandler : DelegatingHandler
    {
        private readonly IAuthService _authService;

        public AuthHeaderHandler(IAuthService authService)
        {
            _authService = authService;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var token = await _authService.GetTokenAsync();

            if (!string.IsNullOrEmpty(token))
            {
                request.Headers.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            }

            return await base.SendAsync(request, cancellationToken);
        }
    }

}
