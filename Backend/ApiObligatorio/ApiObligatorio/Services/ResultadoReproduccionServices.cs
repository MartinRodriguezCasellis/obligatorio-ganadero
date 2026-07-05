using ProyectoGanadero.DTOS.ResultadosReproduccion;
using ProyectoGanadero.Entity;
using ProyectoGanadero.Repositories;

namespace ProyectoGanadero.Services
{
    public class ResultadoReproduccionService
    {
        private readonly ResultadoReproduccionRepository _resultadoReproduccionRepository;

        public ResultadoReproduccionService(ResultadoReproduccionRepository resultadoReproduccionRepository)
        {
            _resultadoReproduccionRepository = resultadoReproduccionRepository;
        }

        public async Task<List<ResultadoReproduccionDetalleDto>> ObtenerTodosAsync()
        {
            List<ResultadoReproduccion> resultados = await _resultadoReproduccionRepository.ObtenerTodosAsync();

            return resultados.Select(r => ConvertirADetalleDto(r)).ToList();
        }

        public async Task<ResultadoReproduccionDetalleDto?> ObtenerPorIdAsync(int id)
        {
            ResultadoReproduccion? resultadoReproduccion = await _resultadoReproduccionRepository.ObtenerPorIdAsync(id);

            if (resultadoReproduccion == null)
            {
                return null;
            }

            return ConvertirADetalleDto(resultadoReproduccion);
        }

        public async Task<ResultadoResultadoReproduccionDto> CrearResultadoReproduccionAsync(CrearResultadoReproduccionDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Nombre))
            {
                return new ResultadoResultadoReproduccionDto
                {
                    Exito = false,
                    Mensaje = "El nombre del resultado de reproducción es obligatorio."
                };
            }

            ResultadoReproduccion? existente = await _resultadoReproduccionRepository.ObtenerPorNombreAsync(dto.Nombre);

            if (existente != null)
            {
                return new ResultadoResultadoReproduccionDto
                {
                    Exito = false,
                    Mensaje = "Ya existe un resultado de reproducción con ese nombre."
                };
            }

            ResultadoReproduccion resultadoReproduccion = new ResultadoReproduccion
            {
                Nombre = dto.Nombre,
                Descripcion = dto.Descripcion
            };

            await _resultadoReproduccionRepository.CrearAsync(resultadoReproduccion);

            return new ResultadoResultadoReproduccionDto
            {
                Exito = true,
                Mensaje = "Resultado de reproducción creado correctamente.",
                ResultadoReproduccion = ConvertirADetalleDto(resultadoReproduccion)
            };
        }

        public async Task<ResultadoResultadoReproduccionDto> ActualizarResultadoReproduccionAsync(int id, ActualizarResultadoReproduccionDto dto)
        {
            ResultadoReproduccion? resultadoReproduccion = await _resultadoReproduccionRepository.ObtenerPorIdAsync(id);

            if (resultadoReproduccion == null)
            {
                return new ResultadoResultadoReproduccionDto
                {
                    Exito = false,
                    Mensaje = "El resultado de reproducción no existe."
                };
            }

            if (string.IsNullOrWhiteSpace(dto.Nombre))
            {
                return new ResultadoResultadoReproduccionDto
                {
                    Exito = false,
                    Mensaje = "El nombre del resultado de reproducción es obligatorio."
                };
            }

            ResultadoReproduccion? existente = await _resultadoReproduccionRepository.ObtenerPorNombreAsync(dto.Nombre);

            if (existente != null && existente.Id != id)
            {
                return new ResultadoResultadoReproduccionDto
                {
                    Exito = false,
                    Mensaje = "Ya existe un resultado de reproducción con ese nombre."
                };
            }

            resultadoReproduccion.Nombre = dto.Nombre;
            resultadoReproduccion.Descripcion = dto.Descripcion;

            await _resultadoReproduccionRepository.ActualizarAsync(resultadoReproduccion);

            return new ResultadoResultadoReproduccionDto
            {
                Exito = true,
                Mensaje = "Resultado de reproducción actualizado correctamente.",
                ResultadoReproduccion = ConvertirADetalleDto(resultadoReproduccion)
            };
        }

        public async Task<ResultadoResultadoReproduccionDto> EliminarResultadoReproduccionAsync(int id)
        {
            ResultadoReproduccion? resultadoReproduccion = await _resultadoReproduccionRepository.ObtenerPorIdAsync(id);

            if (resultadoReproduccion == null)
            {
                return new ResultadoResultadoReproduccionDto
                {
                    Exito = false,
                    Mensaje = "El resultado de reproducción no existe."
                };
            }

            bool estaUsado = await _resultadoReproduccionRepository.EstaUsadoEnServiciosAsync(id);

            if (estaUsado)
            {
                return new ResultadoResultadoReproduccionDto
                {
                    Exito = false,
                    Mensaje = "No se puede eliminar el resultado de reproducción porque está siendo usado por uno o más servicios reproductivos."
                };
            }

            await _resultadoReproduccionRepository.EliminarAsync(resultadoReproduccion);

            return new ResultadoResultadoReproduccionDto
            {
                Exito = true,
                Mensaje = "Resultado de reproducción eliminado correctamente."
            };
        }

        private ResultadoReproduccionDetalleDto ConvertirADetalleDto(ResultadoReproduccion resultadoReproduccion)
        {
            return new ResultadoReproduccionDetalleDto
            {
                Id = resultadoReproduccion.Id,
                Nombre = resultadoReproduccion.Nombre,
                Descripcion = resultadoReproduccion.Descripcion
            };
        }
    }
}