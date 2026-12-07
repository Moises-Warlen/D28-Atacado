using D28.Aplicacao.CasosDeUso.Sistema;
using D28.Aplicacao.DTOs.Sistema;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using D28.API.Configuracoes;

namespace D28.API.Controllers;

[ApiController]
[Route("api")]
[EnableRateLimiting(ConfiguracaoApi.PoliticaRateLimitGeral)]
public sealed class SistemaController(
    VerificarSaudeSistemaCasoDeUso verificarSaude,
    ObterRegrasComerciaisCasoDeUso obterRegrasComerciais,
    IHostEnvironment ambiente) : ControllerBase
{
    [HttpGet("saude")]
    [ProducesResponseType(typeof(StatusSistemaDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<StatusSistemaDto>> ObterSaude(CancellationToken cancellationToken)
    {
        var resultado = await verificarSaude.ExecutarAsync(ambiente.EnvironmentName, cancellationToken);
        return Ok(resultado);
    }

    [HttpGet("regras-comerciais")]
    [ProducesResponseType(typeof(RegrasComerciaisDto), StatusCodes.Status200OK)]
    public ActionResult<RegrasComerciaisDto> ObterRegrasComerciais()
    {
        return Ok(obterRegrasComerciais.Executar());
    }
}
