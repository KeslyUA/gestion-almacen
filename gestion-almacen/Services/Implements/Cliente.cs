
using Dapper;
using gestion_almacen.Data;
using gestion_almacen.DTOs;
using gestion_almacen.Services.Interfaces;
using Microsoft.IdentityModel.Tokens;
using System.Threading.Tasks;
using gestion_almacen.Models;
using System.Data;

namespace gestion_almacen.Services.Implements
{
    public class ClienteService:ICliente
    {
        private readonly DapperDbContext _db;
        
        
        public ClienteService(DapperDbContext dapper) {
            _db = dapper;
        }

        public async Task<ClienteDTO> listarId(int id)
        {
            using (var coneccion = this._db.conexion())
            {

                var resultado = await coneccion.QueryFirstOrDefaultAsync<ClienteModel>("ListarClienteId", new { Id = id }, commandType: CommandType.StoredProcedure);



                if (resultado != null)
                {
                    return new ClienteDTO
                    {
                        Id = resultado.Id,
                        Nombre = resultado.Nombre,
                        Celular = resultado.Celular,
                        Gmail = resultado.Gmail,
                        Ruc = resultado.Ruc,
                        Direccion = resultado.Direccion
                    };
                }
                return null;

                
            }

        }

        public async Task<ClienteDTO> GuardarCliente(ClienteModel cliente)
        {
            using (var coneccion = this._db.conexion())
            {
                var parametro = new
                {
                    cliente.Nombre,
                    cliente.Celular,
                    cliente.Gmail,
                    cliente.Contrasena,
                    cliente.Ruc,
                    cliente.Direccion,
                };

                var resultado = await coneccion.ExecuteAsync("InsertarCliente", parametro, commandType: CommandType.StoredProcedure);


                if (resultado != null)
                {
                    return new ClienteDTO
                    {
                        Id = cliente.Id,
                        Nombre = cliente.Nombre,
                        Celular = cliente.Celular,
                        Gmail = cliente.Gmail,
                        Ruc = cliente.Ruc,
                        Direccion = cliente.Direccion
                    };
                }
                return null;
            }


        }

        public async Task<ClienteDTO> ActualizarCliente(int id ,ClienteModel cliente)
        {
            using (var coneccion = this._db.conexion())
            {
                var parametro = new
                {
                    Id = id,
                    cliente.Nombre,
                    cliente.Celular,
                    cliente.Gmail,
                    cliente.Contrasena,
                    cliente.Ruc,
                    cliente.Direccion
                };

                var resultado = await coneccion.ExecuteAsync("ActualizarCliente",parametro , commandType: CommandType.StoredProcedure);

                if(resultado != 0)
                {
                    return new ClienteDTO
                    {
                        Id = cliente.Id,
                        Nombre = cliente.Nombre,
                        Celular = cliente.Celular,
                        Gmail = cliente.Gmail,
                        Ruc = cliente.Ruc,
                        Direccion = cliente.Direccion

                    };
                }
                return null;
                
            }


        }

        public async Task<bool> EliminarCliente(int id)
        {
            using (var coneccion = _db.conexion())
            {
                var resultado = await coneccion.ExecuteAsync("EliminarCliente",new { Id = id },commandType:CommandType.StoredProcedure);

                return resultado < 0 ? false : true;
                

            }

        }
    }
}
