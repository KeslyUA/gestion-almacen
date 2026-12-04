using gestion_almacen.DTOs;

namespace gestion_almacen.Services.Interfaces
{
    public interface IEmpresa
    {
        Task<Empresa> listarId(int id);
        Task<Empresa> GuardarEmpresa(Empresa empresa);
        Task<bool> ActualizarEmpresa(Empresa empresa);
        Task<bool> BorrarEmpresa(int id);
    }
}
