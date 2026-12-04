using gestion_almacen.DTOs;
using gestion_almacen.Models;

namespace gestion_almacen.Services.Interfaces
{
    public interface ICliente
    {
        Task<ClienteDTO> listarId(int id);
        Task<ClienteDTO> GuardarCliente(ClienteModel cliente);
        Task<ClienteDTO> ActualizarCliente(int id, ClienteModel cliente);
        Task<bool> EliminarCliente(int id);
    }
}
