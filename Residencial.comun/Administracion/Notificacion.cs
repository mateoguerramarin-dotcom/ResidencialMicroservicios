namespace Residencial.comun.Administracion
{
    public class Notificacion
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Mensaje { get; set; } = string.Empty;
        public DateTime FechaEnvio { get; set; }
        public bool Leida { get; set; } = false;
        public string Tipo { get; set; } = string.Empty;
        public int UsuarioId { get; set; }
    }
}