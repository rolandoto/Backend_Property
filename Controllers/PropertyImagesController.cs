using Microsoft.AspNetCore.Mvc;
using MillionRealEstate.Models;
using MillionRealEstate.Services;

namespace MillionRealEstate.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PropertyImagesController : ControllerBase
    {
        private readonly PropertyImageService _propertyImageService;

        public PropertyImagesController(PropertyImageService propertyImageService)
        {
            _propertyImageService = propertyImageService;
        }

        // 🔹 GET: api/propertyimages
        [HttpGet]
        public async Task<IActionResult> GetAll() =>
            Ok(await _propertyImageService.GetAllAsync());

        // 🔹 GET: api/propertyimages/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var image = await _propertyImageService.GetByIdAsync(id);
            return image is null ? NotFound() : Ok(image);
        }

        // 🔹 POST: api/propertyimages
        [HttpPost]
        public async Task<IActionResult> Create(PropertyImage image)
        {
            await _propertyImageService.CreateAsync(image);
            return CreatedAtAction(nameof(GetById), new { id = image.IdPropertyImage }, image);
        }

        // 🔹 PUT: api/propertyimages/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, PropertyImage updatedImage)
        {
            var existing = await _propertyImageService.GetByIdAsync(id);
            if (existing is null)
                return NotFound();

            updatedImage.IdPropertyImage = id;
            await _propertyImageService.UpdateAsync(id, updatedImage);
            return NoContent();
        }

        // 🔹 DELETE: api/propertyimages/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var existing = await _propertyImageService.GetByIdAsync(id);
            if (existing is null)
                return NotFound();

            await _propertyImageService.DeleteAsync(id);
            return NoContent();
        }
    }
}
