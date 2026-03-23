var builder = WebApplication.CreateBuilder(args);

// 1. Add services to the container.
// Esto permite que el controlador reciba la configuración (cadena de conexión) por el constructor
builder.Services.AddControllersWithViews();

var app = builder.Build();

// 2. Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles(); // Importante para cargar el estilos.css e imágenes de wwwroot

app.UseRouting();

app.UseAuthorization();

// 3. Configuración de la ruta por defecto
// Cuando abras el proyecto, cargará el Index del HomeController
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();