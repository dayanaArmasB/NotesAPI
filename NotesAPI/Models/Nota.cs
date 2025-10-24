namespace NotesAPI.Models
{
    public class Nota
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Contenido { get; set; } = string.Empty;
        public string? Etiquetas { get; set; }  // por ejemplo: "estudio,ideas"
        public bool Favorito { get; set; } = false;
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

        public int UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }
    }
}
