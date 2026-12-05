using Microsoft.EntityFrameworkCore;
using TiendaApp.Data; // Ajusta este namespace si tu ApplicationDbContext está en otra carpeta

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Registro de PostgreSQL con Entity Framework Core
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

// RECOMENDACIÓN SOLID: Este middleware cumple con el Principio de Responsabilidad Única (SRP)
app.Use(async (context, next) =>
{
    var timer = System.Diagnostics.Stopwatch.StartNew();
    // Añadimos un encabezado de rastreo a la respuesta
    context.Response.Headers.Append("X-Server-Performance", "Tracking");
    await next(); // Pasamos la petición al siguiente componente
    timer.Stop();
    var elapsedMs = timer.ElapsedMilliseconds;
    // Log de rendimiento en consola
    Console.WriteLine($"[MONITOR] {context.Request.Method} {context.Request.Path} - {elapsedMs}ms");
});

app.Map("/sitemap.xml", (appBuilder) =>
{
    appBuilder.Run(async context =>
    {
        context.Response.ContentType = "application/xml";
        // Simulación de obtención de rutas desde la base de datos (LINQ)
        // En un escenario real, aquí usaríamos el ApplicationDbContext
        var sitemapContent = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                                <urlset xmlns=""http://www.sitemaps.org/schemas/sitemap/0.9"">
                                <url><loc>https://laeconomica.com/</loc><priority>1.0</priority></url>
                                <url><loc>https://laeconomica.com/Productos</loc><priority>0.8</priority></url>
                                <url><loc>https://laeconomica.com/promociones-del-mes/barrio-norte</loc><priority>0.9</priority></url>
                                </urlset>";
        await context.Response.WriteAsync(sitemapContent);
    });
});

app.UseStaticFiles();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
