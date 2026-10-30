using Kiosco;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;
using ApiTurnos.Dtos;

namespace ApiTurnos.Cache;

public class CacheDeTurnos
{
    private const string Clave = "turnos:lista";
    private readonly IDistributedCache _cache;
    private readonly ServicioDeTurnos _servicio;

    public CacheDeTurnos(IDistributedCache cache, ServicioDeTurnos servicio)
{
    _cache = cache;
    _servicio = servicio;
}
    public async Task InvalidarAsync()
    {
        await _cache.RemoveAsync(Clave);
    }
     public async Task<List<TurnoDto>> ObtenerListaAsync()
    {
        string? guardado = await _cache.GetStringAsync(Clave);

        if (guardado != null)
            return JsonSerializer.Deserialize<List<TurnoDto>>(guardado)!;

        List<TurnoDto> lista = _servicio.ListarTurnos()
            .Select(t => new TurnoDto(t.NumeroTurno, t.HoraLlamado, t.Estado.ToString(), t.MotivoCancelacion))
            .ToList();

        await _cache.SetStringAsync(Clave, JsonSerializer.Serialize(lista),
            new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(30)
            });

        return lista;
    }
}