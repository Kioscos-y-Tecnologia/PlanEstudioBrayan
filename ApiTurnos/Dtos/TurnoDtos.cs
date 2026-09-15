namespace ApiTurnos.Dtos;

public record TurnoDto(int NumeroTurno, DateTime? HoraLlamado, string Estado, string? MotivoCancelacion);

public record CancelarTurnoRequest(string Motivo);