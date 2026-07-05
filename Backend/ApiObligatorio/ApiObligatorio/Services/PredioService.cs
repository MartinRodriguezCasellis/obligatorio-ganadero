using ProyectoGanadero.DTOS.Predios;
using ProyectoGanadero.Entity;
using ProyectoGanadero.Repositories;

namespace ProyectoGanadero.Services
{
    public class PredioService
    {
        private readonly PredioRepository _predioRepository;

        public PredioService(PredioRepository predioRepository)
        {
            _predioRepository = predioRepository;
        }

        public async Task<List<PredioDetalleDto>> ObtenerTodosAsync()
        {
            List<Predio> predios = await _predioRepository.ObtenerTodosAsync();

            return predios.Select(p => ConvertirADetalleDto(p)).ToList();
        }

        public async Task<PredioDetalleDto?> ObtenerPorIdAsync(int id)
        {
            Predio? predio = await _predioRepository.ObtenerPorIdAsync(id);

            if (predio == null)
            {
                return null;
            }

            return ConvertirADetalleDto(predio);
        }

        public async Task<ResultadoPredioDto> CrearPredioAsync(CrearPredioDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Nombre))
            {
                return new ResultadoPredioDto
                {
                    Exito = false,
                    Mensaje = "El nombre del predio es obligatorio."
                };
            }

            Predio? existente = await _predioRepository.ObtenerPorNombreAsync(dto.Nombre);

            if (existente != null)
            {
                return new ResultadoPredioDto
                {
                    Exito = false,
                    Mensaje = "Ya existe un predio con ese nombre."
                };
            }

            Predio predio = new Predio
            {
                Nombre = dto.Nombre,
                Descripcion = dto.Descripcion,
                Ubicacion = dto.Ubicacion,
                Activo = true
            };

            await _predioRepository.CrearAsync(predio);

            return new ResultadoPredioDto
            {
                Exito = true,
                Mensaje = "Predio creado correctamente.",
                Predio = ConvertirADetalleDto(predio)
            };
        }

        public async Task<ResultadoPredioDto> ActualizarPredioAsync(int id, ActualizarPredioDto dto)
        {
            Predio? predio = await _predioRepository.ObtenerPorIdAsync(id);

            if (predio == null)
            {
                return new ResultadoPredioDto
                {
                    Exito = false,
                    Mensaje = "El predio no existe."
                };
            }

            if (string.IsNullOrWhiteSpace(dto.Nombre))
            {
                return new ResultadoPredioDto
                {
                    Exito = false,
                    Mensaje = "El nombre del predio es obligatorio."
                };
            }

            Predio? existente = await _predioRepository.ObtenerPorNombreAsync(dto.Nombre);

            if (existente != null && existente.Id != id)
            {
                return new ResultadoPredioDto
                {
                    Exito = false,
                    Mensaje = "Ya existe un predio con ese nombre."
                };
            }

            predio.Nombre = dto.Nombre;
            predio.Descripcion = dto.Descripcion;
            predio.Ubicacion = dto.Ubicacion;
            predio.Activo = dto.Activo;

            await _predioRepository.ActualizarAsync(predio);

            return new ResultadoPredioDto
            {
                Exito = true,
                Mensaje = "Predio actualizado correctamente.",
                Predio = ConvertirADetalleDto(predio)
            };
        }

        public async Task<ResultadoPredioDto> EliminarPredioAsync(int id)
        {
            Predio? predio = await _predioRepository.ObtenerPorIdAsync(id);

            if (predio == null)
            {
                return new ResultadoPredioDto
                {
                    Exito = false,
                    Mensaje = "El predio no existe."
                };
            }

            bool estaUsado = await _predioRepository.EstaUsadoEnMovimientosAsync(id);

            if (estaUsado)
            {
                return new ResultadoPredioDto
                {
                    Exito = false,
                    Mensaje = "No se puede eliminar el predio porque está siendo usado por uno o más movimientos de predio."
                };
            }

            await _predioRepository.EliminarAsync(predio);

            return new ResultadoPredioDto
            {
                Exito = true,
                Mensaje = "Predio eliminado correctamente."
            };
        }
        private PredioDetalleDto ConvertirADetalleDto(Predio predio)
        {
            return new PredioDetalleDto
            {
                Id = predio.Id,
                Nombre = predio.Nombre,
                Descripcion = predio.Descripcion,
                Ubicacion = predio.Ubicacion,
                Activo = predio.Activo
            };
        }
    }
}