using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ManzanaShop.Api.Dominio;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace ManzanaShop.Api.Comun;

public sealed class ServicioTokenJwt(IOptions<OpcionesJwt> opciones)
{
    private readonly OpcionesJwt _opciones = opciones.Value;

    public string GenerarToken(Usuario usuario)
    {
        if (string.IsNullOrWhiteSpace(_opciones.ClaveSecreta) || _opciones.ClaveSecreta.Length < 32)
        {
            throw new InvalidOperationException("La clave secreta de JWT debe tener al menos 32 caracteres.");
        }

        var llave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_opciones.ClaveSecreta));
        var credenciales = new SigningCredentials(llave, SecurityAlgorithms.HmacSha256);

        var ahora = DateTime.UtcNow;
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, usuario.Id.ToString()),
            new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new Claim(ClaimTypes.Name, usuario.NombreUsuario),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var token = new JwtSecurityToken(
            issuer: _opciones.Emisor,
            audience: _opciones.Audiencia,
            claims: claims,
            notBefore: ahora,
            expires: ahora.AddDays(_opciones.DiasExpiracion),
            signingCredentials: credenciales);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public CookieOptions CrearOpcionesCookie(bool esProduccion, bool esHttps)
    {
        return new CookieOptions
        {
            HttpOnly = true,
            Secure = esProduccion || esHttps,
            SameSite = SameSiteMode.Lax,
            Path = "/",
            MaxAge = TimeSpan.FromDays(_opciones.DiasExpiracion)
        };
    }

    public CookieOptions CrearOpcionesCookieBorrado(bool esProduccion, bool esHttps)
    {
        return new CookieOptions
        {
            HttpOnly = true,
            Secure = esProduccion || esHttps,
            SameSite = SameSiteMode.Lax,
            Path = "/"
        };
    }
}
