using System;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using SampleAuthLibrary.Entities;

namespace SampleAuthLibrary.Middleware
{
    public class TokenMiddleware
    {
        private readonly RequestDelegate _next;

        public TokenMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext httpContext)
        {
            string text = httpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            if (!string.IsNullOrEmpty(text))
            {
                JwtSecurityTokenHandler val = new JwtSecurityTokenHandler();
                try
                {
                    JwtSecurityToken val2 = val.ReadJwtToken(text);
                    int result;
                    long result2;
                    long result3;
                    JwtClaims value = new JwtClaims
                    {
                        Role = val2.Claims.FirstOrDefault((Claim c) => c.Type == "role")?.Value,
                        NameIdentifier = val2.Claims.FirstOrDefault((Claim c) => c.Type == "nameidentifier")?.Value,
                        Name = val2.Claims.FirstOrDefault((Claim c) => c.Type == "name")?.Value,
                        Iss = val2.Claims.FirstOrDefault((Claim c) => c.Type == "iss")?.Value,
                        Exp = val2.Claims.FirstOrDefault((Claim c) => c.Type == "exp")?.Value,
                        Aud = val2.Claims.FirstOrDefault((Claim c) => c.Type == "aud")?.Value,
                        NivelAcceso = (int.TryParse(val2.Claims.FirstOrDefault((Claim c) => c.Type == "nivel_acceso")?.Value, out result) ? new int?(result) : null),
                        TipoAcceso = val2.Claims.FirstOrDefault((Claim c) => c.Type == "tipo_acceso")?.Value,
                        IdRol = (long.TryParse(val2.Claims.FirstOrDefault((Claim c) => c.Type == "id_rol")?.Value, out result2) ? new long?(result2) : null),
                        IdSupervisor = (long.TryParse(val2.Claims.FirstOrDefault((Claim c) => c.Type == "id_supervisor")?.Value, out result3) ? new long?(result3) : null)
                    };
                    httpContext.Items["JwtClaims"] = value;
                }
                catch (Exception ex)
                {
                    httpContext.Items["JwtClaimsError"] = "Token inválido: " + ex.Message;
                }
            }

            await _next.Invoke(httpContext);
        }
    }
}
