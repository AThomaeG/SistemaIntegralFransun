using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Security.Claims;

public static class VariablesGlobales
{
    public static int Id_Usuario { get; set; }
}

namespace GF.NombreDelProyecto.Web.Controllers
{
    using GF.NombreDelProyecto.Data.Repositories;
    using GF.TransferUtilities.Api;
    using System.Security.Claims;
    using GF.NombreDelProyecto.Data.Models.Login;
    using Microsoft.AspNetCore.Authentication.Cookies;
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Authentication;

    [ApiController]
    public class LoginController : ControllerBase
    {
        readonly DapperContext _context;

        public LoginController(DapperContext contex)
        {
            _context = contex;
        }

        [Route("api/Login/Login")]
        [HttpPost]
        public async Task<DataResult<UsuarioResponse>> LoginAsync([FromBody] string data)
        {

            DataResult<UsuarioResponse> response = null;
            UsuarioResponse login = null;
            try
            {
                var builder = new ConfigurationBuilder()
                  .SetBasePath(Directory.GetCurrentDirectory())
                  .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
                IConfiguration configuration = builder.Build();
                bool AccesoApi = bool.Parse(configuration["AccesoApi"]);

                login = _context.Login.Login(data, AccesoApi);

                var claimsIdentity = new ClaimsIdentity(
                    GetClaims(), CookieAuthenticationDefaults.AuthenticationScheme);
                
                var authProperties = new Microsoft.AspNetCore.Authentication.AuthenticationProperties
                {
                    //AllowRefresh = <bool>,
                    // Refreshing the authentication session should be allowed.

                    //ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(10),
                    // The time at which the authentication ticket expires. A 
                    // value set here overrides the ExpireTimeSpan option of 
                    // CookieAuthenticationOptions set with AddCookie.

                    //IsPersistent = true,
                    // Whether the authentication session is persisted across 
                    // multiple requests. When used with cookies, controls
                    // whether the cookie's lifetime is absolute (matching the
                    // lifetime of the authentication ticket) or session-based.

                    //IssuedUtc = <DateTimeOffset>,
                    // The time at which the authentication ticket was issued.

                    //RedirectUri = <string>
                    // The full path or absolute URI to be used as an http 
                    // redirect response value.
                };

                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(claimsIdentity),
                    authProperties);

                response = DataResultHelper.Done(login);
            }
            catch (Exception exception)
            {
                //repository2.Exception(exception);
                response = DataResultHelper.Fail<UsuarioResponse>(exception);
            }

            return response;

            Claim[] GetClaims()
            {
                List<Claim> claims = new List<Claim>();
                claims.Add(new Claim("Id", login.Id.ToString(), ClaimValueTypes.String));
                claims.Add(new Claim(ClaimTypes.Name, login.Nombres, ClaimValueTypes.String));
                //claims.Add(new Claim(ClaimTypes.Email, login.Email, ClaimValueTypes.String));
                claims.Add(new Claim("Email", login.Email, ClaimValueTypes.String));
                claims.Add(new Claim("Token", data, ClaimValueTypes.String));
                //claims.Add(new Claim("Inicio", login.Inicio, ClaimValueTypes.String));
                PermisoItem[] permisos = login.Permisos;
                for (int i = 0; i < permisos.Length; i++)
                {
                    claims.Add(new Claim("Permisos", permisos[i].Controlador, ClaimValueTypes.String));
                }
                CategoriasResponse[] categorias = login.Categorias;
                for (int j = 0; j < categorias.Length; j++)
                {
                    claims.Add(new Claim("Categorias", categorias[j].Nombre, ClaimValueTypes.String));
                }
                PermisosAcciones[] permisosAcciones = login.PermisosAcciones;
                for (int k = 0; k < permisosAcciones.Length; k++)
                {
                    claims.Add(new Claim(permisosAcciones[k].Controlador, permisosAcciones[k].Elemento_Accion, ClaimValueTypes.String));
                }
                return claims.ToArray();
            }
        }

        [Route("api/Login/Logout")]
        [HttpGet]
        public async Task<DataResult<Single<bool>>> LogoutAsync()
        {

            DataResult<Single<bool>> response = null;
            try
            {
                await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                response = DataResultHelper.DoneValue(true);
            }
            catch (Exception exception)
            {
                response = DataResultHelper.FailValue<bool>(exception);
            }

            return response;
        }
    }
}
