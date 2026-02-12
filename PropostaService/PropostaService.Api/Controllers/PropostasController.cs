using Microsoft.AspNetCore.Mvc;
using PropostaService.Core.Application;

namespace PropostaService.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PropostasController : ControllerBase
    {
        private readonly IPropostaAppService _appService;

        public PropostasController(IPropostaAppService appService)
        {
            _appService = appService;
        }

        [HttpPost]
        public async Task<IActionResult> Criar([FromBody] CriarPropostaRequest request)
        {
            var response = await _appService.CriarAsync(request);
            return CreatedAtAction(nameof(ObterPorId), new { id = response.Id }, response);
        }

        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            var response = await _appService.ListarTodasAsync();
            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObterPorId(Guid id)
        {
            var response = await _appService.ObterPorIdAsync(id);
            if (response == null) return NotFound();
            return Ok(response);
        }

        [HttpPatch("{id}/aprovar")]
        public async Task<IActionResult> Aprovar(Guid id)
        {
            try
            {
                await _appService.AprovarAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException) { return NotFound(); }
            catch (InvalidOperationException ex) { return BadRequest(ex.Message); }
        }

        [HttpPatch("{id}/rejeitar")]
        public async Task<IActionResult> Rejeitar(Guid id)
        {
            try
            {
                await _appService.RejeitarAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException) { return NotFound(); }
            catch (InvalidOperationException ex) { return BadRequest(ex.Message); }
        }
    }
}
