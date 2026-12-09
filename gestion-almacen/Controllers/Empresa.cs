

using gestion_almacen.Models;
using gestion_almacen.Services.Implements;
using Microsoft.AspNetCore.Mvc;

namespace gestion_almacen.Controllers
{
    [Route("empresa")]
    [ApiController]
    public class Empresa:ControllerBase
    {
        public EmpresaService empresaService;
        public Empresa(EmpresaService _empresaService)
        { 
            empresaService = _empresaService;
        }

        [HttpGet]
        public async Task<IActionResult> ListarEmpresaId(int id)
        {
            var respuesta = await empresaService.ListarEmpresaId(id);

            if (respuesta == null) 
            {
                return NotFound(new { mensaje = $"Error,empresa id={id} no existe" });
            }
            return Ok(respuesta);
        }

        [HttpPost]
        public async Task<IActionResult> GuardarEmpresa(EmpresaModel empresa)
        {
            var respuesta = await empresaService.GuardarEmpresa(empresa);

            if(respuesta == null)
            {
                return NotFound(new {mensaje= "Error al guardar empresa"});
            }
            return Ok(respuesta);
        }

        [HttpPut]
        public async Task<IActionResult> ActualizarEmpresa(int id, EmpresaModel empresa)
        {
            var respuesta = await empresaService.ActualizarEmpresa(id, empresa);

            if (respuesta == null)
            {
                return NotFound(new { mensaje = $"Error al actualizar empresa id={id}" });
            }
            return Ok(respuesta);
        }

        [HttpDelete]
        public async Task<IActionResult> EliminarEmpresa(int id)
        {
            var respuesta = await empresaService.BorrarEmpresa(id);

            if (respuesta == false)
            {
                return NotFound(new { mensaje = "Error al eliminar empresa" });
            }
            return Ok(respuesta);
        }
    }
}
