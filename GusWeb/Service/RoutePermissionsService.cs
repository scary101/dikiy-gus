using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GusWeb.Client.ViewModels;

namespace GusWeb.Service
{
	public interface IRoutePermissionsService
	{
		Task<bool> IsRouteAllowedAsync(string relativePath);
		void InvalidateRoleCache();
	}

	public class RoutePermissionsService : IRoutePermissionsService
	{
		private readonly IAuthService _authService;
		private readonly ProfileViewModel _profileViewModel;

		private string? _cachedRole;

		private readonly Dictionary<string, HashSet<string>> _roleAllowedRoutes =
			new(StringComparer.OrdinalIgnoreCase)
			{
				["Client"] = new(StringComparer.OrdinalIgnoreCase)
				{
					"profile", "active-orders", "order-history", "my-reviews", "register-seller"
				},
				["Seller"] = new(StringComparer.OrdinalIgnoreCase)
				{
					"profile", "active-orders", "order-history", "my-reviews",
					"seller-profile", "my-products", "my-supplies", "wallet"
				},
				["Storage"] = new(StringComparer.OrdinalIgnoreCase)
				{
					"profile", "active-orders", "order-history", "my-reviews",
					"warehouse-orders", "warehouse-supplies"
				},
				["Deliver"] = new(StringComparer.OrdinalIgnoreCase)
				{
					"profile", "active-orders", "order-history", "my-reviews",
					"delivery-orders"
				},
				["Admin"] = new(StringComparer.OrdinalIgnoreCase)
				{
					"profile", "active-orders", "order-history", "my-reviews",
					"accounts", "audit", "data-tools"
				}
			};

		private readonly HashSet<string> _protectedFirstSegments;

		public RoutePermissionsService(IAuthService authService, ProfileViewModel profileViewModel)
		{
			_authService = authService;
			_profileViewModel = profileViewModel;
			_protectedFirstSegments = new HashSet<string>(
				_roleAllowedRoutes.Values.SelectMany(v => v).Distinct(),
				StringComparer.OrdinalIgnoreCase
			);
		}

		public void InvalidateRoleCache()
		{
			_cachedRole = null;
		}

		public async Task<bool> IsRouteAllowedAsync(string relativePath)
		{
			var path = (relativePath ?? string.Empty).TrimStart('/');
			if (string.IsNullOrWhiteSpace(path))
			{
				return true;
			}

			var core = path.Split('?', '#')[0];
			var firstSegment = core.Split('/', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? string.Empty;

			// Special handling for /auth
			if (string.Equals(firstSegment, "auth", StringComparison.OrdinalIgnoreCase))
			{
				var tokenExisting = await _authService.GetTokenAsync();
				if (string.IsNullOrEmpty(tokenExisting))
				{
					// No token -> allow showing auth page
					return true;
				}

				// Token exists: verify that user is actually authenticated (role is retrievable)
				// If role cannot be obtained (e.g., token expired/invalid), allow /auth
				var role = await _profileViewModel.GetRole();
				if (string.IsNullOrEmpty(role))
				{
					return true;
				}

				// Valid session -> block /auth
				return false;
			}

			if (!_protectedFirstSegments.Contains(firstSegment))
			{
				return true;
			}
			var token = await _authService.GetTokenAsync();
			if (string.IsNullOrEmpty(token))
			{
				return false;
			}

			if (string.IsNullOrEmpty(_cachedRole))
			{
				_cachedRole = await _profileViewModel.GetRole();
			}

			if (string.IsNullOrEmpty(_cachedRole))
			{
				return false;
			}

			if (_roleAllowedRoutes.TryGetValue(_cachedRole!, out var allowed))
			{
				return allowed.Contains(firstSegment);
			}

			return false;
		}
	}
}


