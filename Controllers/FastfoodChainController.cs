using Microsoft.AspNetCore.Mvc;
using Project_API_ontwikkeling.Models;
using Project_API_ontwikkeling.Services.Interfaces;

namespace Project_API_ontwikkeling.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FastfoodChainsController : ControllerBase
    {
        private readonly IFastfoodChainService _fastfoodChainService;

        public FastfoodChainsController(IFastfoodChainService fastfoodChainService)
        {
            _fastfoodChainService = fastfoodChainService;
        }

        [HttpGet]
        public async Task<ActionResult<List<FastfoodChain>>> GetAllFastfoodChains()
        {
            var fastfoodChains = await _fastfoodChainService.GetAllFastfoodChains();
            return Ok(fastfoodChains);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<FastfoodChain>> GetFastfoodChain(int id)
        {
            var fastfoodChain = await _fastfoodChainService.GetFastfoodChain(id);
            return fastfoodChain != null ? Ok(fastfoodChain) : NotFound();
        }

        [HttpPost]
        public async Task<ActionResult> CreateFastfoodChain(FastfoodChain fastfoodChain)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            await _fastfoodChainService.CreateFastfoodChain(fastfoodChain);
            return CreatedAtAction(nameof(GetFastfoodChain), new { id = fastfoodChain.Id }, fastfoodChain);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateFastfoodChain(int id, FastfoodChain fastfoodChain)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var updatedFastfoodChain = await _fastfoodChainService.UpdateFastfoodChain(id, fastfoodChain);

            if (updatedFastfoodChain == null)
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteFastfoodChain(int id)
        {
            var fastfoodChain = await _fastfoodChainService.GetFastfoodChain(id);

            if (fastfoodChain == null)
            {
                return NotFound();
            }

            await _fastfoodChainService.DeleteFastfoodChain(id);
            return NoContent();
        }
    }
}
