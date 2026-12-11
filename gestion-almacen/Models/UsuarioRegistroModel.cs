namespace gestion_almacen.Models
{
    public class UsuarioRegistroModel
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Celular { get; set; }
        public string Gmail { get; set; }
        public string Contrasena { get; set; }
        public string TipoUsuario { get; set; }
        public string? Cargo { get; set; }
        public string? Ruc {  get; set; }
        public string? Direccion {  get; set; }
    }
}
