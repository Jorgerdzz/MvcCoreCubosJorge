using Microsoft.EntityFrameworkCore;
using MvcCoreCubosJorge.Data;
using MvcCoreCubosJorge.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddMemoryCache(); //Para el cache personalizado
builder.Services.AddDistributedMemoryCache();
//builder.Services.AddSingleton<HelperPathProvider>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddSession();

builder.Services.AddControllersWithViews();
builder.Services.AddTransient<CubosRepository>();
builder.Services.AddTransient<UsuariosRepository>();

string connectionString = builder.Configuration.GetConnectionString("SqlCubos");
builder.Services.AddDbContext<CubosContext>(options => options.UseSqlServer(connectionString));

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

app.UseAuthorization();

app.MapStaticAssets();
app.UseSession();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
