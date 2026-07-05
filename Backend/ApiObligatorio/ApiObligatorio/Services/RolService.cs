using ProyectoGanadero.DTOS.Roles;
using ProyectoGanadero.Entity;
using ProyectoGanadero.Repositories;

namespace ProyectoGanadero.Services
{
    public class RolService
    {
        private readonly RolRepository _rolRepository;

        public RolService(RolRepository rolRepository)
        {
            _rolRepository = rolRepository;
        }

        public async Task<List<RolDetalleDto>> ObtenerTodosAsync()
        {
            List<Rol> roles = await _rolRepository.ObtenerTodosAsync();

            return roles.Select(r => ConvertirADetalleDto(r)).ToList();
        }

        public async Task<RolDetalleDto?> ObtenerPorIdAsync(int id)
        {
            Rol? rol = await _rolRepository.ObtenerPorIdAsync(id);

            if (rol == null)
            {
                return null;
            }

            return ConvertirADetalleDto(rol);
        }

        public async Task<ResultadoRolDto> CrearRolAsync(CrearRolDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Nombre))
            {
                return new ResultadoRolDto
                {
                    Exito = false,
                    Mensaje = "El nombre del rol es obligatorio."
                };
            }

            Rol? existente = await _rolRepository.ObtenerPorNombreAsync(dto.Nombre);

            if (existente != null)
            {
                return new ResultadoRolDto
                {
                    Exito = false,
                    Mensaje = "Ya existe un rol con ese nombre."
                };
            }

            Rol rol = new Rol
            {
                Nombre = dto.Nombre,
                Descripcion = dto.Descripcion,
                Activo = true
            };

            await _rolRepository.CrearAsync(rol);

            return new ResultadoRolDto
            {
                Exito = true,
                Mensaje = "Rol creado correctamente.",
                Rol = ConvertirADetalleDto(rol)
            };
        }

        public async Task<ResultadoRolDto> ActualizarRolAsync(int id, ActualizarRolDto dto)
        {
            Rol? rol = await _rolRepository.ObtenerPorIdAsync(id);

            if (rol == null)
            {
                return new ResultadoRolDto
                {
                    Exito = false,
                    Mensaje = "El rol no existe."
                };
            }

            if (string.IsNullOrWhiteSpace(dto.Nombre))
            {
                return new ResultadoRolDto
                {
                    Exito = false,
                    Mensaje = "El nombre del rol es obligatorio."
                };
            }

            Rol? existente = await _rolRepository.ObtenerPorNombreAsync(dto.Nombre);

            if (existente != null && existente.Id != id)
            {
                return new ResultadoRolDto
                {
                    Exito = false,
                    Mensaje = "Ya existe un rol con ese nombre."
                };
            }

            rol.Nombre = dto.Nombre;
            rol.Descripcion = dto.Descripcion;
            rol.Activo = dto.Activo;

            await _rolRepository.ActualizarAsync(rol);

            return new ResultadoRolDto
            {
                Exito = true,
                Mensaje = "Rol actualizado correctamente.",
                Rol = ConvertirADetalleDto(rol)
            };
        }

        public async Task<ResultadoRolDto> EliminarRolAsync(int id)
        {
            Rol? rol = await _rolRepository.ObtenerPorIdAsync(id);

            if (rol == null)
            {
                return new ResultadoRolDto
                {
                    Exito = false,
                    Mensaje = "El rol no existe."
                };
            }

            bool estaUsado = await _rolRepository.EstaUsadoPorUsuariosAsync(id);

            if (estaUsado)
            {
                return new ResultadoRolDto
                {
                    Exito = false,
                    Mensaje = "No se puede eliminar el rol porque está asignado a uno o más usuarios."
                };
            }

            await _rolRepository.EliminarAsync(rol);

            return new ResultadoRolDto
            {
                Exito = true,
                Mensaje = "Rol eliminado correctamente."
            };
        }

        private RolDetalleDto ConvertirADetalleDto(Rol rol)
        {
            return new RolDetalleDto
            {
                Id = rol.Id,
                Nombre = rol.Nombre,
                Descripcion = rol.Descripcion,
                Activo = rol.Activo
            };
        }
    }
}