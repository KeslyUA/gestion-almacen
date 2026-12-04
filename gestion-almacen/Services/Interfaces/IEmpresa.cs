using gestion_almacen.DTOs;
using gestion_almacen.Models;

namespace gestion_almacen.Services.Interfaces
{
    public interface IEmpresa
    {
        Task<EmpresaDTO> ListarEmpresaId(int id);
        Task<EmpresaDTO> GuardarEmpresa(EmpresaModel empresa);
        Task<EmpresaDTO> ActualizarEmpresa(int id,EmpresaModel empresa);
        Task<bool> BorrarEmpresa(int id);
    }
}
