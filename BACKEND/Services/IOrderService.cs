using BACKEND.DTO;
using Microsoft.AspNetCore.Mvc;

namespace BACKEND.Services
{
    public interface IOrderService
    {
        Task<IEnumerable<OrderDTO>> GetOrders();
        Task<OrderDTO> GetByID(int id);
        Task<OrderDTO> Add(OrderInsertDTO orderInsertDTO);

        Task<OrderDTO> Update(int id, OrderUpdateDTO orderUpdateDTO);

        Task<OrderDTO> Delete(int id);
            }
}
