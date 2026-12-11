namespace gestion_almacen.DTOs
{
    public class ClienteDTO:UsuarioDTO
    {
        public string Ruc { get; set; }
        public string Direccion { get; set; }
    }
}
