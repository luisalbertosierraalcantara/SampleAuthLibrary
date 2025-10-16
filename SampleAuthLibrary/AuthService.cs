using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Linq.Expressions;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SampleAuthLibrary.Database;
using SampleAuthLibrary.Entities;

namespace SampleAuthLibrary;

public class AuthService : IAuthService
{
    private readonly SqlServerDbContext _dbContext;

    private readonly string _secretKey;

    private readonly string _issuer;

    private readonly string _audience;

    public AuthService(SqlServerDbContext dbContext, string secretKey, string issuer, string audience)
    {
        _dbContext = dbContext;
        _secretKey = secretKey;
        _issuer = issuer;
        _audience = audience;
    }

    public async Task<DbConnectionResult> ValidateAccessAsync(string loginName, string password)
    {
        string loginName2 = loginName;
        string password2 = password;
        try
        {
            Usuario usuario = await EntityFrameworkQueryableExtensions.FirstOrDefaultAsync<Usuario>((IQueryable<Usuario>)EntityFrameworkQueryableExtensions.ThenInclude<Usuario, RolPermiso, Permiso>(EntityFrameworkQueryableExtensions.ThenInclude<Usuario, Rol, IEnumerable<RolPermiso>>(EntityFrameworkQueryableExtensions.Include<Usuario, Rol>((IQueryable<Usuario>)_dbContext.Usuarios, (Expression<Func<Usuario, Rol>>)((Usuario u) => u.Rol)), (Expression<Func<Rol, IEnumerable<RolPermiso>>>)((Rol r) => r.RolesPermisos.Where((RolPermiso rp) => rp.Permiso && rp.RowActive))), (Expression<Func<RolPermiso, Permiso>>)((RolPermiso rp) => rp.PermisoNavigation)), (Expression<Func<Usuario, bool>>)((Usuario u) => u.LoginName == loginName2 && u.Password == password2), default(CancellationToken));
            if (usuario != null)
            {
                if ((from rp in usuario.Rol?.RolesPermisos
                     where rp.Permiso && rp.RowActive
                     select new Permiso
                     {
                         Id = rp.IdPermiso,
                         Nombre = rp.PermisoNavigation.Nombre
                     }).ToList() == null)
                {
                    new List<Permiso>();
                }

                string token = GenerateJwtToken(usuario);
                return new DbConnectionResult
                {
                    IsSuccess = true,
                    Message = "Acceso validado con éxito.",
                    Token = token
                };
            }

            return new DbConnectionResult
            {
                IsSuccess = false,
                Message = "LoginName o Password incorrectos.",
                Token = null
            };
        }
        catch (Exception ex)
        {
            return new DbConnectionResult
            {
                IsSuccess = false,
                Message = "Error al validar el acceso: " + ex.Message,
                Token = null
            };
        }
    }

    public async Task<DbConnectionResult> ValidateAccessAsyncSP(string loginName, string password)
    {
        //Luis A. Sierra Modificado para traer la RutaImagen
        DbConnection dbConnection = RelationalDatabaseFacadeExtensions.GetDbConnection(((DbContext)_dbContext).Database);
        DbCommand cmd = dbConnection.CreateCommand();
        DbConnectionResult result;
        try
        {
            cmd.CommandText = "core.spValidarAccesoUsuario";
            cmd.CommandType = CommandType.StoredProcedure;
            string text = $"{{\"EmpresaID\": \"131456789\", \"UsuarioID\": \"{loginName}\", \"Password\": \"{password}\"}}";
            cmd.Parameters.Add((object)new SqlParameter("@AppID", (object)"APP_WEB"));
            cmd.Parameters.Add((object)new SqlParameter("@AppVersion", (object)"1.0"));
            cmd.Parameters.Add((object)new SqlParameter("@DeviceID", (object)"WEB_DEVICE"));
            cmd.Parameters.Add((object)new SqlParameter("@IP", (object)"127.0.0.1"));
            cmd.Parameters.Add((object)new SqlParameter("@JSONParams", (object)text));
            cmd.Parameters.Add((object)new SqlParameter("@ResultHTML", SqlDbType.BigInt));

            if (dbConnection.State != ConnectionState.Open)
            {
                await dbConnection.OpenAsync();
            }

            DbDataReader reader = await cmd.ExecuteReaderAsync();
            DbConnectionResult dbConnectionResult;
            string jsonResult;
            try
            {
                if (!(await reader.ReadAsync()))
                {
                    dbConnectionResult = new DbConnectionResult
                    {
                        IsSuccess = false,
                        Message = "No se pudo leer el resultado del procedimiento almacenado."
                    };
                    goto IL_03b4;
                }

                jsonResult = reader.GetString(0);
            }
            finally
            {
                if (reader != null)
                {
                    await reader.DisposeAsync();
                }
            }

            JsonSerializerOptions options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            AuthSpResponse authSpResponse = JsonSerializer.Deserialize<AuthSpResponse>(jsonResult, options);

            if (authSpResponse == null)
            {
                result = new DbConnectionResult
                {
                    IsSuccess = false,
                    Message = "Error al procesar la respuesta del SP."
                };
            }
            else if (authSpResponse.Error || authSpResponse.JSONData == null || !authSpResponse.JSONData.Any() || !authSpResponse.JSONData.First().Access)
            {
                result = new DbConnectionResult
                {
                    IsSuccess = false,
                    Message = (authSpResponse.Msg ?? "Acceso denegado.")
                };
            }
            else
            {
                authSpResponse.JSONData.First();
                string token = GenerateJwtTokenFromSp(authSpResponse);
                result = new DbConnectionResult
                {
                    IsSuccess = true,
                    Message = "Acceso validado con éxito.",
                    Token = token
                };
            }

            goto end_IL_005b;
                IL_03b4:
            result = dbConnectionResult;
               end_IL_005b:;
        }
        finally
        {
            if (cmd != null)
            {
                await cmd.DisposeAsync();
            }
        }

        return result;
    }

