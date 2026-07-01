using Microsoft.AspNetCore.Mvc;
using MongoDB.Models;
using MongoDB.Services;

namespace MongoDB.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentController : ControllerBase
    {
        private readonly PaymentService _service;

        public PaymentController(PaymentService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<Payment>>> Get() =>
            await _service.GetAsync();

        [HttpGet("{id:length(24)}")]
        public async Task<ActionResult<Payment>> Get(string id)
        {
            var payment = await _service.GetAsync(id);

            if (payment == null)
                return NotFound();

            return payment;
        }

        [HttpPost]
        public async Task<IActionResult> Post(Payment payment)
        {
            await _service.CreateAsync(payment);

            return CreatedAtAction(nameof(Get),
                new { id = payment.Id }, payment);
        }

        [HttpPut("{id:length(24)}")]
        public async Task<IActionResult> Update(string id, Payment payment)
        {
            var old = await _service.GetAsync(id);

            if (old == null)
                return NotFound();

            payment.Id = old.Id;

            await _service.UpdateAsync(id, payment);

            return NoContent();
        }

        [HttpDelete("{id:length(24)}")]
        public async Task<IActionResult> Delete(string id)
        {
            var payment = await _service.GetAsync(id);

            if (payment == null)
                return NotFound();

            await _service.RemoveAsync(id);

            return NoContent();
        }

        [HttpGet("search/name/{lastName}")]
        public async Task<ActionResult<List<Payment>>> SearchByName(string lastName)
        {
            return await _service.SearchByName(lastName);
        }

        [HttpGet("search/phone/{phone}")]
        public async Task<ActionResult<List<Payment>>> SearchByPhone(string phone)
        {
            return await _service.SearchByPhone(phone);
        }

        [HttpGet("debtors")]
        public async Task<ActionResult<List<Payment>>> GetDebtors()
        {
            return await _service.GetDebtors();
        }
    }
}
