using Microsoft.AspNetCore.Mvc;
using Smart_Inventory___Order_Management_SystemAPI_feb_2026.Models;
using Smart_Inventory___Order_Management_SystemAPI_feb_2026.Repository.Interfaces;

namespace Smart_Inventory___Order_Management_SystemAPI_feb_2026.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderItemController : Controller
    {
        private readonly IOrderItemRepository _orderItemRepository;

        public OrderItemController(IOrderItemRepository orderItemRepository)
        {
            _orderItemRepository = orderItemRepository;
        }

        [HttpGet]
        public IActionResult GetAllOrderItems()
        {
            var orderItems = _orderItemRepository.GetAllOrderItems();
            return Ok(orderItems);

        }

        [HttpGet]

        [Route("{id}")]

        public IActionResult GetOrderItemById(int id)
        {
            var orderItem = _orderItemRepository.GetOrderItemById(id);
            if (orderItem == null)
            {
                return NotFound();
            }
            return Ok(orderItem);
        }

        [HttpPost]

        public IActionResult CreateOrderItem([FromBody] OrderItems orderItem)
        {
            if (orderItem == null)
            {
                return BadRequest();
            }
            _orderItemRepository.Add(orderItem);
            return CreatedAtAction(nameof(GetOrderItemById), new { id = orderItem.Id }, orderItem);
        }

        [HttpPut]
        [Route("{id}")]
        public IActionResult UpdateOrderItem(int id, [FromBody] OrderItems orderItem)
        {
            if (orderItem == null || orderItem.Id != id)
            {
                return BadRequest();
            }
            var existingOrderItem = _orderItemRepository.GetOrderItemById(id);
            if (existingOrderItem == null)
            {
                return NotFound();
            }
            _orderItemRepository.Update(orderItem);
            return NoContent();
        }

        [HttpDelete]
        [Route("{id}")]
        public IActionResult DeleteOrderItem(int id)
        {
            var existingOrderItem = _orderItemRepository.GetOrderItemById(id);
            if (existingOrderItem == null)
            {
                return NotFound();
            }
           // _orderItemRepository.Delete(id);
            return NoContent();
        }

    }
}
