using ProyectoGanadero.DTOS.TiposReproduccion;
using ProyectoGanadero.Entity;
using ProyectoGanadero.Repositories;

namespace ProyectoGanadero.Services
{
    public class TipoReproduccionService
    {
        private readonly TipoReproduccionRepository _tipoReproduccionRepository;

        public TipoReproduccionService(TipoReproduccionRepository tipoReproduccionRepository)
        {
            _tipoReproduccionRepository = tipoReproduccionRepository;
        }

        public async Task<List<TipoReproduccionDetalleDto>> ObtenerTodosAsync()
        {
            List<TipoReproduccion> tipos = await _tipoReproduccionRepository.ObtenerTodosAsync();

            return tipos.Select(t => ConvertirADetalleDto(t)).ToList();
        }

        public async Task<TipoReproduccionDetalleDto?> ObtenerPorIdAsync(int id)
        {
            TipoReproduccion? tipo = await _tipoReproduccionRepository.ObtenerPorIdAsync(id);

            if (tipo == null)
            {
                return null;
            }

            return ConvertirADetalleDto(tipo);
        }

        public async Task<ResultadoTipoReproduccionDto> CrearTipoReproduccionAsync(CrearTipoReproduccionDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Nombre))
            {
                return new ResultadoTipoReproduccionDto
                {
                    Exito = false,
                    Mensaje = "El nombre del tipo de reproducción es obligatorio."
                };
            }

            TipoReproduccion? existente = await _tipoReproduccionRepository.ObtenerPorNombreAsync(dto.Nombre);

            if (existente != null)
            {
                return new ResultadoTipoReproduccionDto
                {
                    Exito = false,
                    Mensaje = "Ya existe un tipo de reproducción con ese nombre."
                };
            }

            TipoReproduccion tipoReproduccion = new TipoReproduccion
            {
                Nombre = dto.Nombre,
                Descripcion = dto.Descripcion,
                Activo = true
            };

            await _tipoReproduccionRepository.CrearAsync(tipoReproduccion);

            return new ResultadoTipoReproduccionDto
            {
                Exito = true,
                Mensaje = "Tipo de reproducción creado correctamente.",
                TipoReproduccion = ConvertirADetalleDto(tipoReproduccion)
            };
        }

        public async Task<ResultadoTipoReproduccionDto> ActualizarTipoReproduccionAsync(int id, ActualizarTipoReproduccionDto dto)
        {
            TipoReproduccion? tipoReproduccion = await _tipoReproduccionRepository.ObtenerPorIdAsync(id);

            if (tipoReproduccion == null)
            {
                return new ResultadoTipoReproduccionDto
                {
                    Exito = false,
                    Mensaje = "El tipo de reproducción no existe."
                };
            }

            if (string.IsNullOrWhiteSpace(dto.Nombre))
            {
                return new ResultadoTipoReproduccionDto
                {
                    Exito = false,
                    Mensaje = "El nombre del tipo de reproducción es obligatorio."
                };
            }

            TipoReproduccion? existente = await _tipoReproduccionRepository.ObtenerPorNombreAsync(dto.Nombre);

            if (existente != null && existente.Id != id)
            {
                return new ResultadoTipoReproduccionDto
                {
                    Exito = false,
                    Mensaje = "Ya existe un tipo de reproducción con ese nombre."
                };
            }

            tipoReproduccion.Nombre = dto.Nombre;
            tipoReproduccion.Descripcion = dto.Descripcion;
            tipoReproduccion.Activo = dto.Activo;

            await _tipoReproduccionRepository.ActualizarAsync(tipoReproduccion);

            return new ResultadoTipoReproduccionDto
            {
                Exito = true,
                Mensaje = "Tipo de reproducción actualizado correctamente.",
                TipoReproduccion = ConvertirADetalleDto(tipoReproduccion)
            };
        }

        public async Task<ResultadoTipoReproduccionDto> EliminarTipoReproduccionAsync(int id)
        {
            TipoReproduccion? tipoReproduccion = await _tipoReproduccionRepository.ObtenerPorIdAsync(id);

            if (tipoReproduccion == null)
            {
                return new ResultadoTipoReproduccionDto
                {
                    Exito = false,
                    Mensaje = "El tipo de reproducción no existe."
                };
            }

            bool estaUsado = await _tipoReproduccionRepository.EstaUsadoEnServiciosAsync(id);

            if (estaUsado)
            {
                return new ResultadoTipoReproduccionDto
                {
                    Exito = false,
                    Mensaje = "No se puede eliminar el tipo de reproducción porque está siendo usado por uno o más servicios reproductivos."
                };
            }

            await _tipoReproduccionRepository.EliminarAsync(tipoReproduccion);

            return new ResultadoTipoReproduccionDto
            {
                Exito = true,
                Mensaje = "Tipo de reproducción eliminado correctamente."
            };
        }

        private TipoReproduccionDetalleDto ConvertirADetalleDto(TipoReproduccion tipoReproduccion)
        {
            return new TipoReproduccionDetalleDto
            {
                Id = tipoReproduccion.Id,
                Nombre = tipoReproduccion.Nombre,
                Descripcion = tipoReproduccion.Descripcion,
                Activo = tipoReproduccion.Activo
            };
        }
    }
}