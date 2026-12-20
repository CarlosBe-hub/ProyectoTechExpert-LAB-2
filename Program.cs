using System.Text;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using ProyectoTechExpertWEB2.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("Falta configurar Jwt:Key en appsettings.json.");
var jwtIssuer = builder.Configuration["Jwt:Issuer"];
var jwtAudience = builder.Configuration["Jwt:Audience"];

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Auth/Login";
        options.LogoutPath = "/Auth/Logout";
        options.AccessDeniedPath = "/Auth/AccesoDenegado";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    })
    .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddScoped<IRepositorioUsuario, RepositorioUsuario>();
builder.Services.AddScoped<IRepositorioTecnico, RepositorioTecnico>();
builder.Services.AddScoped<IRepositorioCliente, RepositorioCliente>();
builder.Services.AddScoped<IRepositorioEquipo, RepositorioEquipo>();
builder.Services.AddScoped<IRepositorioTipoEquipo, RepositorioTipoEquipo>();
builder.Services.AddScoped<IRepositorioMarca, RepositorioMarca>();
builder.Services.AddScoped<IRepositorioStock, RepositorioStock>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Genera hashes BCrypt reales para los usuarios de prueba si todavía tienen placeholder
using (var scope = app.Services.CreateScope())
{
    try
    {
        var repoUsuario = scope.ServiceProvider.GetRequiredService<IRepositorioUsuario>();

        var admin = repoUsuario.ObtenerPorEmailOUsername("admin");
        if (admin != null && admin.PasswordHash.StartsWith("REEMPLAZAR_HASH_"))
        {
            repoUsuario.ActualizarHashPassword(admin.IdUsuario, BCrypt.Net.BCrypt.HashPassword("admin1234"));
        }

        var tecnico = repoUsuario.ObtenerPorEmailOUsername("mgomez");
        if (tecnico != null && tecnico.PasswordHash.StartsWith("REEMPLAZAR_HASH_"))
        {
            repoUsuario.ActualizarHashPassword(tecnico.IdUsuario, BCrypt.Net.BCrypt.HashPassword("tecnico1234"));
        }
    }
    catch (Exception ex)
    {
        app.Logger.LogWarning(ex, "No se pudieron inicializar los hashes de prueba. Verificá MySQL y appsettings.json.");
    }
}

app.Run();