using Kiosco;
using ApiTurnos.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization; 
using ApiTurnos.Hubs;
namespace ApiTurnos.Controllers;
using Microsoft.AspNetCore.SignalR;
using ApiTurnos.Cache;
using ApiTurnos.Colas;

[ApiController]
[Route("api/turnos")]
[Authorize]
public class TurnosController : ControllerBase
{
    private readonly ServicioDeTurnos _servicio;
    private readonly IHubContext<TurnosHub> _hub;
    private readonly CacheDeTurnos _cache;
    private readonly ColaDeTareas _cola;

    public TurnosController(ServicioDeTurnos servicio, IHubContext<TurnosHub> hub, CacheDeTurnos cache, ColaDeTareas cola)
    {
        _servicio = servicio;
        _hub = hub;
         _cache = cache;
         _cola = cola;
         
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
public async Task<ActionResult<TurnoDto>> Tomar([FromBody] TomarTurnoRequest peticion)
{
    Turno turno = _servicio.TomarTurno(peticion.SedeId);
    await _cache.InvalidarAsync();
    return Created($"/api/turnos/{turno.NumeroTurno}", ADto(turno));
}
//--------------------------------------------------------------------------------------------
    [HttpGet]
    public async Task<ActionResult<List<TurnoDto>>> Listar()
    {
        return Ok(await _cache.ObtenerListaAsync());
    }

    [HttpPost("{numero}/atender")]
    public async Task<IActionResult> Atender(int numero)
    {
        _servicio.AtenderTurno(numero);
        await _cache.InvalidarAsync();
        await _cola.EncolarAsync(new TareaDeAuditoria(numero, "Atender", DateTime.Now));
        return NoContent();
    }

    [HttpPost("{numero}/cancelar")]
    public async Task<IActionResult> Cancelar(int numero, [FromBody] CancelarTurnoRequest peticion)
    {
        _servicio.CancelarTurno(numero, peticion.Motivo);
        await _cache.InvalidarAsync();
        await _cola.EncolarAsync(new TareaDeAuditoria(numero, "Cancelar", DateTime.Now));
        return NoContent();
    }
        [HttpPost("{numero}/llamar")]
    public async Task<IActionResult> Llamar(int numero)
    {
        _servicio.LlamarTurno(numero);
        await _hub.Clients.All.SendAsync("TurnoLlamado", numero);
        await _cache.InvalidarAsync();
        await _cola.EncolarAsync(new TareaDeAuditoria(numero, "Llamar", DateTime.Now));
        return NoContent();
    }

    
}