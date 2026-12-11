using gestion_almacen.DTOs;
using gestion_almacen.Models;

namespace gestion_almacen.Services.Interfaces
{
    public interface IUsuario
    {
        Task<UsuarioDTO> listarId(int id);
        Task<UsuarioDTO> GuardarUsuario(UsuarioModel usuario);
    }
}
