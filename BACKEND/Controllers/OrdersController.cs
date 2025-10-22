using BACKEND.DTO;
using BACKEND.Models;
using BACKEND.Services;
using BACKEND.Validators;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BACKEND.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private IValidator<OrderInsertDTO> _orderInsertValidator;

        private IValidator<OrderUpdateDTO> _orderUpdateValidator;

        private IOrderService _orderService;

        public OrdersController(ElgueroContext context,
            IValidator<OrderInsertDTO> orderInsertValidator, 
            IValidator<OrderUpdateDTO> orderUpdateValidator,
            IOrderService orderService
            )
        {
            _orderInsertValidator = orderInsertValidator;
            _orderUpdateValidator = orderUpdateValidator;
            _orderService = orderService;
        }
        [HttpGet]
        public async Task<IEnumerable<OrderDTO>> GetOrders()
        {
            return await _orderService.GetOrders();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<OrderDTO>> GetByID(int id)
        {
            var orderDTO = await _orderService.GetByID(id);

            return orderDTO == null ? NotFound() : Ok(orderDTO);

            
        }


        [HttpPost]

        public async Task<ActionResult<OrderDTO>> Add(OrderInsertDTO orderInsertDTO)
        {

            var validationResult = await _orderInsertValidator.ValidateAsync(orderInsertDTO);

            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }

           var orderDTO = await _orderService.Add(orderInsertDTO);

           
            return CreatedAtAction(nameof(GetByID), new { id = orderDTO.Id }, orderDTO);
        }

        [HttpPut("{id}")]

        public async Task<ActionResult<OrderDTO>> Update(int id, OrderUpdateDTO orderUpdateDTO)
        {
           

            var validationResult = await _orderUpdateValidator.ValidateAsync(orderUpdateDTO);

            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }

            var orderDTO = await _orderService.Update(id, orderUpdateDTO);

            return orderDTO == null ? NotFound() : Ok(orderDTO) ;
        }

        [HttpDelete("{id}")]

        public async Task<ActionResult<OrderDTO>> Delete(int id)
        {
            var orderDTO = await _orderService.Delete(id);


            return orderDTO == null ? NotFound() : Ok(orderDTO);
        }

    }

        
}
