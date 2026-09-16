using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ApiTurnos.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Authorization;

namespace ApiTurnos.Controllers;

[ApiController]
[Route("api/auth")]

public class AuthController : ControllerBase
{
    private readonly IConfiguration _configuracion;

    public AuthController(IConfiguration configuracion)
    {
        _configuracion = configuracion;
    }

    [HttpPost("login")]
    public ActionResult<TokenResponse> Login([FromBody] LoginRequest peticion)
    {
        if (peticion.Usuario != "operador" || peticion.Clave != "Kioscos2026")
            return Unauthorized();

        DateTime expira = DateTime.UtcNow.AddHours(8);

        Claim[] datos = new[]
        {
            new Claim(ClaimTypes.Name, peticion.Usuario),
            new Claim(ClaimTypes.Role, "Operador")
        };

        SymmetricSecurityKey clave = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_configuracion["Jwt:Clave"]!));

        SigningCredentials credenciales =
            new SigningCredentials(clave, SecurityAlgorithms.HmacSha256);

        JwtSecurityToken token = new JwtSecurityToken(
            issuer: _configuracion["Jwt:Emisor"],
            audience: _configuracion["Jwt:Audiencia"],
            claims: datos,
            expires: expira,
            signingCredentials: credenciales);

        string textoDelToken = new JwtSecurityTokenHandler().WriteToken(token);

        return Ok(new TokenResponse(textoDelToken, expira));
    }
}