using ProyectoGanadero.DTOS.Celos;
using ProyectoGanadero.Entity;
using ProyectoGanadero.Repositories;

namespace ProyectoGanadero.Services
{
    public class CeloService
    {
        private readonly CeloRepository _celoRepository;

        public CeloService(CeloRepository celoRepository)
        {
            _celoRepository = celoRepository;
        }

        public async Task<List<CeloDetalleDto>> ObtenerTodosAsync()
        {
            List<Celo> celos = await _celoRepository.ObtenerTodosAsync();

            return celos.Select(c => ConvertirADetalleDto(c)).ToList();
        }

        public async Task<CeloDetalleDto?> ObtenerPorIdAsync(int id)
        {
            Celo? celo = await _celoRepository.ObtenerPorIdAsync(id);

            if (celo == null)
            {
                return null;
            }

            return ConvertirADetalleDto(celo);
        }

        public async Task<ResultadoCeloDto> CrearCeloAsync(CrearCeloDto dto)
        {
            string? error = await ValidarDatosCrearCelo(
                dto.AnimalId,
                dto.DetectadoPorId,
                dto.RegistradoPorId,
                dto.FechaDeteccion
            );

            if (error != null)
            {
                return new ResultadoCeloDto
                {
                    Exito = false,
                    Mensaje = error
                };
            }

            Celo celo = new Celo
            {
                AnimalId = dto.AnimalId,
                FechaDeteccion = dto.FechaDeteccion,
                FechaFin = null,
                DetectadoPorId = dto.DetectadoPorId,
                RegistradoPorId = dto.RegistradoPorId,
                Observacion = dto.Observacion,
                FechaRegistro = DateTime.Now
            };

            await _celoRepository.CrearAsync(celo);

            Celo? celoCreado = await _celoRepository.ObtenerPorIdAsync(celo.Id);

            return new ResultadoCeloDto
            {
                Exito = true,
                Mensaje = "Celo registrado correctamente.",
                Celo = ConvertirADetalleDto(celoCreado!)
            };
        }

        public async Task<ResultadoCeloDto> ActualizarCeloAsync(int id, ActualizarCeloDto dto)
        {
            Celo? celo = await _celoRepository.ObtenerPorIdAsync(id);

            if (celo == null)
            {
                return new ResultadoCeloDto
                {
                    Exito = false,
                    Mensaje = "El celo no existe."
                };
            }

            if (dto.FechaFin.HasValue && dto.FechaFin.Value <= celo.FechaDeteccion)
            {
                return new ResultadoCeloDto
                {
                    Exito = false,
                    Mensaje = "La fecha de fin debe ser posterior a la fecha de detección."
                };
            }

            celo.FechaFin = dto.FechaFin;
            celo.Observacion = dto.Observacion;

            await _celoRepository.ActualizarAsync(celo);

            Celo? celoActualizado = await _celoRepository.ObtenerPorIdAsync(id);

            return new ResultadoCeloDto
            {
                Exito = true,
                Mensaje = "Celo actualizado correctamente.",
                Celo = ConvertirADetalleDto(celoActualizado!)
            };
        }

        public async Task<ResultadoCeloDto> EditarCeloAdminAsync(int id, EditarCeloAdminDto dto)
        {
            Celo? celo = await _celoRepository.ObtenerPorIdAsync(id);

            if (celo == null)
            {
                return new ResultadoCeloDto
                {
                    Exito = false,
                    Mensaje = "El celo no existe."
                };
            }

            bool tieneServicios = await _celoRepository.TieneServiciosReproductivosAsync(id);

            if (tieneServicios && celo.AnimalId != dto.AnimalId)
            {
                return new ResultadoCeloDto
                {
                    Exito = false,
                    Mensaje = "No se puede cambiar el animal del celo porque ya tiene servicios reproductivos asociados."
                };
            }

            string? error = await ValidarDatosEditarAdminCelo(
                dto.AnimalId,
                dto.DetectadoPorId,
                dto.RegistradoPorId,
                dto.FechaDeteccion,
                dto.FechaFin
            );

            if (error != null)
            {
                return new ResultadoCeloDto
                {
                    Exito = false,
                    Mensaje = error
                };
            }

            celo.AnimalId = dto.AnimalId;
            celo.FechaDeteccion = dto.FechaDeteccion;
            celo.FechaFin = dto.FechaFin;
            celo.DetectadoPorId = dto.DetectadoPorId;
            celo.RegistradoPorId = dto.RegistradoPorId;
            celo.Observacion = dto.Observacion;

            await _celoRepository.ActualizarAsync(celo);

            Celo? celoActualizado = await _celoRepository.ObtenerPorIdAsync(id);

            return new ResultadoCeloDto
            {
                Exito = true,
                Mensaje = "Celo editado correctamente.",
                Celo = ConvertirADetalleDto(celoActualizado!)
            };
        }

