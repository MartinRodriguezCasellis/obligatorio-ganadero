using Microsoft.AspNetCore.Identity;
using ProyectoGanadero.DTOS.Usuarios;
using ProyectoGanadero.Entity;
using ProyectoGanadero.Repositories;

namespace ProyectoGanadero.Services
{
    public class UsuarioService
    {
        private readonly UsuarioRepository _usuarioRepository;

        public UsuarioService(UsuarioRepository usuarioRepository)
        {
            _usuarioRepository = usuarioRepository;
        }

        public async Task<List<UsuarioDetalleDto>> ObtenerTodosAsync()
        {
            List<Usuario> usuarios = await _usuarioRepository.ObtenerTodosAsync();

            return usuarios.Select(u => ConvertirADetalleDto(u)).ToList();
        }

        public async Task<UsuarioDetalleDto?> ObtenerPorIdAsync(int id)
        {
            Usuario? usuario = await _usuarioRepository.ObtenerPorIdAsync(id);

            if (usuario == null)
            {
                return null;
            }

            return ConvertirADetalleDto(usuario);
        }

        public async Task<ResultadoUsuarioDto> CrearUsuarioAsync(CrearUsuarioDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Nombre))
            {
                return new ResultadoUsuarioDto
                {
                    Exito = false,
                    Mensaje = "El nombre del usuario es obligatorio."
                };
            }

            if (string.IsNullOrWhiteSpace(dto.Apellido))
            {
                return new ResultadoUsuarioDto
                {
                    Exito = false,
                    Mensaje = "El apellido del usuario es obligatorio."
                };
            }

            if (string.IsNullOrWhiteSpace(dto.Email))
            {
                return new ResultadoUsuarioDto
                {
                    Exito = false,
                    Mensaje = "El email del usuario es obligatorio."
                };
            }

            if (string.IsNullOrWhiteSpace(dto.Password))
            {
                return new ResultadoUsuarioDto
                {
                    Exito = false,
                    Mensaje = "La contraseña del usuario es obligatoria."
                };
            }

            if (dto.Password.Length < 6)
            {
                return new ResultadoUsuarioDto
                {
                    Exito = false,
                    Mensaje = "La contraseña debe tener al menos 6 caracteres."
                };
            }

            bool existeRol = await _usuarioRepository.ExisteRolAsync(dto.RolId);

            if (!existeRol)
            {
                return new ResultadoUsuarioDto
                {
                    Exito = false,
                    Mensaje = "El rol indicado no existe."
                };
            }

            Usuario? usuarioExistente = await _usuarioRepository.ObtenerPorEmailAsync(dto.Email);

            if (usuarioExistente != null)
            {
                return new ResultadoUsuarioDto
                {
                    Exito = false,
                    Mensaje = "Ya existe un usuario con ese email."
                };
            }

            Usuario usuario = new Usuario
            {
                Nombre = dto.Nombre,
                Apellido = dto.Apellido,
                Email = dto.Email,
                RolId = dto.RolId,
                Activo = true,
                FechaAlta = DateTime.Now
            };

            PasswordHasher<Usuario> passwordHasher = new PasswordHasher<Usuario>();
            usuario.PasswordHash = passwordHasher.HashPassword(usuario, dto.Password);

            await _usuarioRepository.CrearAsync(usuario);

            Usuario? usuarioCreado = await _usuarioRepository.ObtenerPorIdAsync(usuario.Id);

            return new ResultadoUsuarioDto
            {
                Exito = true,
                Mensaje = "Usuario creado correctamente.",
                Usuario = ConvertirADetalleDto(usuarioCreado!)
            };
        }

        public async Task<ResultadoUsuarioDto> ActualizarUsuarioAsync(int id, ActualizarUsuarioDto dto)
        {
            Usuario? usuario = await _usuarioRepository.ObtenerPorIdAsync(id);

            if (usuario == null)
            {
                return new ResultadoUsuarioDto
                {
                    Exito = false,
                    Mensaje = "El usuario no existe."
                };
            }

            if (string.IsNullOrWhiteSpace(dto.Nombre))
            {
                return new ResultadoUsuarioDto
                {
                    Exito = false,
                    Mensaje = "El nombre del usuario es obligatorio."
                };
            }

            if (string.IsNullOrWhiteSpace(dto.Apellido))
            {
                return new ResultadoUsuarioDto
                {
                    Exito = false,
                    Mensaje = "El apellido del usuario es obligatorio."
                };
            }

            if (string.IsNullOrWhiteSpace(dto.Email))
            {
                return new ResultadoUsuarioDto
                {
                    Exito = false,
                    Mensaje = "El email del usuario es obligatorio."
                };
            }

            if (!string.IsNullOrWhiteSpace(dto.Password) && dto.Password.Length < 6)
            {
                return new ResultadoUsuarioDto
                {
                    Exito = false,
                    Mensaje = "La contraseña debe tener al menos 6 caracteres."
                };
            }

            bool existeRol = await _usuarioRepository.ExisteRolAsync(dto.RolId);

            if (!existeRol)
            {
                return new ResultadoUsuarioDto
                {
                    Exito = false,
                    Mensaje = "El rol indicado no existe."
                };
            }

            Usuario? usuarioExistente = await _usuarioRepository.ObtenerPorEmailAsync(dto.Email);

            if (usuarioExistente != null && usuarioExistente.Id != id)
            {
                return new ResultadoUsuarioDto
                {
                    Exito = false,
                    Mensaje = "Ya existe un usuario con ese email."
                };
            }

            usuario.Nombre = dto.Nombre;
            usuario.Apellido = dto.Apellido;
            usuario.Email = dto.Email;
            usuario.RolId = dto.RolId;
            usuario.Activo = dto.Activo;

            if (!string.IsNullOrWhiteSpace(dto.Password))
            {
                PasswordHasher<Usuario> passwordHasher = new PasswordHasher<Usuario>();
                usuario.PasswordHash = passwordHasher.HashPassword(usuario, dto.Password);
            }

            await _usuarioRepository.ActualizarAsync(usuario);

            Usuario? usuarioActualizado = await _usuarioRepository.ObtenerPorIdAsync(id);

            return new ResultadoUsuarioDto
            {
                Exito = true,
                Mensaje = "Usuario actualizado correctamente.",
                Usuario = ConvertirADetalleDto(usuarioActualizado!)
            };
        }

        public async Task<ResultadoUsuarioDto> EliminarUsuarioAsync(int id)
        {
            Usuario? usuario = await _usuarioRepository.ObtenerPorIdAsync(id);

            if (usuario == null)
            {
                return new ResultadoUsuarioDto
                {
                    Exito = false,
                    Mensaje = "El usuario no existe."
                };
            }

            await _usuarioRepository.EliminarAsync(usuario);

            return new ResultadoUsuarioDto
            {
                Exito = true,
                Mensaje = "Usuario eliminado correctamente."
            };
        }

        private UsuarioDetalleDto ConvertirADetalleDto(Usuario usuario)
        {
            return new UsuarioDetalleDto
            {
                Id = usuario.Id,
                Nombre = usuario.Nombre,
                Apellido = usuario.Apellido,
                Email = usuario.Email,
                Activo = usuario.Activo,
                RolId = usuario.RolId,
                NombreRol = usuario.Rol != null ? usuario.Rol.Nombre : string.Empty,
                FechaAlta = usuario.FechaAlta
            };
        }
    }
}