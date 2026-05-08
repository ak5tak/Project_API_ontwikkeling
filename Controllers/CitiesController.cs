using Microsoft.AspNetCore.Mvc;
using Project_API_ontwikkeling.Models;
using Project_API_ontwikkeling.Services.Interfaces;

namespace Project_API_ontwikkeling.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CitiesController : ControllerBase
    {
        private readonly ICityService _cityService;

        public CitiesController(ICityService cityService)
        {
            _cityService = cityService;
        }

        [HttpGet]
        public async Task<ActionResult<List<City>>> GetAllCities()
        {
            var cities = await _cityService.GetAllCities();
            return Ok(cities);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult> GetCity(int id)
        {
            var city = await _cityService.GetCity(id);
            return city != null ? Ok(city) : NotFound();
        }

        [HttpPost]
        public async Task<ActionResult> CreateCity(City city) 
        {
            await _cityService.CreateCity(city);
            return CreatedAtAction(nameof(GetCity), new { id = city.Id }, city);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<City>> UpdateCity(int id, City city)
        {
            var updatedCity = await _cityService.UpdateCity(id, city);
            return updatedCity != null ? Ok(updatedCity) : NotFound();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteCity(int id)
        {
            var city = await _cityService.GetCity(id);

            if (city == null)
            {
                return NotFound();
            }

            await _cityService.DeleteCity(id);
            return NoContent();
        }
    }
}
