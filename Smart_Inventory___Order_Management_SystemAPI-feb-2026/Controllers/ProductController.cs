using Microsoft.AspNetCore.Mvc;
using Smart_Inventory___Order_Management_SystemAPI_feb_2026.Repository.Interfaces;

namespace Smart_Inventory___Order_Management_SystemAPI_feb_2026.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : Controller
    {
        private readonly IProductRepository _productRepository;

        public ProductController(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }
        [HttpGet]
        public IActionResult GetAllProducts()
        {
            var products = _productRepository.GetAllProducts();
            return Ok(products);
        }
        [HttpGet]
        [Route("{id}")]
        public IActionResult GetProductById(int id)
        {
            var product = _productRepository.GetProductById(id);
            if (product == null)
            {
                return NotFound();
            }
            return Ok(product);
        }
        [HttpDelete]
        [Route("{id}")]
        public IActionResult DeleteProduct(int id)
        {
            var existingProduct = _productRepository.GetProductById(id);
            if (existingProduct == null)
            {
                return NotFound();
            }
            //_productRepository.Delete(id);
            return NoContent();
        }
        [HttpPost]
        public IActionResult CreateProduct([FromBody] Models.Product product)
        {
            if (product == null)
            {
                return BadRequest();
            }
            _productRepository.Add(product);
            return CreatedAtAction(nameof(GetProductById), new { id = product.ProductId }, product);
        }
        [HttpPut]
        [Route("{id}")]
        public IActionResult UpdateProduct(int id, [FromBody] Models.Product product)
        {
            if (product == null || product.ProductId != id)
            {
                return BadRequest();
            }
            var existingProduct = _productRepository.GetProductById(id);
            if (existingProduct == null)
            {
                return NotFound();
            }
            _productRepository.Update(product);
            return NoContent();
        }

    }

}
