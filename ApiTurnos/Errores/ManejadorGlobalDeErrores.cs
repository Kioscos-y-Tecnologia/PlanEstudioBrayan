using Kiosco;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace ApiTurnos.Errores;

public class ManejadorGlobalDeErrores : IExceptionHandler
{
    public async ValueTask<bool>TryHandleAsync(
      HttpContext contexto,
      Exception excepcion,
      CancellationToken cancelacion)
    {
        int codigo = excepcion switch
        {
            TurnoNoEncontradoException => StatusCodes.Status404NotFound,
            ArgumentException => StatusCodes.Status400BadRequest,
            InvalidOperationException => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status500InternalServerError
        };
        ProblemDetails problema = new ProblemDetails
        {
            Status = codigo,
            Title = codigo == StatusCodes.Status500InternalServerError
            ? "Ocurrio un error inesperado."
            : excepcion.Message
        };
       contexto.Response.StatusCode = codigo;
        await contexto.Response.WriteAsJsonAsync(problema, cancelacion);
        return true;
    }
} 