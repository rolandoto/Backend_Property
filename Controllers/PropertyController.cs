using Microsoft.AspNetCore.Mvc;
using MillionRealEstate.Models;
using MillionRealEstate.Services;

namespace MillionRealEstate.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PropertyController : ControllerBase
    {
        private readonly PropertyService _propertyService;

        public PropertyController(PropertyService propertyService)
        {
            _propertyService = propertyService;
        }

        // ✅ Obtener todas las propiedades
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var properties = await _propertyService.GetAllFullAsync();
            return Ok(properties);
        }

        // ✅ Obtener propiedad por ID (con dueño, imágenes y trazas)
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var property = await _propertyService.GetByIdAsync(id);
            if (property is null)
                return NotFound(new { message = "Propiedad no encontrada." });

            return Ok(property);
        }

        // ✅ Crear una nueva propiedad
        [HttpPost]
        public async Task<IActionResult> Create(Property property)
        {
            await _propertyService.CreateAsync(property);
            return CreatedAtAction(nameof(GetById), new { id = property.IdProperty }, property);
        }
       [HttpGet("filter")]
        public async Task<IActionResult> Filter(
            [FromQuery] string? search,
            [FromQuery] decimal? minPrice,
            [FromQuery] decimal? maxPrice)
        {
            var result = await _propertyService.SearchPropertiesAsync(search, minPrice, maxPrice);
            return Ok(result);
        }

    }
}
