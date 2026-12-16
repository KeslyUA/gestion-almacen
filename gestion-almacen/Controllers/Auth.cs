using gestion_almacen.DTOs;
using gestion_almacen.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
namespace gestion_almacen.Controllers
{
    [ApiController]
    [Route("Login")]
    public class AuthController:ControllerBase
    {
        IAuth auth;

        public AuthController(IAuth _auth) 
        {
            auth = _auth;
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginDTO usuario)
        {
            var respuesta = await auth.login(usuario);

            if(respuesta == false)
            {
                return NotFound(new { mensaje = "Error de autentificacion" });
            }
            return Ok(new { mensaje = "Logeo exitoso" , usuario = respuesta});
        }
    }
}
