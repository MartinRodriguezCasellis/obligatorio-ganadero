using ProyectoGanadero.DTOS.MovimientosPredio;
using ProyectoGanadero.Entity;
using ProyectoGanadero.Repositories;

namespace ProyectoGanadero.Services
{
    public class MovimientoPredioService
    {
        private readonly MovimientoPredioRepository _movimientoPredioRepository;

        public MovimientoPredioService(MovimientoPredioRepository movimientoPredioRepository)
        {
            _movimientoPredioRepository = movimientoPredioRepository;
        }

        public async Task<List<MovimientoPredioDetalleDto>> ObtenerTodosAsync()
        {
            List<MovimientoPredio> movimientos = await _movimientoPredioRepository.ObtenerTodosAsync();

            return movimientos.Select(m => ConvertirADetalleDto(m)).ToList();
        }

        public async Task<MovimientoPredioDetalleDto?> ObtenerPorIdAsync(int id)
        {
            MovimientoPredio? movimientoPredio = await _movimientoPredioRepository.ObtenerPorIdAsync(id);

            if (movimientoPredio == null)
            {
                return null;
            }

            return ConvertirADetalleDto(movimientoPredio);
        }

        public async Task<ResultadoMovimientoPredioDto> MoverAnimalAsync(MoverAnimalDto dto)
        {
            if (dto.Fecha == default)
            {
                return new ResultadoMovimientoPredioDto
                {
                    Exito = false,
                    Mensaje = "La fecha del movimiento es obligatoria."
                };
            }

            try
            {
                await _movimientoPredioRepository.MoverAnimalAsync(
                    dto.AnimalId,
                    dto.PredioNuevoId,
                    dto.Fecha,
                    dto.Observacion,
                    dto.RegistradoPorId
                );

                MovimientoPredio? movimientoActual = await _movimientoPredioRepository.ObtenerMovimientoActualPorAnimalAsync(dto.AnimalId);

                return new ResultadoMovimientoPredioDto
                {
                    Exito = true,
                    Mensaje = "Animal movido correctamente.",
                    MovimientoPredio = movimientoActual != null ? ConvertirADetalleDto(movimientoActual) : null
                };
            }
            catch (Exception ex)
            {
                return new ResultadoMovimientoPredioDto
                {
                    Exito = false,
                    Mensaje = ex.InnerException?.Message ?? ex.Message
                };
            }
        }

        private MovimientoPredioDetalleDto ConvertirADetalleDto(MovimientoPredio movimientoPredio)
        {
            return new MovimientoPredioDetalleDto
            {
                Id = movimientoPredio.Id,

                AnimalId = movimientoPredio.AnimalId,
                NumeroCaravanaAnimal = movimientoPredio.Animal != null ? movimientoPredio.Animal.NumeroCaravana : null,

                PredioId = movimientoPredio.PredioId,
                NombrePredio = movimientoPredio.Predio != null ? movimientoPredio.Predio.Nombre : string.Empty,

                FechaDesde = movimientoPredio.FechaDesde,
                FechaHasta = movimientoPredio.FechaHasta,

                Observacion = movimientoPredio.Observacion,

                RegistradoPorId = movimientoPredio.RegistradoPorId,
                NombreRegistradoPor = movimientoPredio.RegistradoPor != null
                    ? $"{movimientoPredio.RegistradoPor.Nombre} {movimientoPredio.RegistradoPor.Apellido}"
                    : string.Empty,

                FechaRegistro = movimientoPredio.FechaRegistro
            };
        }
    }
}