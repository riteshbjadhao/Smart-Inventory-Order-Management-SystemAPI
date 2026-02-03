using Microsoft.AspNetCore.Mvc;
using Smart_Inventory___Order_Management_SystemAPI_feb_2026.Repository.Interfaces;

namespace Smart_Inventory___Order_Management_SystemAPI_feb_2026.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CatagoryController : Controller
    {
        private readonly ICatagoryRepository _catagoryRepository;
        public CatagoryController(ICatagoryRepository catagoryRepository)
        {
            _catagoryRepository = catagoryRepository;
        }
        [HttpGet]
        public IActionResult GetAllCatagories()
        {
            var catagories = _catagoryRepository.GetAllCatagories();
            return Ok(catagories);
        }
        [HttpGet]
        [Route("{id}")]
        public IActionResult GetCatagoryById(int id)
        {
            var catagory = _catagoryRepository.GetCatagoryId(id);
            if (catagory == null)
            {
                return NotFound();
            }
            return Ok(catagory);
        }
        [HttpPost]
        public IActionResult CreateCatagory([FromBody] Models.Catagory catagory)
        {
            if (catagory == null)
            {
                return BadRequest();
            }
            _catagoryRepository.Add(catagory);
            return CreatedAtAction(nameof(GetCatagoryById), new { id = catagory.CatagoryId }, catagory);

        }
        [HttpPut]
        [Route("{id}")]
        public IActionResult UpdateCatagory(int id, [FromBody] Models.Catagory catagory)
        {
            if (catagory == null || catagory.CatagoryId != id)
            {
                return BadRequest();
            }
            var existingCatagory = _catagoryRepository.GetCatagoryId(id);
            if (existingCatagory == null)
            {
                return NotFound();
            }
            _catagoryRepository.Update(catagory);
            return NoContent();
        }
        [HttpPost]
        [Route("{id}")]
        public IActionResult DeleteCatagory(int id)
        {
            var existingCatagory = _catagoryRepository.GetCatagoryId(id);
            if (existingCatagory == null)
            {
                return NotFound();
            }
            //_catagoryRepository.Delete(id);
            return NoContent();
        }

    }


}
