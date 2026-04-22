using Microsoft.AspNetCore.Mvc;
using WhiteDay.Api.Models;
using WhiteDay.Api.Repositories;

namespace WhiteDay.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookingIncludesController : ControllerBase
    {
        private readonly BookingIncludesRepository _repository;

        public BookingIncludesController(BookingIncludesRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var items = await _repository.GetAllAsync();
                return Ok(items);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("booking/{bookingId}")]
        public async Task<IActionResult> GetByBookingId(int bookingId)
        {
            try
            {
                var items = await _repository.GetByBookingIdAsync(bookingId);
                return Ok(items);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("{bookingId}/{serviceId}")]
        public async Task<IActionResult> GetByCompositeKey(int bookingId, int serviceId)
        {
            try
            {
                var item = await _repository.GetByCompositeKeyAsync(bookingId, serviceId);
                if (item == null) return NotFound();
                return Ok(item);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] BookingIncludes item)
        {
            try
            {
                await _repository.CreateAsync(item);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] BookingIncludes item)
        {
            try
            {
                await _repository.UpdateAsync(item);
                return Ok(item);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpDelete("{bookingId}/{serviceId}")]
        public async Task<IActionResult> Delete(int bookingId, int serviceId)
        {
            try
            {
                await _repository.DeleteAsync(bookingId, serviceId);
                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
