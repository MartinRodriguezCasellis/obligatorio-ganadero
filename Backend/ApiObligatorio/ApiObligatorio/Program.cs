using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ProyectoGanadero.Data;
using ProyectoGanadero.Repositories;
using ProyectoGanadero.Services;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddOpenApi();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySQL(builder.Configuration.GetConnectionString("connectionString")));

builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirNext", policy =>
    {
        policy.WithOrigins("http://localhost:3000", "http://localhost:3001")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var jwtKey = builder.Configuration["Jwt:Key"];
var jwtIssuer = builder.Configuration["Jwt:Issuer"];
var jwtAudience = builder.Configuration["Jwt:Audience"];

if (string.IsNullOrWhiteSpace(jwtKey))
{
    throw new Exception("No se encontró la configuración Jwt:Key.");
}

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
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
            NameClaimType = ClaimTypes.NameIdentifier,
            RoleClaimType = ClaimTypes.Role,
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddScoped<RazaRepository>();
builder.Services.AddScoped<RazaService>();

builder.Services.AddScoped<EspecieRepository>();
builder.Services.AddScoped<EspecieService>();

builder.Services.AddScoped<SexoAnimalRepository>();
builder.Services.AddScoped<SexoAnimalService>();

builder.Services.AddScoped<RolRepository>();
builder.Services.AddScoped<RolService>();

builder.Services.AddScoped<TipoIngresoAnimalRepository>();
builder.Services.AddScoped<TipoIngresoAnimalService>();

builder.Services.AddScoped<PredioRepository>();
builder.Services.AddScoped<PredioService>();

builder.Services.AddScoped<TipoReproduccionRepository>();
builder.Services.AddScoped<TipoReproduccionService>();

builder.Services.AddScoped<ResultadoReproduccionRepository>();
builder.Services.AddScoped<ResultadoReproduccionService>();

builder.Services.AddScoped<TipoSalidaAnimalRepository>();
builder.Services.AddScoped<TipoSalidaAnimalService>();

builder.Services.AddScoped<UsuarioRepository>();
builder.Services.AddScoped<UsuarioService>();

builder.Services.AddScoped<AnimalRepository>();
builder.Services.AddScoped<AnimalService>();

builder.Services.AddScoped<CeloRepository>();
builder.Services.AddScoped<CeloService>();

builder.Services.AddScoped<MuestraSemenRepository>();
builder.Services.AddScoped<MuestraSemenService>();

builder.Services.AddScoped<ServicioReproductivoRepository>();
builder.Services.AddScoped<ServicioReproductivoService>();

builder.Services.AddScoped<NacimientoRepository>();
builder.Services.AddScoped<NacimientoService>();

builder.Services.AddScoped<ProduccionLecheRepository>();
builder.Services.AddScoped<ProduccionLecheService>();

builder.Services.AddScoped<SalidaAnimalRepository>();
builder.Services.AddScoped<SalidaAnimalService>();

builder.Services.AddScoped<ProduccionCarneRepository>();
builder.Services.AddScoped<ProduccionCarneService>();

builder.Services.AddScoped<MovimientoPredioService>();
builder.Services.AddScoped<MovimientoPredioRepository>();

builder.Services.AddScoped<IngresoAnimalRepository>();
builder.Services.AddScoped<IngresoAnimalService>();

builder.Services.AddScoped<AuthRepository>();
builder.Services.AddScoped<AuthService>();

builder.Services.AddScoped<AuthRepository>();
builder.Services.AddScoped<AuthService>();

builder.Services.AddScoped<ReporteService>();
builder.Services.AddScoped<ReporteRepository>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseCors("PermitirNext");

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();