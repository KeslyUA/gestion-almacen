using gestion_almacen.DTOs;

namespace gestion_almacen.Services.Interfaces
{
    public interface IAuth
    {
        Task<bool> login(UsuarioDTO usuario);
    }
}
