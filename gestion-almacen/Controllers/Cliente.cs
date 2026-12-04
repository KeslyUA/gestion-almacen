
using Microsoft.AspNetCore.Mvc;
using System.Transactions;
using gestion_almacen.Services.Implements;
using gestion_almacen.DTOs;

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
        public async Task<IActionResult> GuardarCliente(ClienteDTO cliente)
        {
            var respuesta = await clienteService.GuardarCliente(cliente);

            if (respuesta == null)
            {
                return NotFound(new { mensaje = "Error al guardar cliente" });
            }
            return Ok(respuesta);

        }

        [HttpPut]
        public async Task<IActionResult> ActualizarCliente(int id ,ClienteDTO cliente)
        {
            var respuesta = await clienteService.ActualizarCliente(id, cliente);

            if(respuesta == null)
            {
                return NotFound(new {mensaje="error al actualizar cliente"});
            }

            return Ok(respuesta);

        }
    }
}
