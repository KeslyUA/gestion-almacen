using gestion_almacen.DTOs;
using gestion_almacen.Models;
using gestion_almacen.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace gestion_almacen.Controllers
{
    [Route("usuarios")]
    [ApiController]
    public class UsuarioController:ControllerBase
    {
        public IUsuario iusuario;
        public UsuarioController(IUsuario _usuario) 
        {
            iusuario = _usuario;
        }

        [HttpGet]
        public async Task<IActionResult> ListarUsuario(int id)
        {
            var respuesta= await iusuario.listarId(id);

            if (respuesta == null)
            {
                return NotFound(new { mensaje = " Error al buscar usuario" });
            }
            return Ok(respuesta);
        }

        [HttpPost]
        public async Task<IActionResult> GuardarUsuario([FromBody] UsuarioRegistroModel request)
        {
            UsuarioModel usuario;

            if (request.TipoUsuario?.ToLower() == "administrador")
            {
                usuario = new AdministradorModel
                {
                    Id = request.Id,
                    Nombre = request.Nombre,
                    Celular = request.Celular,
                    Gmail = request.Gmail,
                    Contrasena = request.Contrasena,
                    TipoUsuario = request.TipoUsuario,
                    Cargo = request.Cargo,

                };
            }
            else if (request.TipoUsuario?.ToLower() == "cliente")
            {
                usuario = new ClienteModel
                {
                    Id = request.Id,
                    Nombre = request.Nombre,
                    Celular = request.Celular,
                    Gmail = request.Gmail,
                    Contrasena = request.Contrasena,
                    TipoUsuario = request.TipoUsuario,
                    Ruc = request.Ruc,
                    Direccion = request.Direccion
                };
            }
            else 
            {
                return BadRequest(new { mensaje = "El tipo de usuario debe ser 'administrador' o 'cliente'." });
            }

            var respuesta = await iusuario.GuardarUsuario(usuario);

            if(respuesta == null)
            {
                return NotFound( new { mensaje="Error al guardar usuario"});
            }

            return Ok(respuesta);


        }
        
        
    }
}
