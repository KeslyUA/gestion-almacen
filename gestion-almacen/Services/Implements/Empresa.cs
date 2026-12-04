using gestion_almacen.Services.Interfaces;
using gestion_almacen.Data;
using gestion_almacen.DTOs;
using gestion_almacen.Models;
using Dapper;
using System.Data;

namespace gestion_almacen.Services.Implements
{
    public class EmpresaService:IEmpresa
    {
        public DapperDbContext dapper;
        public EmpresaService(DapperDbContext _dapper) 
        { 
            dapper = _dapper;   
        }

        public async Task<EmpresaDTO> ListarEmpresaId(int id)
        {
            using (var coneccion = dapper.conexion())
            {
                var respuesta = await coneccion.QueryFirstOrDefaultAsync<EmpresaModel>("ListarEmpresaId", new { Id = id }, commandType: CommandType.StoredProcedure);

                if(respuesta != null)
                {
                    return new EmpresaDTO
                    {
                        Id = respuesta.Id,
                        Nombre = respuesta.Nombre,
                        Ruc = respuesta.Ruc,
                        Gmail = respuesta.Gmail,
                        Celular = respuesta.Celular
                    };

                }
                return null;
            }
        }

        public async Task<EmpresaDTO> GuardarEmpresa(EmpresaModel empresa)
        {
            using (var coneccion = dapper.conexion()) 
            {
                var parametro = new
                {
                    empresa.Nombre,
                    empresa.Ruc,
                    empresa.Gmail,
                    empresa.Celular
                };
                var respuesta = await coneccion.ExecuteAsync("GuardarEmpresa", parametro, commandType: CommandType.StoredProcedure);

                if(respuesta != 0)
                {
                    return new EmpresaDTO
                    {
                        Id = empresa.Id,
                        Nombre = empresa.Nombre,
                        Ruc = empresa.Ruc,
                        Gmail = empresa.Gmail,
                        Celular = empresa.Celular
                    };
                }
                return null;
            }

        }
        public async Task<EmpresaDTO> ActualizarEmpresa(int id,EmpresaModel empresa)
        {
            using (var coneccion = dapper.conexion())
            {
                var parametro = new
                {
                    Id = id,
                    empresa.Nombre,
                    empresa.Ruc,
                    empresa.Gmail,
                    empresa.Celular
                };
                var respuesta = await coneccion.ExecuteAsync("ActualizarEmpresa", parametro, commandType: CommandType.StoredProcedure);

                if (respuesta != 0) 
                {
                    return new EmpresaDTO
                    {
                        Id = empresa.Id,
                        Nombre = empresa.Nombre,
                        Ruc = empresa.Ruc,
                        Gmail = empresa.Gmail,
                        Celular = empresa.Celular
                    };
                }
                return null;

            }

        }
        public async Task<bool> BorrarEmpresa(int id)
        {
          using (var coneccion = dapper.conexion())
          {
            var respuesta = await coneccion.ExecuteAsync("EliminarEmpresa", new { id },commandType:CommandType.StoredProcedure);

                return respuesta < 0 ? false : true;

          }
        }
        
        
    }
}
