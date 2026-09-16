using Kiosco;
using ApiTurnos.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization; 
namespace ApiTurnos.Controllers;

[ApiController]
[Route("api/turnos")]
[Authorize]
public class TurnosController : ControllerBase
{
    private readonly ServicioDeTurnos _servicio;

    public TurnosController(ServicioDeTurnos servicio)
    {
        _servicio = servicio;
    }
    private static TurnoDto ADto(Turno turno)
    {
        return new TurnoDto(
            turno.NumeroTurno,
            turno.HoraLlamado,
            turno.Estado.ToString(),
            turno.MotivoCancelacion);
    }
    [HttpPost]
    public ActionResult<TurnoDto> Tomar()
    {
        Turno turno = _servicio.TomarTurno();
        return Created($"/api/turnos/{turno.NumeroTurno}", ADto(turno));
    }

    [HttpGet]
    public ActionResult<List<TurnoDto>> Listar()
    {
        List<Turno> turnos = _servicio.ListarTurnos();
        return Ok(turnos.Select(ADto).ToList());
    }
    [HttpPost("{numero}/llamar")]
    public IActionResult Llamar(int numero)
    {
        _servicio.LlamarTurno(numero);
        return NoContent();
    }

    [HttpPost("{numero}/atender")]
    public IActionResult Atender(int numero)
    {
        _servicio.AtenderTurno(numero);
        return NoContent();
    }

    [HttpPost("{numero}/cancelar")]
    public IActionResult Cancelar(int numero, [FromBody] CancelarTurnoRequest peticion)
    {
        _servicio.CancelarTurno(numero, peticion.Motivo);
        return NoContent();
    }
}