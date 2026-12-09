using gestion_almacen.DTOs;
using gestion_almacen.Models;
using gestion_almacen.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace gestionAlmacen.Controllers

{
    [Route("producto")]
    [ApiController]
    public class Producto: ControllerBase
    {
        private IProducto iproducto;
        public Producto(IProducto _IProducto)
        {
            iproducto = _IProducto;

        }

        [HttpGet]
        public async Task<IActionResult> listadeProductos()
        {
            var respuesta = await iproducto.ListaProducto();

            if(respuesta == null)
            {
                return NotFound(new { mensaje = "Error al obtener lista producto" });
            }
            return Ok(respuesta);

        }

        [HttpPost]
        public async Task<IActionResult> GuardarProducto(ProductoModel producto) 
        {
            var respuesta = await iproducto.GuardarProducto(producto);

            if(respuesta == null)
            {
                return NotFound(new { mensaje = " Error al guardar producto" });
            }
            return Ok(new { mensaje = " producto creado con exito" , producto = respuesta});
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> actualizar(int id , ProductoModel producto)
        {
            var respuesta = await iproducto.ActualizarProducto(id, producto);

            if(!respuesta)
            {
                return NotFound(new { mensaje = $"Error al actualizar producto id={id}" });
            }
            return Ok(new {mensaje = "Producto actualizado con exito", producto = respuesta});
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> eliminar(int id)
        {
            var respuesta = await iproducto.BorrarProducto(id);

            if (!respuesta)
            {
                return NotFound(new { mensaje = $"Error al eliminar producto id={id}" });

            }
            return Ok( new { mensaje="Producto eliminado con exito " ,producto= respuesta});
        }



    }

}
