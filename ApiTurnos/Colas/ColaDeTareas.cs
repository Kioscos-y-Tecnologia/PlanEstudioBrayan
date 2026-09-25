using System.Threading.Channels;

namespace ApiTurnos.Colas;

public class ColaDeTareas
{
    private readonly Channel<TareaDeAuditoria> _canal = Channel.CreateUnbounded<TareaDeAuditoria>();

    public async Task EncolarAsync(TareaDeAuditoria tarea)
    {
        await _canal.Writer.WriteAsync(tarea);
    }

    public IAsyncEnumerable<TareaDeAuditoria> LeerAsync(CancellationToken cancelacion)
    {
        return _canal.Reader.ReadAllAsync(cancelacion);
    }
}