using AplicandoConhecimento.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace AplicandoConhecimento.API.Controllers
{
    [ApiController]
    [Route("api/vendas")]
    public class VendasController : ControllerBase
    {
        private readonly RelatorioJuniorService _juniorService;
        private readonly RelatorioSeniorService _seniorService;

        public VendasController(RelatorioJuniorService junior, RelatorioSeniorService senior)
        {
            _juniorService = junior;
            _seniorService = senior;
        }

        [HttpGet("junior/relatorio")]
        public async Task<IActionResult> GetRelatorioJunior()
        {
            // Vai demorar, travar e gastar muita CPU/RAM
            var result = await _juniorService.GerarRelatorioLento();
            return Ok(new { message = "Relatório Junior Gerado", qtd = result.Count, dados = result.Take(10) });
        }

        [HttpGet("senior/relatorio")]
        public async Task<IActionResult> GetRelatorioSenior()
        {
            // Vai ser quase instantâneo
            var result = await _seniorService.GerarRelatorioRapido();
            return Ok(new { message = "Relatório Senior Gerado", qtd = result.Count, dados = result.Take(10) });
        }
    }
}
