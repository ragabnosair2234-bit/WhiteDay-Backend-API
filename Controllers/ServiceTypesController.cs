using Microsoft.AspNetCore.Mvc;
using WhiteDay.Api.Models;
using WhiteDay.Api.Repositories;

namespace WhiteDay.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ServiceTypesController : ControllerBase
    {
        private readonly ServiceTypeRepository _repository;

        public ServiceTypesController(ServiceTypeRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var types = await _repository.GetAllAsync();
                return Ok(types);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var type = await _repository.GetByIdAsync(id);
                if (type == null) return NotFound();
                return Ok(type);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ServiceType serviceType)
        {
            try
            {
                await _repository.CreateAsync(serviceType);
                return Ok(serviceType);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] ServiceType serviceType)
        {
            try
            {
                await _repository.UpdateAsync(serviceType);
                return Ok(serviceType);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _repository.DeleteAsync(id);
                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
