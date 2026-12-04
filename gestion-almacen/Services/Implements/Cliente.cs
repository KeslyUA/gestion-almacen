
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

                var resultado = await coneccion.QueryFirstOrDefaultAsync<ClienteDTO>("ListarClienteId", new { Id = id }, commandType: CommandType.StoredProcedure);

                    return resultado;
            }

        }

        public async Task<ClienteDTO> GuardarCliente(ClienteDTO cliente)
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

                await coneccion.ExecuteAsync("InsertarCliente", parametro, commandType: CommandType.StoredProcedure);

                return cliente;
            }


        }

        public async Task<ClienteDTO> ActualizarCliente(int id ,ClienteDTO cliente)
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

                if(resultado == 0)
                {
                    return null;
                }

                return cliente;
            }


        }
    }
}
