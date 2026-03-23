namespace cinestar1.Models
{
    public class Cine
    {
        public int Id { get; set; }
        public string RazonSocial { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
        public string Telefonos { get; set; } = string.Empty;
        public string DistritoNombre { get; set; } = string.Empty;
        public int Salas { get; set; }
    }

    public class CineTarifa
    {
        public string DiasSemana { get; set; } = string.Empty;
        public string Precio { get; set; } = string.Empty;
    }

    public class CinePelicula
    {
        public string Titulo { get; set; } = string.Empty;
        public string Horarios { get; set; } = string.Empty;
    }

    public class DetalleCineViewModel
    {
        public Cine Cine { get; set; } = new Cine();
        public List<CineTarifa> Tarifas { get; set; } = new List<CineTarifa>();
        public List<CinePelicula> Peliculas { get; set; } = new List<CinePelicula>();
    }
}