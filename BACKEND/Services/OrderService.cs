using BACKEND.DTO;
using BACKEND.Models;
using Microsoft.EntityFrameworkCore;

namespace BACKEND.Services
{
    public class OrderService : IOrderService
    {
        private ElgueroContext _context;


        public OrderService(ElgueroContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<OrderDTO>> GetOrders()
        {
            return await _context.Orders
                .Select(b => new OrderDTO
                {
                    Id = b.Id,
                    CustomerName = b.CustomerName,
                    OrderDate = b.OrderDate,
                    quantity = b.quantity,
                    FlavorId = b.FlavorId
                }).ToListAsync();
        }
         public async Task<OrderDTO> GetByID(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null) return null;
            return new OrderDTO { 
                Id = order.Id, 
                CustomerName = order.CustomerName, 
                OrderDate = order.OrderDate, 
                quantity = order.quantity, 
                FlavorId = order.FlavorId 
            };
        }  
        public async Task<OrderDTO> Add(OrderInsertDTO orderInsertDTO)
        {
            var order = new Order()
            {
                CustomerName = orderInsertDTO.CustomerName,
                OrderDate = DateTime.Now,
                FlavorId = orderInsertDTO.FlavorId,
                quantity = orderInsertDTO.quantity,
            };

            await _context.Orders.AddAsync(order);
            await _context.SaveChangesAsync();

            var orderDTO = new OrderDTO()
            {
                Id = order.Id,
                CustomerName = order.CustomerName,
                OrderDate = order.OrderDate,
                quantity = order.quantity,
                FlavorId = order.FlavorId
            };

            return orderDTO;
        }

        public async Task<OrderDTO> Delete(int id)
        {

            var order = await _context.Orders.FindAsync(id);

            if (order == null)
            {
                return null;
            }

            _context.Orders.Remove(order);

            await _context.SaveChangesAsync();

            var orderDto = new OrderDTO()
            {
                Id = order.Id,
                CustomerName = order.CustomerName,
                OrderDate = order.OrderDate,
                FlavorId = order.FlavorId,
                quantity = order.quantity
            };
            return orderDto;
        }


        public async Task<OrderDTO> Update(int id, OrderUpdateDTO orderUpdateDTO)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                return null;
            }
            order.CustomerName = orderUpdateDTO.CustomerName;
            order.OrderDate = DateTime.Now;
            order.quantity = orderUpdateDTO.quantity;
            order.FlavorId = orderUpdateDTO.FlavorId;

            await _context.SaveChangesAsync();

            var orderDTO = new OrderDTO()
            {
                Id = order.Id,
                CustomerName = order.CustomerName,
                OrderDate = order.OrderDate,
                quantity = order.quantity,
                FlavorId = order.FlavorId
            };
            return orderDTO;
        }
    }
}