        public async Task<ResultadoCeloDto> EliminarCeloAsync(int id)
        {
            Celo? celo = await _celoRepository.ObtenerPorIdAsync(id);

            if (celo == null)
            {
                return new ResultadoCeloDto
                {
                    Exito = false,
                    Mensaje = "El celo no existe."
                };
            }

            bool tieneServicios = await _celoRepository.TieneServiciosReproductivosAsync(id);

            if (tieneServicios)
            {
                return new ResultadoCeloDto
                {
                    Exito = false,
                    Mensaje = "No se puede eliminar el celo porque tiene servicios reproductivos asociados."
                };
            }

            await _celoRepository.EliminarAsync(celo);

            return new ResultadoCeloDto
            {
                Exito = true,
                Mensaje = "Celo eliminado correctamente."
            };
        }

        private async Task<string?> ValidarDatosCrearCelo(
            int animalId,
            int detectadoPorId,
            int registradoPorId,
            DateTime fechaDeteccion)
        {
            if (!await _celoRepository.ExisteAnimalActivoAsync(animalId))
            {
                return "El animal indicado no existe o está inactivo.";
            }

            if (!await _celoRepository.AnimalActivoEsHembraAsync(animalId))
            {
                return "Solo se puede registrar celo en animales hembras.";
            }

            if (!await _celoRepository.ExisteUsuarioActivoAsync(detectadoPorId))
            {
                return "El usuario que detectó el celo no existe o está inactivo.";
            }

            if (!await _celoRepository.ExisteUsuarioActivoAsync(registradoPorId))
            {
                return "El usuario que registra el celo no existe o está inactivo.";
            }

            if (fechaDeteccion == default)
            {
                return "La fecha de detección es obligatoria.";
            }

            return null;
        }

        private async Task<string?> ValidarDatosEditarAdminCelo(
            int animalId,
            int detectadoPorId,
            int registradoPorId,
            DateTime fechaDeteccion,
            DateTime? fechaFin)
        {
            if (!await _celoRepository.ExisteAnimalActivoAsync(animalId))
            {
                return "El animal indicado no existe o está inactivo.";
            }

            if (!await _celoRepository.AnimalActivoEsHembraAsync(animalId))
            {
                return "Solo se puede registrar celo en animales hembras.";
            }

            if (!await _celoRepository.ExisteUsuarioActivoAsync(detectadoPorId))
            {
                return "El usuario que detectó el celo no existe o está inactivo.";
            }

            if (!await _celoRepository.ExisteUsuarioActivoAsync(registradoPorId))
            {
                return "El usuario que registra el celo no existe o está inactivo.";
            }

            if (fechaDeteccion == default)
            {
                return "La fecha de detección es obligatoria.";
            }

            if (fechaFin.HasValue && fechaFin.Value <= fechaDeteccion)
            {
                return "La fecha de fin debe ser posterior a la fecha de detección.";
            }

            return null;
        }

        private CeloDetalleDto ConvertirADetalleDto(Celo celo)
        {
            return new CeloDetalleDto
            {
                Id = celo.Id,

                AnimalId = celo.AnimalId,
                NumeroCaravanaAnimal = celo.Animal != null ? celo.Animal.NumeroCaravana : null,

                FechaDeteccion = celo.FechaDeteccion,
                FechaFin = celo.FechaFin,

                DetectadoPorId = celo.DetectadoPorId,
                NombreDetectadoPor = celo.DetectadoPor != null
                    ? $"{celo.DetectadoPor.Nombre} {celo.DetectadoPor.Apellido}"
                    : string.Empty,

                RegistradoPorId = celo.RegistradoPorId,
                NombreRegistradoPor = celo.RegistradoPor != null
                    ? $"{celo.RegistradoPor.Nombre} {celo.RegistradoPor.Apellido}"
                    : string.Empty,

                Observacion = celo.Observacion,

                FechaRegistro = celo.FechaRegistro
            };
        }
    }
}