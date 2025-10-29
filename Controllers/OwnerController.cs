using Microsoft.AspNetCore.Mvc;
using MillionRealEstate.Models;
using MillionRealEstate.Services;

namespace MillionRealEstate.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OwnerController : ControllerBase
    {
        private readonly OwnerService _ownerService;

        public OwnerController(OwnerService ownerService)
        {
            _ownerService = ownerService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() =>
            Ok(await _ownerService.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var owner = await _ownerService.GetByIdAsync(id);
            return owner is null ? NotFound() : Ok(owner);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Owner owner)
        {
            await _ownerService.CreateAsync(owner);
            return CreatedAtAction(nameof(GetById), new { id = owner.IdOwner }, owner);
        }
    }
}
