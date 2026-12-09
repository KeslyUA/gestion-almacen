using gestion_almacen.DTOs;
using gestion_almacen.Models;

namespace gestion_almacen.Services.Interfaces

{
    public interface IProducto
    {
        Task<List<ProductoDTO>> ListaProducto();
        Task<ProductoDTO> GuardarProducto(ProductoModel producto);
        Task<bool> ActualizarProducto( int id, ProductoModel producto);
        Task<bool> BorrarProducto(int id);
    }
}
