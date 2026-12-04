using gestion_almacen.DTOs;

namespace gestion_almacen.Services.Interfaces

{
    public interface IProducto
    {
        Task<List<Producto>> ListaProducto();
        Task<Producto> GuardarProducto(Producto producto);
        Task<bool> ActualizarProducto( Producto producto);
        Task<bool> BorrarProducto(int id);
    }
}
