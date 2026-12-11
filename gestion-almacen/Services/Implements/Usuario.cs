
using Dapper;
using gestion_almacen.Data;
using gestion_almacen.DTOs;
using gestion_almacen.Services.Interfaces;
using Microsoft.IdentityModel.Tokens;
using System.Threading.Tasks;
using gestion_almacen.Models;
using System.Data;
using BCrypt.Net;

namespace gestion_almacen.Services.Implements
{
    public class UsuarioService : IUsuario
    {
        private readonly DapperDbContext _db;


        public UsuarioService(DapperDbContext dapper)
        {
            _db = dapper;
        }

        public async Task<UsuarioDTO> listarId(int id)
        {
            using (var coneccion = this._db.conexion())
            {

                var resultado = await coneccion.QueryFirstOrDefaultAsync("ListarUsuario", new { Id=id }, commandType: CommandType.StoredProcedure);



                if (resultado.tipoUsuario == "administrador")
                {
                    return new AdministradorDTO
                    {
                        Id = resultado.id,
                        Nombre = resultado.nombre,
                        Celular = resultado.celular,
                        Gmail = resultado.gmail,
                        Contrasena = resultado.contrasena,
                        TipoUsuario = resultado.tipoUsuario,
                        Cargo = resultado.cargo

                    };
                }
                if(resultado.tipoUsuario == "cliente")
                {
                    return new ClienteDTO
                    {
                        Id = resultado.id,
                        Nombre = resultado.nombre,
                        Celular = resultado.celular,
                        Gmail = resultado.gmail,
                        Contrasena = resultado.contrasena,
                        TipoUsuario = resultado.tipoUsuario,
                        Ruc = resultado.Ruc,
                        Direccion = resultado.Direccion
                    };
                }
                return null;


            }

        }


        public async Task<UsuarioDTO> GuardarUsuario(UsuarioModel usuario)
        {
            using(var coneccion = _db.conexion())
            {
                var administrador = usuario as AdministradorModel ;

                var cliente = usuario as ClienteModel ;

                var contraEmcrip = BCrypt.Net.BCrypt.HashPassword(usuario.Contrasena);

                var parametro = new
                {
                    usuario.Nombre,
                    usuario.Celular,
                    usuario.Gmail,
                    Contrasena = contraEmcrip,
                    usuario.TipoUsuario,
                    administrador?.Cargo,
                    cliente?.Ruc,
                    cliente?.Direccion
                };

                var resultado = await coneccion.QuerySingleAsync<int>("GuardarUsuario", parametro , commandType: CommandType.StoredProcedure);

                if(resultado > 0)
                {
                    if (usuario is AdministradorModel admin) 
                    {
                        return new AdministradorDTO
                        {
                            Id = resultado,
                            Nombre = admin.Nombre,
                            Celular = admin.Celular,
                            Gmail = admin.Gmail,
                            Contrasena = admin.Contrasena,
                            TipoUsuario = admin.TipoUsuario,
                            Cargo = admin.Cargo
                        };
                    }

                    if (usuario is ClienteModel ce)
                        return new ClienteDTO
                        {
                            Id = resultado,
                            Nombre = ce.Nombre,
                            Celular = ce.Celular,
                            Gmail = ce.Gmail,
                            Contrasena = ce.Contrasena,
                            TipoUsuario = ce.TipoUsuario,
                            Ruc = ce.Ruc,
                            Direccion = ce.Direccion

                        };
                }
                return null;
            }
        }

    }
}
