using Api11792.Models;
using Api11792.Services;
using Microsoft.AspNetCore.Mvc;

namespace Api11792.Controllers;

[ApiController]
[Route("usuarios")]
public class Usuarios11792Controller : ControllerBase
{
    private readonly Alias11792Service _service;

    public Usuarios11792Controller(Alias11792Service service)
    {
        _service = service;
    }

    /// <summary>
    /// Genera alias únicos: primera letra del nombre + primer apellido + número incremental de 3 dígitos.
    /// </summary>
    [HttpPost("alias")]
    [Produces("application/json")]
    public ActionResult<Alias11792Response> PostAlias([FromBody] Nombres11792Request request)
    {
        try
        {
            if (request == null || request.Nombres == null || request.Nombres.Count == 0)
                return BadRequest(new { error = "Debe enviar un JSON con el arreglo 'nombres'." });

            var alias = _service.GenerarAliases(request.Nombres);
            return Ok(new Alias11792Response { Alias = alias });
        }
        catch (ArgumentException ex)
        {
            // 400 para validaciones (ej: menos de 2 palabras)
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            // 500 para imprevistos
            return StatusCode(500, new { error = "Error interno.", detalle = ex.Message });
        }
    }
}
