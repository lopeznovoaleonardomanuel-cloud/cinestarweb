using System.Data;
using Microsoft.Data.SqlClient;
using cinestar1.Models;
using Microsoft.AspNetCore.Mvc;

namespace cinestar1.Controllers
{
    public class HomeController : Controller
    {
        private readonly string _con;

        public HomeController(IConfiguration configuration)
        {
            // Lee la conexión del appsettings.json
            _con = configuration.GetConnectionString("DefaultConnection");
        }

        public IActionResult Index() => View();

        // --- SECCIÓN PELÍCULAS ---

        // Solución al error: Recibe "cartelera" o "estrenos" como string
        public IActionResult Peliculas(string id)
        {
            int idEstado = (id == "estrenos") ? 2 : 1;
            var model = new PeliculasViewModel();

            using (var cn = new SqlConnection(_con))
            {
                using (var cmd = new SqlCommand("sp_getPeliculas", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@idEstado", idEstado);
                    cn.Open();
                    using (var dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            model.ListaPeliculas.Add(new Pelicula
                            {
                                Id = (int)dr["id"],
                                Titulo = dr["Titulo"].ToString() ?? "",
                                Sinopsis = dr["Sinopsis"].ToString() ?? "",
                                Link = dr["Link"].ToString() ?? ""
                            });
                        }
                    }
                }
            }
            ViewBag.Titulo = (idEstado == 1) ? "En Cartelera" : "Próximos Estrenos";
            return View("Peliculas", model);
        }

        // Detalle de una Película
        public IActionResult Pelicula(int id)
        {
            var model = new Pelicula();
            using (var cn = new SqlConnection(_con))
            {
                using (var cmd = new SqlCommand("sp_getPelicula", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id", id);
                    cn.Open();
                    using (var dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            model.Id = (int)dr["id"];
                            model.Titulo = dr["Titulo"].ToString() ?? "";
                            model.Sinopsis = dr["Sinopsis"].ToString() ?? "";
                            model.FechaEstreno = dr["FechaEstreno"].ToString() ?? "";
                            model.Director = dr["Director"].ToString() ?? "";
                            model.Generos = dr["Generos"].ToString() ?? "";
                            model.Reparto = dr["Reparto"].ToString() ?? "";
                            model.Link = dr["Link"].ToString() ?? "";
                        }
                    }
                }
            }
            return View(model);
        }

        // --- SECCIÓN CINES ---

        // Listado de Cines
        public IActionResult Cines()
        {
            var lista = new List<Cine>();
            using (var cn = new SqlConnection(_con))
            {
                using (var cmd = new SqlCommand("sp_getCines", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cn.Open();
                    using (var dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new Cine
                            {
                                Id = (int)dr["id"],
                                RazonSocial = dr["RazonSocial"].ToString() ?? "",
                                Direccion = dr["Direccion"].ToString() ?? "",
                                Telefonos = dr["Telefonos"].ToString() ?? ""
                            });
                        }
                    }
                }
            }
            return View(lista);
        }

        // Detalle del Cine (Tarifas y Películas)
        public IActionResult Cine(int id)
        {
            var model = new DetalleCineViewModel();
            using (var cn = new SqlConnection(_con))
            {
                cn.Open();

                // 1. Datos Generales del Cine
                using (var cmd = new SqlCommand("sp_getCine", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id", id);
                    using (var dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            model.Cine.Id = id;
                            model.Cine.RazonSocial = dr["RazonSocial"].ToString() ?? "";
                            model.Cine.Direccion = dr["Direccion"].ToString() ?? "";
                            model.Cine.Telefonos = dr["Telefonos"].ToString() ?? "";
                        }
                    }
                }

                // 2. Tarifas del Cine
                using (var cmd = new SqlCommand("sp_getCineTarifas", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@idCine", id);
                    using (var dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            model.Tarifas.Add(new CineTarifa
                            {
                                DiasSemana = dr["DiasSemana"].ToString() ?? "",
                                Precio = dr["Precio"].ToString() ?? ""
                            });
                        }
                    }
                }

                // 3. Películas en ese Cine
                using (var cmd = new SqlCommand("sp_getCinePeliculas", cn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@idCine", id);
                    using (var dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            model.Peliculas.Add(new CinePelicula
                            {
                                Titulo = dr["Titulo"].ToString() ?? "",
                                Horarios = dr["Horarios"].ToString() ?? ""
                            });
                        }
                    }
                }
            }
            return View(model);
        }
    }
}