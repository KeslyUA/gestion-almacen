
using Microsoft.AspNetCore.Mvc;
using System.Transactions;
using gestion_almacen.Services.Implements;
using gestion_almacen.DTOs;
using gestion_almacen.Models;


namespace gestion_almacen.Controllers
{

    [Route("cliente")]
    [ApiController]
    public class ClienteController:ControllerBase
    {
        private ClienteService clienteService;
        public ClienteController(ClienteService _clienteService) { 
            clienteService = _clienteService;
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerClienteID(int id)
        {
            var respuesta = await clienteService.listarId(id);

            if (respuesta == null)
            {
                return NotFound(new { mensaje = "error al obtener cliente" });

            }
            return Ok(respuesta);
        }

        [HttpPost]
        public async Task<IActionResult> GuardarCliente(ClienteModel cliente)
        {
            var respuesta = await clienteService.GuardarCliente(cliente);

            if (respuesta == null)
            {
                return NotFound(new { mensaje = "Error al guardar cliente" });
            }
            return Ok(respuesta);

        }

        [HttpPut]
        public async Task<IActionResult> ActualizarCliente(int id ,ClienteModel cliente)
        {
            var respuesta = await clienteService.ActualizarCliente(id, cliente);

            if(respuesta == null)
            {
                return NotFound(new {mensaje="error al actualizar cliente"});
            }

            return Ok(respuesta);

        }

        [HttpDelete]
        public async Task<IActionResult> EliminarCliente(int id)
        {
            var respuesta = await clienteService.EliminarCliente(id);

            if (respuesta == false)
            {
                return NotFound(new { mensaje = "Error al eliminar cliente" });
            }
            return Ok(respuesta);

        }
    }
}
