namespace ApiTurnos.Colas;

public class TrabajadorDeAuditoria : BackgroundService
{
private readonly ColaDeTareas _cola;

public TrabajadorDeAuditoria(ColaDeTareas cola)
{
    _cola = cola;
}

    protected override async Task ExecuteAsync(CancellationToken cancelacion)
    {
        await foreach (TareaDeAuditoria tarea in _cola.LeerAsync(cancelacion))
        {
            string linea = $"{tarea.Momento:yyyy-MM-dd HH:mm:ss} | turno {tarea.NumeroTurno} | {tarea.Accion}";
            await File.AppendAllTextAsync("auditoria.log", linea + Environment.NewLine, cancelacion);
        }
    }
}