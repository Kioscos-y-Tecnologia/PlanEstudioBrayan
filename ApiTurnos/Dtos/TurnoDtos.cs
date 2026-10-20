namespace ApiTurnos.Dtos;

public record TurnoDto(int NumeroTurno, DateTime? HoraLlamado, string Estado, string? MotivoCancelacion);

public record CancelarTurnoRequest(string Motivo);

public record LoginRequest(string Usuario, string Clave);

public record TokenResponse(string Token, DateTime Expira);

public record TomarTurnoRequest(int SedeId);