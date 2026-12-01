using AutoMapper;
using Ecom.Core.DTO;
using Ecom.Core.Entities.Order;
using Ecom.Core.interfaces;
using Ecom.Core.Services;
using Ecom.infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.infrastructure.Repositries.Service
{
    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public OrderService(IUnitOfWork unitOfWork, AppDbContext context, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _context = context;
            _mapper = mapper;
        }
        public Task<Orders> CreateOrdersAsync(OrderDTO orderDTO, string BuyerEmail)
            => _unitOfWork.CustomerBasket.CheckoutAsync(orderDTO.basketId,
                basket => SaveOrderAsync(orderDTO, BuyerEmail, basket));

        private async Task<Orders> SaveOrderAsync(OrderDTO orderDTO, string buyerEmail, Ecom.Core.Entities.CustomerBasket basket)
        {
            if (basket is null || basket.basketItems is not { Count: > 0 })
            {
                throw new OrderValidationException("Le panier est vide.");
            }

            List<OrderItem> orderItems = new List<OrderItem>();

            foreach (var item in basket.basketItems)
            {
                var product = await _unitOfWork.productRepositry.GetByIdAsync(item.Id, p => p.Photos);
                orderItems.Add(OrderItem.FromProduct(product, item.Qunatity));

            }
            var deliverMethod = await _context.DeliveryMethods.FirstOrDefaultAsync(m => m.Id == orderDTO.deliveryMethodId);

            var subTotal = orderItems.Sum(m => m.Price * m.Quntity);

            var ship = _mapper.Map<ShippingAddress>(orderDTO.shipAddress);

            if (deliverMethod is null)
            {
                throw new OrderValidationException("Ce mode de livraison est indisponible.");
            }

            var order = new
                Orders(buyerEmail, subTotal, ship, deliverMethod, orderItems, basket.PaymentIntentId);

            await _context.Orders.AddAsync(order);
            await _context.SaveChangesAsync();
            return order;

        }

        public async Task<IReadOnlyList<OrderToReturnDTO>> GetAllOrdersForUserAsync(string BuyerEmail)
        {
            var orders = await _context.Orders.Where(m => m.BuyerEmail == BuyerEmail)
                .Include(inc => inc.orderItems).Include(inc => inc.deliveryMethod)
                .ToListAsync();
            var result = _mapper.Map<IReadOnlyList<OrderToReturnDTO>>(orders);
            result = result.OrderByDescending(m => m.Id).ToList();
            return result;
        }

        public async Task<IReadOnlyList<DeliveryMethod>> GetDeliveryMethodAsync()
        => await _context.DeliveryMethods.AsNoTracking().ToListAsync();

        public async Task<OrderToReturnDTO> GetOrderByIdAsync(int Id, string BuyerEmail)
        {
            var order = await _context.Orders.Where(m => m.Id == Id && m.BuyerEmail == BuyerEmail)
                  .Include(inc => inc.orderItems).Include(inc => inc.deliveryMethod)
                  .FirstOrDefaultAsync();
            var result = _mapper.Map<OrderToReturnDTO>(order);
            return result;
        }
    }
}
