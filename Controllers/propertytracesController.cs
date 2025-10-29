using Microsoft.AspNetCore.Mvc;
using MillionRealEstate.Models;
using MillionRealEstate.Services;

namespace MillionRealEstate.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PropertyTracesController : ControllerBase
    {
        private readonly PropertyTraceService _propertyTraceService;

        public PropertyTracesController(PropertyTraceService propertyTraceService)
        {
            _propertyTraceService = propertyTraceService;
        }

        // 🔹 GET: api/propertytraces
        [HttpGet]
        public async Task<IActionResult> GetAll() =>
            Ok(await _propertyTraceService.GetAllAsync());

        // 🔹 GET: api/propertytraces/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var trace = await _propertyTraceService.GetByIdAsync(id);
            return trace is null ? NotFound() : Ok(trace);
        }

        // 🔹 GET: api/propertytraces/property/{idProperty}
        [HttpGet("property/{idProperty}")]
        public async Task<IActionResult> GetByPropertyId(string idProperty) =>
            Ok(await _propertyTraceService.GetByPropertyIdAsync(idProperty));

        // 🔹 GET: api/propertytraces/property/{idProperty}/history
        [HttpGet("property/{idProperty}/history")]
        public async Task<IActionResult> GetSalesHistory(string idProperty) =>
            Ok(await _propertyTraceService.GetSalesHistoryAsync(idProperty));

        // 🔹 GET: api/propertytraces/property/{idProperty}/totaltax
        [HttpGet("property/{idProperty}/totaltax")]
        public async Task<IActionResult> GetTotalTax(string idProperty)
        {
            var totalTax = await _propertyTraceService.GetTotalTaxByPropertyAsync(idProperty);
            return Ok(new { IdProperty = idProperty, TotalTax = totalTax });
        }

        // 🔹 GET: api/propertytraces/property/{idProperty}/totalvalue
        [HttpGet("property/{idProperty}/totalvalue")]
        public async Task<IActionResult> GetTotalValue(string idProperty)
        {
            var totalValue = await _propertyTraceService.GetTotalValueByPropertyAsync(idProperty);
            return Ok(new { IdProperty = idProperty, TotalValue = totalValue });
        }

        // 🔹 POST: api/propertytraces
        [HttpPost]
        public async Task<IActionResult> Create(PropertyTrace trace)
        {
            var created = await _propertyTraceService.CreateAsync(trace);
            return CreatedAtAction(nameof(GetById), new { id = created.IdPropertyTrace }, created);
        }

        // 🔹 PUT: api/propertytraces/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, PropertyTrace updatedTrace)
        {
            var existing = await _propertyTraceService.GetByIdAsync(id);
            if (existing is null)
                return NotFound();

            updatedTrace.IdPropertyTrace = id;
            await _propertyTraceService.UpdateAsync(id, updatedTrace);
            return NoContent();
        }

        // 🔹 DELETE: api/propertytraces/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var existing = await _propertyTraceService.GetByIdAsync(id);
            if (existing is null)
                return NotFound();

            await _propertyTraceService.DeleteAsync(id);
            return NoContent();
        }
    }
}