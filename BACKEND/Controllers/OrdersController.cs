using BACKEND.DTO;
using BACKEND.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BACKEND.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private ElgueroContext _context;

        public OrdersController(ElgueroContext context)
        {
            _context = context;
        }

        [HttpGet("/flavors")]

        public async Task<IEnumerable<FlavorDTO>> GetFlavors()
        {
            return await _context.Flavors
                .Select(b => new FlavorDTO
                {
                    Id = b.FlavorId,
                    Name = b.Name,
                }).ToListAsync();
        }


        [HttpGet("/flavors/{id}")]
        public async Task<ActionResult<FlavorDTO>> GetByIDFlavors(int id)
        {
            var flavor = await _context.Flavors.FindAsync(id);

            if (flavor == null)
            {
                return NotFound();
            }

            var flavorDTO = new FlavorDTO
            {
                Id = flavor.FlavorId
                , Name = flavor.Name
            };

            return Ok(flavorDTO);
        }

        [HttpGet]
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

        [HttpGet("{id}")]
        public async Task<ActionResult<OrderDTO>> GetByID(int id)
        {
            var order = await _context.Orders.FindAsync(id);

            if (order == null)
            {
                return NotFound();
            }

            var orderDTO = new OrderDTO
            {
                Id = order.Id,
                CustomerName = order.CustomerName,
                OrderDate = order.OrderDate,
                quantity = order.quantity,
                FlavorId = order.FlavorId
            };

            return Ok(orderDTO);
        }


        [HttpPost]

        public async Task<ActionResult<OrderDTO>> Add(OrderInsertDTO orderInsertDTO)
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
            return CreatedAtAction(nameof(GetByID), new { id = order.Id }, orderDTO);
        }

        [HttpPut("{id}")]

        public async Task<ActionResult<OrderDTO>> Update(int id, OrderUpdateDTO orderUpdateDTO)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                return NotFound();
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

            return(Ok(orderDTO));
        }

        [HttpDelete("{id}")]

        public async Task<ActionResult> Delete(int id)
        {
            var order = _context.Orders.Find(id);

            if (order == null) { 
               return NotFound();
            }

             _context.Orders.Remove(order);

            await _context.SaveChangesAsync();

            return Ok();
        }

    }

        
}
