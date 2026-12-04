using Microsoft.Data.SqlClient;
using System.Data;

namespace gestion_almacen.Data
{
    public class DapperDbContext
    {
        private readonly  IConfiguration _configuracion;
        private readonly string _coneccionString;

        public DapperDbContext(IConfiguration configuracion)
        {
            _configuracion = configuracion;
            _coneccionString = this._configuracion.GetConnectionString("defaultConection");

        }

        public IDbConnection conexion() => new SqlConnection(this._coneccionString);
    }
}
