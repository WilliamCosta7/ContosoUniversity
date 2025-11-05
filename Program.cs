using Microsoft.EntityFrameworkCore;
using ContosoUniversity.Models;
using ContosoUniversity.Data;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

// Detecta o sistema operacional
var isWindows = System.Runtime.InteropServices.RuntimeInformation
    .IsOSPlatform(System.Runtime.InteropServices.OSPlatform.Windows);

// Escolhe a connection string certa
var connectionString = isWindows
    ? builder.Configuration.GetConnectionString("SchoolContext_SqlServer")
    : builder.Configuration.GetConnectionString("SchoolContext_Sqlite");

// Registra o DbContext com o provedor correto
if (isWindows)
{
    builder.Services.AddDbContext<SchoolContext>(options =>
        options.UseSqlServer(connectionString));
}
else
{
    builder.Services.AddDbContext<SchoolContext>(options =>
        options.UseSqlite(connectionString));
}

// 🔹 Em .NET 9, o filtro AddDatabaseDeveloperPageExceptionFilter foi removido.
//     Agora usamos apenas a DeveloperExceptionPage no modo Development.

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}
else
{
    // 🔹 UseDeveloperExceptionPage() substitui o antigo UseMigrationsEndPoint()
    app.UseDeveloperExceptionPage();
}

using (var scope = app.Services.CreateScope())
{
 var services = scope.ServiceProvider;
 var context = services.GetRequiredService<SchoolContext>();
 context.Database.EnsureCreated();
 DbInitializer.Initialize(context);
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

app.Run();
