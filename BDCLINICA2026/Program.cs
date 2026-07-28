using BDCLINICA2026.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<IClinicaRepository, ClinicaRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Guevara/Index");
}
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "editarMedico",
    pattern: "Guevara/EditarMedico/{codmed?}",
    defaults: new { controller = "Guevara", action = "EditarMedico" })
    .WithStaticAssets();

app.MapControllerRoute(
    name: "principal",
    pattern: "{controller=Guevara}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
