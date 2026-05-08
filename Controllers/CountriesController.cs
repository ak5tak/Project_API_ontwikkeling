using Microsoft.AspNetCore.Mvc;
using Project_API_ontwikkeling.Models;
using Project_API_ontwikkeling.Services.Interfaces;

namespace Project_API_ontwikkeling.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CountriesController : ControllerBase
    {
        private readonly ICountryService _countryService;

        public CountriesController(ICountryService countryService)
        {
            _countryService = countryService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Country>>> GetAllCountries()
        {
            var countries = await _countryService.GetAllCountries();
            return Ok(countries);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Country>> GetCountry(int id)
        {
            var country = await _countryService.GetCountry(id);
            return country != null ? Ok(country) : NotFound();
        }

        [HttpPost]
        public async Task<ActionResult> CreateCountry(Country country) 
        {
            await _countryService.CreateCountry(country);
            return CreatedAtAction(nameof(GetCountry), new { id = country.Id }, country);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Country>> UpdateCountry(int id, Country country)
        {
            var updatedCountry = await _countryService.UpdateCountry(id, country);
            return updatedCountry != null ? Ok(updatedCountry) : NotFound();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteCountry(int id)
        {
            var country = await _countryService.GetCountry(id);

            if (country == null)
            {
                return NotFound();
            }

            await _countryService.DeleteCountry(id);
            return NoContent();
        }
    }
}
