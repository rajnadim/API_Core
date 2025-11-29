using API_Core.BAL;
using API_Core.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API_Core.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VendorController : ControllerBase
    {
        private readonly IVendorService _service;
        public VendorController(IVendorService service) => _service = service;

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _service.GetAll());

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id) => Ok(await _service.Get(id));

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Vendor model) => Ok(await _service.Create(model));

        [HttpPut]
        public async Task<IActionResult> Update(Vendor model) => Ok(await _service.Update(model));

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id) => Ok(await _service.Delete(id));
    }
}
