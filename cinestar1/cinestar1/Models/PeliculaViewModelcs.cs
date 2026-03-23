namespace cinestar1.Models
{
    public class Pelicula
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string Sinopsis { get; set; } = string.Empty;
        public string Link { get; set; } = string.Empty;
        public string FechaEstreno { get; set; } = string.Empty;
        public string Generos { get; set; } = string.Empty;
        public string Director { get; set; } = string.Empty;
        public string Reparto { get; set; } = string.Empty;
    }

    public class PeliculasViewModel
    {
        public List<Pelicula> ListaPeliculas { get; set; } = new List<Pelicula>();
    }
}