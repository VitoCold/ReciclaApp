using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using ReciclaApi.Application.Security;
using ReciclaApi.Application.Services;
using ReciclaApi.Infrastructure.Persistence;
using ReciclaApi.Infrastructure.Repositories;
using ReciclaApi.Infrastructure.Storage;
using ReciclaApi.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

var databaseProvider = builder.Configuration["Database:Provider"] ?? "Sqlite";
builder.Services.AddDbContext<ReciclaDbContext>(options =>
{
    if (databaseProvider.Equals("SqlServer", StringComparison.OrdinalIgnoreCase))
    {
        var connectionString = builder.Configuration.GetConnectionString("SqlServer")
            ?? throw new InvalidOperationException("Falta ConnectionStrings:SqlServer.");
        options.UseSqlServer(connectionString);
        return;
    }

    var sqliteConnection = builder.Configuration.GetConnectionString("Sqlite")
        ?? "Data Source=recicla.mvp.db";
    options.UseSqlite(sqliteConnection);
});

var jwtSection = builder.Configuration.GetSection(JwtOptions.SectionName);
var jwtIssuer = jwtSection["Issuer"] ?? "ReciclaApi";
var jwtAudience = jwtSection["Audience"] ?? "ReciclaApp";
var jwtKey = jwtSection["Key"];

if (string.IsNullOrWhiteSpace(jwtKey))
{
    if (!builder.Environment.IsDevelopment())
        throw new InvalidOperationException("Configure Jwt__Key mediante una variable de entorno o secret store.");

    jwtKey = Convert.ToBase64String(RandomNumberGenerator.GetBytes(48));
}

builder.Services.Configure<JwtOptions>(jwtSection);
builder.Services.PostConfigure<JwtOptions>(options =>
{
    options.Issuer = jwtIssuer;
    options.Audience = jwtAudience;
    options.Key = jwtKey;
});

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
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
            ClockSkew = TimeSpan.FromMinutes(1)
        };

        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = async context =>
            {
                var idClaim = context.Principal?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                if (!Guid.TryParse(idClaim, out var usuarioId))
                {
                    context.Fail("Usuario inválido.");
                    return;
                }

                var db = context.HttpContext.RequestServices.GetRequiredService<ReciclaDbContext>();
                var usuarioActivo = await db.Usuarios
                    .AsNoTracking()
                    .AnyAsync(x => x.UsuarioId == usuarioId && x.EsActivo);

                if (!usuarioActivo)
                {
                    context.Fail("El usuario está inactivo.");
                    return;
                }

                var rolesActuales = await db.UsuarioRoles
                    .AsNoTracking()
                    .Where(x => x.UsuarioId == usuarioId && x.Rol.EsActivo)
                    .Select(x => x.Rol.Codigo)
                    .ToListAsync();

                var rolesToken = context.Principal?
                    .FindAll(System.Security.Claims.ClaimTypes.Role)
                    .Select(x => x.Value)
                    .OrderBy(x => x)
                    .ToArray() ?? [];

                if (!rolesActuales.OrderBy(x => x).SequenceEqual(rolesToken))
                    context.Fail("Los permisos del usuario cambiaron. Inicia sesión nuevamente.");
            }
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddScoped<IRegistroRepository, RegistroRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IPasswordService, PasswordService>();
builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();
var evidencePaths = EvidenceStoragePaths.FromConfiguration(builder.Configuration, builder.Environment);
builder.Services.AddSingleton(evidencePaths);
builder.Services.AddScoped<IFileStorageService, LocalFileStorageService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ICatalogoService, CatalogoService>();
builder.Services.AddScoped<IAdministracionUsuarioService, AdministracionUsuarioService>();
builder.Services.AddScoped<IAdministracionSedeService, AdministracionSedeService>();
builder.Services.AddScoped<IAdministracionPuntoResiduoService, AdministracionPuntoResiduoService>();
builder.Services.AddScoped<IAdministracionProyectoActividadService, AdministracionProyectoActividadService>();
builder.Services.AddScoped<IAdministracionResiduoService, AdministracionResiduoService>();
builder.Services.AddScoped<IAdministracionEmpresaService, AdministracionEmpresaService>();
builder.Services.AddScoped<IRegistroService, RegistroService>();
builder.Services.AddScoped<IRegistroResiduoEvidenciaService, RegistroResiduoEvidenciaService>();
builder.Services.AddScoped<IControlAccessService, ControlAccessService>();
builder.Services.AddScoped<IControlGeneracionService, ControlGeneracionService>();
builder.Services.AddScoped<IControlGeneracionRegistroConsultaService, ControlGeneracionRegistroConsultaService>();
builder.Services.AddScoped<IInventarioResiduoService, InventarioResiduoService>();
builder.Services.AddScoped<IRetiroService, RetiroService>();
builder.Services.AddScoped<IDisposicionFinalService, DisposicionFinalService>();
builder.Services.AddScoped<IReporteResiduosService, ReporteResiduosService>();
builder.Services.AddScoped<IMonitoreoService, MonitoreoService>();
builder.Services.AddScoped<DatabaseInitializer>();
builder.Services.AddScoped<RegistroResiduoUbicacionSchemaInitializer>();
builder.Services.AddScoped<RetiroConciliacionSchemaInitializer>();
builder.Services.AddScoped<DevelopmentDataSeeder>();

var app = builder.Build();

// Ensure the configured evidence directory exists before accepting requests.
Directory.CreateDirectory(evidencePaths.UploadsPath);

using (var scope = app.Services.CreateScope())
{
    var initializer = scope.ServiceProvider.GetRequiredService<DatabaseInitializer>();
    await initializer.InitializeAsync();

    var ubicacionSchema = scope.ServiceProvider.GetRequiredService<RegistroResiduoUbicacionSchemaInitializer>();
    await ubicacionSchema.InitializeAsync();

    var retiroConciliacionSchema = scope.ServiceProvider.GetRequiredService<RetiroConciliacionSchemaInitializer>();
    await retiroConciliacionSchema.InitializeAsync();

    var developmentSeeder = scope.ServiceProvider.GetRequiredService<DevelopmentDataSeeder>();
    await developmentSeeder.SeedAsync();
}

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
else
{
    app.UseHttpsRedirection();
}

// Preserve existing /uploads URLs while serving only the evidence subdirectory.
var evidenceFileProvider = new PhysicalFileProvider(evidencePaths.UploadsPath);
app.Lifetime.ApplicationStopped.Register(evidenceFileProvider.Dispose);
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = evidenceFileProvider,
    RequestPath = "/uploads"
});
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
