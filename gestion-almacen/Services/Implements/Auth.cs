using Dapper;
using gestion_almacen.Data;
using gestion_almacen.DTOs;
using gestion_almacen.Services.Interfaces;
using System.Data;
using BCrypt.Net;

namespace gestion_almacen.Services.Implements
{
    public class AuthService:IAuth

    {
        public DapperDbContext dapper;
        public AuthService(DapperDbContext _dapper)
        {
            dapper = _dapper;

        }
        public async Task<bool> login(UsuarioDTO usuario)
        {
            using(var connexion = dapper.conexion())
            {
                var parametro = new
                {
                    gmail = usuario.Gmail
                };
                var respuesta = await connexion.QueryFirstOrDefaultAsync<UsuarioDTO>("Autentificacion", parametro, commandType: CommandType.StoredProcedure);

                if(respuesta == null || !BCrypt.Net.BCrypt.Verify(usuario.Contrasena ,respuesta.Contrasena))
                {
                    return false;
                }
                return true;
            }
        }
    }
}
