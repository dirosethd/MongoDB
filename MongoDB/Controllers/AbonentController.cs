using Microsoft.AspNetCore.Mvc;
using MongoDB.Models;
using MongoDB.Services;

namespace MongoDB.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AbonentController : ControllerBase
    {
        private readonly AbonentService _service;

        public AbonentController(AbonentService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<Abonent>>> Get() =>
            await _service.GetAsync();

        [HttpGet("{id:length(24)}")]
        public async Task<ActionResult<Abonent>> Get(string id)
        {
            var abonent = await _service.GetAsync(id);

            if (abonent == null)
                return NotFound();

            return abonent;
        }

        [HttpPost]
        public async Task<IActionResult> Post(Abonent abonent)
        {
            await _service.CreateAsync(abonent);

            return CreatedAtAction(nameof(Get),
                new { id = abonent.Id }, abonent);
        }

        [HttpPut("{id:length(24)}")]
        public async Task<IActionResult> Update(string id, Abonent abonent)
        {
            var old = await _service.GetAsync(id);

            if (old == null)
                return NotFound();

            abonent.Id = old.Id;

            await _service.UpdateAsync(id, abonent);

            return NoContent();
        }

        [HttpDelete("{id:length(24)}")]
        public async Task<IActionResult> Delete(string id)
        {
            var abonent = await _service.GetAsync(id);

            if (abonent == null)
                return NotFound();

            await _service.RemoveAsync(id);

            return NoContent();
        }

        [HttpGet("search/name/{lastName}")]
        public async Task<ActionResult<List<Abonent>>> SearchByName(string lastName)
        {
            return await _service.SearchByName(lastName);
        }

        [HttpGet("search/phone/{phone}")]
        public async Task<ActionResult<Abonent>> SearchByPhone(string phone)
        {
            var abonent = await _service.SearchByPhone(phone);

            if (abonent == null)
                return NotFound();

            return abonent;
        }
    }
}