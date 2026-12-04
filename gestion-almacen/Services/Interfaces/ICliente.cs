using gestion_almacen.DTOs;

namespace gestion_almacen.Services.Interfaces
{
    public interface ICliente
    {
        Task<ClienteDTO> listarId(int id);
        Task<ClienteDTO> GuardarCliente(ClienteDTO cliente);
    }
}
