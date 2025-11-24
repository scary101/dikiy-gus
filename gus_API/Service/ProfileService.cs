using gus_API.Models;
using gus_API.Models.DTOs;
using Microsoft.EntityFrameworkCore;

namespace gus_API.Service
{
    public class ProfileService
    {
        private readonly AppDbContext _context;
        private readonly UserService _userService;

        public ProfileService(AppDbContext context, UserService userService)
        {
            _context = context;
            _userService = userService;
        }

        public async Task<UserDetailsDto> GetProfileAsync()
        {
            var user = await _userService.GetCurrentUserAsync();
            if (user == null) throw new KeyNotFoundException("Пользователь не найден");

            var addresses = await _context.Addresses
                .Where(a => a.UserId == user.Id && a.IsActive == true)
                .ToListAsync();

            return new UserDetailsDto
            {
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                MiddleName = user.MiddleName,
                Adress = addresses.Select(a => new AdressResponseDto
                {
                    Id = a.Id,
                    City = a.City,
                    Street = a.Street,
                    House = a.House,
                    Apartment = a.Apartment
                }).ToList()
            };
        }

        public async Task UpdateUserDetailsAsync(UserDetailsDto model)
        {
            var user = await _userService.GetCurrentUserAsync();
            if (user == null) throw new KeyNotFoundException("Пользователь не найден");

            user.FirstName = model.FirstName;
            user.LastName = model.LastName;
            user.MiddleName = model.MiddleName;

            await _context.SaveChangesAsync();
        }

        public async Task<AdressResponseDto> AddAddressAsync(AdressCreateDto model)
        {
            var user = await _userService.GetCurrentUserAsync();

            var address = new Address
            {
                UserId = user.Id,
                City = model.City,
                Street = model.Street,
                House = model.House,
                Apartment = model.Apartment
            };
            address.IsActive = true;
            _context.Addresses.Add(address);
            await _context.SaveChangesAsync();

            return new AdressResponseDto
            {
                Id = address.Id,
                City = address.City,
                Street = address.Street,
                House = address.House,
                Apartment = address.Apartment
            };
        }

        public async Task<AdressResponseDto> UpdateAddressAsync(int addressId, AdressUpdateDto model)
        {
            var userId = _userService.GetCurrentUserId();
            var address = await _context.Addresses
                .FirstOrDefaultAsync(a => a.Id == addressId && a.UserId == userId);
            if (address == null) throw new KeyNotFoundException("Адрес не найден");
            var hasOrders = await _context.Orders.AnyAsync(i => i.AddressId == addressId);
            if (hasOrders != null)
            {
                var newAdress = new Address
                {
                    UserId = userId,
                    City = model.City,
                    Street = model.Street,
                    House = model.House,
                    Apartment = model.Apartment,
                    IsActive = true
                };
                address.IsActive = false;
                _context.Addresses.Add(newAdress); 
            }
            else
            {
                address.City = model.City;
                address.Street = model.Street;
                address.House = model.House;
                address.Apartment = model.Apartment;
                address.IsActive = true;
            }

            
            await _context.SaveChangesAsync();
            return new AdressResponseDto
            {
                Id = address.Id,
                City = address.City,
                Street = address.Street,
                House = address.House,
                Apartment = address.Apartment
            };
        }

        public async Task<AdressResponseDto> GetAddressAsync(int addressId)
        {
            var userId = _userService.GetCurrentUserId();
            var address = await _context.Addresses
                .FirstOrDefaultAsync(a => a.Id == addressId && a.UserId == userId);
            if (address == null) throw new KeyNotFoundException("Адрес не найден");

            return new AdressResponseDto
            {
                Id = address.Id,
                City = address.City,
                Street = address.Street,
                House = address.House,
                Apartment = address.Apartment
            };
        }
        public async Task Delete(int adressId)
        {
            var userId = _userService.GetCurrentUserId();
            var adress = await _context.Addresses .FirstOrDefaultAsync(a => a.Id == adressId && a.UserId == userId);
            if (adress == null) throw new KeyNotFoundException("Адрес не найден");
            adress.IsActive = false;
            await _context.SaveChangesAsync();
        }
        public async Task<string> GetRole()
        {
            var user = await _userService.GetCurrentUserAsync();
            var role = await _context.Roles.FirstOrDefaultAsync(r => r.Id == user.RoleId);
            var ep = _context.Entrepreneurs.FirstOrDefault(i => i.UserId == user.Id);
            if(user.Isep && ep.IsActive == true)
            {
                return "Seller";
            }
            else
            {
                return role.Name;
            }
            
        }
    }
}
