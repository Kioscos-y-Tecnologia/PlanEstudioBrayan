using Microsoft.AspNetCore.SignalR;
using Microsoft.AspNetCore.Authorization;

namespace ApiTurnos.Hubs;

[Authorize] 
public class TurnosHub : Hub
{
}