    private string GenerateJwtToken(Usuario usuario)
    {
        List<Claim> list = new List<Claim>
        {
            new Claim("name", usuario.Nombre),
            new Claim("nameidentifier", usuario.Id.ToString()),
            new Claim("role", usuario.NivelAcceso.ToString()),
            new Claim("nivel_acceso", usuario.NivelAcceso.ToString()),
            new Claim("tipo_acceso", usuario.TipoAcceso ?? string.Empty),
            new Claim("id_rol", usuario.IdRol?.ToString() ?? string.Empty),
            new Claim("id_supervisor", usuario.IdSupervisor?.ToString() ?? string.Empty)
        };
        if (usuario.Rol?.RolesPermisos != null)
        {
            foreach (RolPermiso item in usuario.Rol.RolesPermisos.Where((RolPermiso p) => p.Permiso && p.RowActive))
            {
                if (item.PermisoNavigation != null)
                {
                    list.Add(new Claim("permiso_id", item.IdPermiso.ToString()));
                    list.Add(new Claim("permiso_nombre", item.PermisoNavigation.Nombre));
                }
            }
        }

        SigningCredentials val = new SigningCredentials((SecurityKey)new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secretKey)), "HS256");
        string issuer = _issuer;
        string audience = _audience;
        DateTime? dateTime = DateTime.Now.AddHours(1.0);
        SigningCredentials val2 = val;
        JwtSecurityToken val3 = new JwtSecurityToken(issuer, audience, (IEnumerable<Claim>)list, (DateTime?)null, dateTime, val2);
        return ((SecurityTokenHandler)new JwtSecurityTokenHandler()).WriteToken((SecurityToken)(object)val3);
    }

    //Modificado por Luis A. Sierra
    private string GenerateJwtTokenFromSp(AuthSpResponse authSpResponse)
    {

        UsuarioResult usuarioResult = authSpResponse.JSONData.First();
        List<Claim> list = new List<Claim>
        {
            new Claim("nameidentifier", usuarioResult.IdUsuario.ToString()),
            new Claim("login_name", usuarioResult.LoginName ?? string.Empty),
            new Claim("name", usuarioResult.UserName ?? string.Empty),
            new Claim("empresa", usuarioResult.Empresa ?? string.Empty),
            new Claim("nivel_acceso", usuarioResult.NivelAcceso.ToString()),
            new Claim("tipo_acceso", usuarioResult.TipoAcceso ?? string.Empty),
            new Claim("bloqueado", usuarioResult.Bloqueado.ToString()),
            new Claim("password_change", usuarioResult.PasswordChange.ToString()),
            new Claim("token", authSpResponse.Token.ToString()),
            new Claim("rutaimagen", usuarioResult.RutaImagen.ToString()) //Add by Luis A. Sierra
        };
        if (usuarioResult.Permisos != null)
        {
            foreach (string permiso in usuarioResult.Permisos)
            {
                list.Add(new Claim("permiso_nombre", permiso));
            }
        }

        SigningCredentials val = new SigningCredentials((SecurityKey)new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secretKey)), "HS256");
        string issuer = _issuer;
        string audience = _audience;
        DateTime? dateTime = DateTime.UtcNow.AddHours(1.0);
        SigningCredentials val2 = val;
        JwtSecurityToken val3 = new JwtSecurityToken(issuer, audience, (IEnumerable<Claim>)list, (DateTime?)null, dateTime, val2);
        return ((SecurityTokenHandler)new JwtSecurityTokenHandler()).WriteToken((SecurityToken)(object)val3);
    }
}