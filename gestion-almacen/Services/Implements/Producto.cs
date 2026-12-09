

using gestion_almacen.DTOs;
using gestion_almacen.Models;
using gestion_almacen.Services.Interfaces;
using gestion_almacen.Data;
using Dapper;
using System.Data;

namespace gestion_almacen.Services.Implements
{
    public class ProductoService : IProducto
    {
        private DapperDbContext dapper;
        public ProductoService(DapperDbContext _dapper) 
        { 
            dapper = _dapper;

        }
        public async Task<List<ProductoDTO>> ListaProducto()
        {
            using(var coneccion = dapper.conexion())
            {
                var respuesta = await coneccion.QueryAsync<ProductoDTO>("ListarProducto", commandType: CommandType.StoredProcedure);

                return respuesta.ToList();
            }
            
        }
        
        public async Task<ProductoDTO> GuardarProducto(ProductoModel producto)
        {
            using(var coneccion = dapper.conexion())

            {
                var parametro = new
                {
                    producto.Nombre,
                    producto.Precio,
                    producto.Tamano
                };

                var respuesta = await coneccion.ExecuteAsync("GuardarProducto", parametro, commandType: CommandType.StoredProcedure);

                if (respuesta > 0) 
                {
                    return new ProductoDTO
                    {
                        Id = producto.Id,
                        Nombre = producto.Nombre,
                        Precio = producto.Precio,
                        Tamano = producto.Tamano
                    };
                }
                return null;

            }
        }
        public async Task<bool> ActualizarProducto(int id ,ProductoModel producto)
        {
            using (var coneccion = dapper.conexion()) 
            {
                var parametro = new
                {
                    Id = id,
                    producto.Nombre,
                    producto.Precio,
                    producto.Tamano
                };

                var respuesta = await coneccion.ExecuteAsync("ActualizarProducto", parametro, commandType: CommandType.StoredProcedure);

                return respuesta > 0 ? true : false;
            }
            
        }

        public async Task<bool> BorrarProducto(int id)
        {
            using (var coneccion = dapper.conexion())
            {
                var respuesta = await coneccion.ExecuteAsync("EliminarProducto", new { Id = id}, commandType: CommandType.StoredProcedure);

                return respuesta > 0 ? true : false;
            }
        }

        

        
    }

}

