using Microsoft.AspNetCore.Mvc;
using ContratacaoService.Core.Application;

namespace ContratacaoService.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContratacoesController : ControllerBase
    {
        private readonly IContratacaoAppService _appService;

        public ContratacoesController(IContratacaoAppService appService)
        {
            _appService = appService;
        }

        [HttpPost]
        public async Task<IActionResult> Contratar([FromBody] ContratarRequest request)
        {
            try
            {
                var response = await _appService.ContratarAsync(request);
                return Ok(response);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erro interno ao processar contratação.", detail = ex.Message });
            }
        }
    }
}
