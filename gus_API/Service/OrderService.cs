using gus_API.Models;
using gus_API.Models.DTOs.OrderDTOs;
using gus_API.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace gus_API.Service
{
    public class OrderService
    {
        private readonly AppDbContext _context;
        private readonly UserService _userService;
        private readonly WalletService _walletService;

        public OrderService(AppDbContext context, UserService userService, WalletService walletService)
        {
            _context = context;
            _userService = userService;
            _walletService = walletService;
        }

        public async Task<Order> CreateOrderFromCart(int addressId)
        {
            var user = await _userService.GetCurrentUserAsync();
            if (user == null)
                throw new InvalidOperationException("Пользователь не авторизован");

            var address = await _context.Addresses
                .FirstOrDefaultAsync(a => a.Id == addressId && a.UserId == user.Id);
            if (address == null)
                throw new InvalidOperationException("Неверный адрес");
            var cartItems = await _context.Carts
                .Where(c => c.UserId == user.Id)
                .Include(c => c.Product)
                .ToListAsync();

            if (!cartItems.Any())
                throw new InvalidOperationException("Корзина пуста");

            decimal total = 0;
            var orderItems = new List<OrderItem>();

            foreach (var cartItem in cartItems)
            {
                var product = cartItem.Product;

                if (product.Stock < cartItem.Quantity)
                    throw new InvalidOperationException($"Товара {product.Name} недостаточно на складе");

                orderItems.Add(new OrderItem
                {
                    ProductId = product.Id,
                    Quantity = cartItem.Quantity,
                    Price = product.Price
                });

                total += product.Price * cartItem.Quantity;

                product.Stock -= cartItem.Quantity;
            }

            var order = new Order
            {
                UserId = user.Id,
                AddressId = address.Id,
                Total = total,
                StatusId = (int)OrderStatusEnum.Создан,
                CreatedAt = DateTime.Now,
                OrderItems = orderItems
            };

            _context.Orders.Add(order);

            _context.Carts.RemoveRange(cartItems);

            await _context.SaveChangesAsync();

            return order;
        }

        public async Task<List<OrderDto>> GetAllOrdersByStatus(OrderStatusEnum status)
        {
            var user = await _userService.GetCurrentUserAsync();
            if (user == null)
                throw new InvalidOperationException("Пользователь не авторизован");
            await CheckPermissionOrder(user, status);
            var orders = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.Address)
                .Include(o => o.Status)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .Where(o => o.StatusId == (int)status)
                .ToListAsync();

            return orders.Select(MapToOrderDto).ToList();

        }

        public async Task<List<OrderDto>> GetAllOrdersCliient()
        {
            var user = await _userService.GetCurrentUserAsync();
            if (user == null)
                throw new InvalidOperationException("Пользователь не авторизован");
            var orders = await _context.Orders
                .Include(o => o.User)
                .Include(o => o.Address)
                .Include(o => o.Status)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .Where(i => i.UserId == user.Id)
                .ToListAsync();

            return orders.Select(MapToOrderDto).ToList();
        }

        public async Task UpdateOrderStatus(int orderId, OrderStatusEnum newStatus)
        {
            var user = await _userService.GetCurrentUserAsync();
            

            var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == orderId)
                ?? throw new InvalidOperationException("Заказ не найден");

            if (newStatus == OrderStatusEnum.Отменен)
            {
                if (order.StatusId == (int)OrderStatusEnum.Создан || order.StatusId == (int)OrderStatusEnum.Собран || order.StatusId == (int)OrderStatusEnum.ПринятНаСкладе)
                {
                    order.StatusId = (int)OrderStatusEnum.Отменен;
                    await _context.SaveChangesAsync();
                }
            }
            else
            {
                var currentStatus = (OrderStatusEnum)order.StatusId;

                CheckStatusTransition((RoleEnum)user.RoleId, currentStatus, newStatus);

                order.StatusId = (int)newStatus;
                order.UpdatedAt = DateTime.Now;

                await _context.SaveChangesAsync();

                if (newStatus == OrderStatusEnum.Завершен)
                {
                    order = await _context.Orders
                        .Include(o => o.OrderItems)
                            .ThenInclude(oi => oi.Product)
                        .FirstOrDefaultAsync(o => o.Id == orderId);

                    await _walletService.AddAccrualsForCompletedOrderAsync(order);
                }
            }

                
        }



        private static void CheckStatusTransition(RoleEnum role, OrderStatusEnum currentStatus, OrderStatusEnum newStatus)
        {
            if (!_allowedTransitions.TryGetValue(role, out var transitions))
                throw new InvalidOperationException("Неизвестная роль");

            if (!transitions.Any(t => t.From == currentStatus && t.To == newStatus))
                throw new InvalidOperationException($"Роль {role} не может менять статус {currentStatus} → {newStatus}");
        }

        private async Task CheckPermissionOrder(User user, OrderStatusEnum status)
        {
            if (user.RoleId == (int)RoleEnum.Клиент || user.RoleId == (int)RoleEnum.Админ)
                throw new InvalidOperationException("Нет прав");

            if (user.RoleId == (int)RoleEnum.Склад)
            {
                var forbiddenStatuses = new[]
                {
                    OrderStatusEnum.Доставляется,
                    OrderStatusEnum.Завершен,
                    OrderStatusEnum.Отменен,
                    OrderStatusEnum.ПереданВДоставку
                };

                if (forbiddenStatuses.Contains(status))
                    throw new InvalidOperationException("Нет прав");
            }

            if (user.RoleId == (int)RoleEnum.Доставка)
            {
                var forbiddenStatuses = new[]
                {
                    OrderStatusEnum.Создан,
                    OrderStatusEnum.Завершен,
                    OrderStatusEnum.Отменен,
                    OrderStatusEnum.Собран,
                    OrderStatusEnum.ПринятНаСкладе
                 };

                if (forbiddenStatuses.Contains(status))
                    throw new InvalidOperationException("Нет прав");
            }
        }


        private OrderDto MapToOrderDto(Order order)
        {
            return new OrderDto
            {
                Id = order.Id,
                UserId = order.UserId,
                UserName = $"{order.User.FirstName} {order.User.LastName}",
                AddressId = order.AddressId,
                AddressFull = $"{order.Address?.City}, {order.Address?.Street}, {order.Address?.House}, {order.Address?.Apartment}",
                Total = order.Total,
                StatusId = order.StatusId,
                StatusName = order.Status?.Name ?? "Неизвестен",
                CreatedAt = order.CreatedAt ?? DateTime.Now,
                Items = order.OrderItems.Select(oi => new OrderItemDto
                {
                    ProductId = oi.ProductId,
                    ProductName = oi.Product?.Name ?? "Неизвестный товар",
                    Quantity = oi.Quantity,
                    Price = oi.Price
                }).ToList()
            };
        }
        private static readonly Dictionary<RoleEnum, List<(OrderStatusEnum From, OrderStatusEnum To)>> _allowedTransitions =
            new()
    {
        [RoleEnum.Клиент] = new()
        {
            (OrderStatusEnum.Создан, OrderStatusEnum.Отменен)
        },
        [RoleEnum.Склад] = new()
        {
            (OrderStatusEnum.Создан, OrderStatusEnum.ПринятНаСкладе),
            (OrderStatusEnum.ПринятНаСкладе, OrderStatusEnum.Собран),
            (OrderStatusEnum.Собран, OrderStatusEnum.ПереданВДоставку)
        },
        [RoleEnum.Доставка] = new()
        {
            (OrderStatusEnum.ПереданВДоставку, OrderStatusEnum.Доставляется),
            (OrderStatusEnum.Доставляется, OrderStatusEnum.Завершен),
            (OrderStatusEnum.Доставляется, OrderStatusEnum.Отменен)
        },
        [RoleEnum.Админ] = new()
    };




    }
}
