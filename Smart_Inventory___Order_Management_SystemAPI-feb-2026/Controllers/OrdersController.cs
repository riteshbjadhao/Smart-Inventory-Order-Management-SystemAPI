using Microsoft.AspNetCore.Mvc;
using Smart_Inventory___Order_Management_SystemAPI_feb_2026.Models;
using Smart_Inventory___Order_Management_SystemAPI_feb_2026.Repository.Interfaces;

namespace Smart_Inventory___Order_Management_SystemAPI_feb_2026.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : Controller
    {
        private readonly IOrderRepository _orderRepository;

        public OrdersController(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }
        [HttpGet]
        public IActionResult GetAllOrders()
        {
            var orders = _orderRepository.GetAllOrders();
            return Ok(orders);
        }

        [HttpGet]
        [Route("{id}")]
        public IActionResult GetOrderById(int id)
        {
            var order = _orderRepository.GetOrderById(id);
            if (order == null)
            {
                return NotFound();
            }
            return Ok(order);
        }

        [HttpDelete]
        [Route("{id}")]
        public IActionResult DeleteOrder(int id)
        {
            var existingOrder = _orderRepository.GetOrderById(id);
            if (existingOrder == null)
            {
                return NotFound();
            }
            //_orderRepository.Delete(id);
            return NoContent();
        }

        [HttpPost]
        public IActionResult CreateOrder([FromBody] Order order)
        {
            if (order == null)
            {
                return BadRequest();
            }
            _orderRepository.Add(order);
            return CreatedAtAction(nameof(GetOrderById), new { id = order }, order);
        }
        [HttpPut]
        [Route("{id}")]
        public IActionResult UpdateOrder(int id, [FromBody] Order order)
        {
            if (order == null || order.Id != id)
            {
                return BadRequest();
            }
            var existingOrder = _orderRepository.GetOrderById(id);
            if (existingOrder == null)
            {
                return NotFound();
            }
            _orderRepository.Update(order);
            return NoContent();
        }
    }
}
