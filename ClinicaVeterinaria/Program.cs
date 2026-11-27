using ClinicaVeterinaria.Data;
using ClinicaVeterinaria.Interfaces;
using ClinicaVeterinaria.Repositorios;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Permite mostrar la app dentro de danieldiaz.es (el navegador de danielOS).
// Quién puede incrustarla lo decide la cabecera Content-Security-Policy de más abajo.
builder.Services.AddAntiforgery(o => o.SuppressXFrameOptionsHeader = true);

builder.Services.AddTransient<IRepositorioTipos, RepositorioTipos>();
builder.Services.AddTransient<IRepositorioEmpleados, RepositorioEmpleados>();
builder.Services.AddTransient<IRepositorioClientes, RepositorioClientes>();
builder.Services.AddTransient<IRepositorioTiposMascota,RepositorioTiposMascota>();
builder.Services.AddTransient<IRepositorioMascotas,RepositorioMascotas>();
builder.Services.AddTransient<IRepositorioCitas,RepositorioCitas>();
builder.Services.AddTransient<IRepositorioDiagnosticos, RepositorioDiagnosticos>();
builder.Services.AddHttpClient<IOpenAIAgent, OpenAIAgent>();
builder.Services.AddTransient<IOpenAIAgent,OpenAIAgent>();
builder.Services.AddTransient<OpenAIAgent>();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));


builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(10);
});
builder.Services.AddHttpContextAccessor();
var app = builder.Build();

// Solo la propia app y danieldiaz.es pueden mostrarla dentro de un iframe.
app.Use(async (context, next) =>
{
    context.Response.Headers["Content-Security-Policy"] =
        "frame-ancestors 'self' https://danieldiaz.es https://*.danieldiaz.es";
    await next();
});

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();
app.UseSession();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
