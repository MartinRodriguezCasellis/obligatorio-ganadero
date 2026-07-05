using ProyectoGanadero.DTOS.ProduccionesLeche;
using ProyectoGanadero.Entity;
using ProyectoGanadero.Repositories;

namespace ProyectoGanadero.Services
{
    public class ProduccionLecheService
    {
        private readonly ProduccionLecheRepository _produccionLecheRepository;

        public ProduccionLecheService(ProduccionLecheRepository produccionLecheRepository)
        {
            _produccionLecheRepository = produccionLecheRepository;
        }

        public async Task<List<ProduccionLecheDetalleDto>> ObtenerTodasAsync()
        {
            List<ProduccionLeche> producciones = await _produccionLecheRepository.ObtenerTodasAsync();

            return producciones.Select(p => ConvertirADetalleDto(p)).ToList();
        }

        public async Task<ProduccionLecheDetalleDto?> ObtenerPorIdAsync(int id)
        {
            ProduccionLeche? produccion = await _produccionLecheRepository.ObtenerPorIdAsync(id);

            if (produccion == null)
            {
                return null;
            }

            return ConvertirADetalleDto(produccion);
        }

        public async Task<List<ProduccionLecheDetalleDto>> ObtenerPorAnimalAsync(int animalId)
        {
            List<ProduccionLeche> producciones = await _produccionLecheRepository.ObtenerPorAnimalAsync(animalId);

            return producciones.Select(p => ConvertirADetalleDto(p)).ToList();
        }

        public async Task<ResultadoProduccionLecheDto> CrearProduccionLecheAsync(CrearProduccionLecheDto dto)
        {
            string? error = await ValidarDatosProduccionLeche(
                dto.AnimalId,
                dto.Fecha,
                dto.CantidadDeLitros,
                dto.RegistradoPorId
            );

            if (error != null)
            {
                return new ResultadoProduccionLecheDto
                {
                    Exito = false,
                    Mensaje = error
                };
            }

            ProduccionLeche produccionLeche = new ProduccionLeche
            {
                AnimalId = dto.AnimalId,
                Fecha = dto.Fecha,
                CantidadDeLitros = dto.CantidadDeLitros,
                Observacion = dto.Observacion,
                RegistradoPorId = dto.RegistradoPorId,
                FechaRegistro = DateTime.Now
            };

            try
            {
                await _produccionLecheRepository.CrearAsync(produccionLeche);

                ProduccionLeche? produccionCreada = await _produccionLecheRepository.ObtenerPorIdAsync(produccionLeche.Id);

                return new ResultadoProduccionLecheDto
                {
                    Exito = true,
                    Mensaje = "Producción de leche registrada correctamente.",
                    ProduccionLeche = ConvertirADetalleDto(produccionCreada!)
                };
            }
            catch (Exception ex)
            {
                return new ResultadoProduccionLecheDto
                {
                    Exito = false,
                    Mensaje = ex.InnerException?.Message ?? ex.Message
                };
            }
        }

        public async Task<ResultadoProduccionLecheDto> ActualizarProduccionLecheAsync(int id, ActualizarProduccionLecheDto dto)
        {
            ProduccionLeche? produccionLeche = await _produccionLecheRepository.ObtenerPorIdAsync(id);

            if (produccionLeche == null)
            {
                return new ResultadoProduccionLecheDto
                {
                    Exito = false,
                    Mensaje = "La producción de leche no existe."
                };
            }

            string? error = await ValidarDatosProduccionLeche(
                dto.AnimalId,
                dto.Fecha,
                dto.CantidadDeLitros,
                dto.RegistradoPorId
            );

            if (error != null)
            {
                return new ResultadoProduccionLecheDto
                {
                    Exito = false,
                    Mensaje = error
                };
            }

            produccionLeche.AnimalId = dto.AnimalId;
            produccionLeche.Fecha = dto.Fecha;
            produccionLeche.CantidadDeLitros = dto.CantidadDeLitros;
            produccionLeche.Observacion = dto.Observacion;
            produccionLeche.RegistradoPorId = dto.RegistradoPorId;

            try
            {
                await _produccionLecheRepository.ActualizarAsync(produccionLeche);

                ProduccionLeche? produccionActualizada = await _produccionLecheRepository.ObtenerPorIdAsync(id);

                return new ResultadoProduccionLecheDto
                {
                    Exito = true,
                    Mensaje = "Producción de leche actualizada correctamente.",
                    ProduccionLeche = ConvertirADetalleDto(produccionActualizada!)
                };
            }
            catch (Exception ex)
            {
                return new ResultadoProduccionLecheDto
                {
                    Exito = false,
                    Mensaje = ex.InnerException?.Message ?? ex.Message
                };
            }
        }

        public async Task<ResultadoProduccionLecheDto> EliminarProduccionLecheAsync(int id)
        {
            ProduccionLeche? produccionLeche = await _produccionLecheRepository.ObtenerPorIdAsync(id);

            if (produccionLeche == null)
            {
                return new ResultadoProduccionLecheDto
                {
                    Exito = false,
                    Mensaje = "La producción de leche no existe."
                };
            }

            await _produccionLecheRepository.EliminarAsync(produccionLeche);

            return new ResultadoProduccionLecheDto
            {
                Exito = true,
                Mensaje = "Producción de leche eliminada correctamente."
            };
        }

        private async Task<string?> ValidarDatosProduccionLeche(
            int animalId,
            DateTime fecha,
            decimal cantidadDeLitros,
            int registradoPorId)
        {
            if (!await _produccionLecheRepository.AnimalActivoEsHembraAsync(animalId))
            {
                return "El animal indicado no existe, está inactivo o no es hembra.";
            }

            if (fecha == default)
            {
                return "La fecha de producción es obligatoria.";
            }

            if (fecha > DateTime.Now)
            {
                return "La fecha de producción no puede ser futura.";
            }

            if (cantidadDeLitros <= 0)
            {
                return "La cantidad de litros debe ser mayor a 0.";
            }

            if (!await _produccionLecheRepository.ExisteUsuarioActivoAsync(registradoPorId))
            {
                return "El usuario que registra no existe o está inactivo.";
            }

            return null;
        }

        private ProduccionLecheDetalleDto ConvertirADetalleDto(ProduccionLeche produccionLeche)
        {
            return new ProduccionLecheDetalleDto
            {
                Id = produccionLeche.Id,

                AnimalId = produccionLeche.AnimalId,
                NumeroCaravanaAnimal = produccionLeche.Animal != null
                    ? produccionLeche.Animal.NumeroCaravana
                    : null,

                Fecha = produccionLeche.Fecha,

                CantidadDeLitros = produccionLeche.CantidadDeLitros,

                Observacion = produccionLeche.Observacion,

                RegistradoPorId = produccionLeche.RegistradoPorId,
                NombreRegistradoPor = produccionLeche.RegistradoPor != null
                    ? $"{produccionLeche.RegistradoPor.Nombre} {produccionLeche.RegistradoPor.Apellido}"
                    : string.Empty,

                FechaRegistro = produccionLeche.FechaRegistro
            };
        }
    }
}