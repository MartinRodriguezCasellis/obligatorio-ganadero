using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using ProyectoGanadero.DTOS.Auth;
using ProyectoGanadero.Entity;
using ProyectoGanadero.Repositories;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ProyectoGanadero.Services
{
    public class AuthService
    {
        private readonly AuthRepository _authRepository;
        private readonly IConfiguration _configuration;

        public AuthService(AuthRepository authRepository, IConfiguration configuration)
        {
            _authRepository = authRepository;
            _configuration = configuration;
        }

        public async Task<ResultadoLoginDto> LoginAsync(LoginDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Email))
            {
                return new ResultadoLoginDto
                {
                    Exito = false,
                    Mensaje = "El email es obligatorio."
                };
            }

            if (string.IsNullOrWhiteSpace(dto.Password))
            {
                return new ResultadoLoginDto
                {
                    Exito = false,
                    Mensaje = "La contraseña es obligatoria."
                };
            }

            Usuario? usuario = await _authRepository.ObtenerUsuarioPorEmailAsync(dto.Email);

            if (usuario == null)
            {
                return new ResultadoLoginDto
                {
                    Exito = false,
                    Mensaje = "Email o contraseña incorrectos."
                };
            }

            PasswordHasher<Usuario> passwordHasher = new PasswordHasher<Usuario>();

            var resultadoPassword = passwordHasher.VerifyHashedPassword(
                usuario,
                usuario.PasswordHash,
                dto.Password
            );

            if (resultadoPassword == PasswordVerificationResult.Failed)
            {
                return new ResultadoLoginDto
                {
                    Exito = false,
                    Mensaje = "Email o contraseña incorrectos."
                };
            }

            LoginRespuestaDto respuesta = GenerarToken(usuario);

            return new ResultadoLoginDto
            {
                Exito = true,
                Mensaje = "Login correcto.",
                Login = respuesta
            };
        }

        private LoginRespuestaDto GenerarToken(Usuario usuario)
        {
            string jwtKey = _configuration["Jwt:Key"]
                ?? throw new Exception("No se encontró la configuración Jwt:Key.");

            string jwtIssuer = _configuration["Jwt:Issuer"]
                ?? throw new Exception("No se encontró la configuración Jwt:Issuer.");

            string jwtAudience = _configuration["Jwt:Audience"]
                ?? throw new Exception("No se encontró la configuración Jwt:Audience.");

            int expirationMinutes = int.Parse(_configuration["Jwt:ExpirationMinutes"] ?? "120");

            DateTime fechaExpiracion = DateTime.UtcNow.AddMinutes(expirationMinutes);

            List<Claim> claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                new Claim(ClaimTypes.Email, usuario.Email),
                new Claim(ClaimTypes.Name, $"{usuario.Nombre} {usuario.Apellido}"),
                new Claim(ClaimTypes.Role, usuario.Rol.Nombre)
            };

            SymmetricSecurityKey securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));

            SigningCredentials credentials = new SigningCredentials(
                securityKey,
                SecurityAlgorithms.HmacSha256
            );

            JwtSecurityToken token = new JwtSecurityToken(
                issuer: jwtIssuer,
                audience: jwtAudience,
                claims: claims,
                expires: fechaExpiracion,
                signingCredentials: credentials
            );

            string tokenTexto = new JwtSecurityTokenHandler().WriteToken(token);

            return new LoginRespuestaDto
            {
                Token = tokenTexto,
                UsuarioId = usuario.Id,
                NombreCompleto = $"{usuario.Nombre} {usuario.Apellido}",
                Email = usuario.Email,
                Rol = usuario.Rol.Nombre,
                FechaExpiracion = fechaExpiracion
            };
        }
    }
}