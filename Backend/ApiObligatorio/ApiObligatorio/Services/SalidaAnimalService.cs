using ProyectoGanadero.DTOS.SalidasAnimal;
using ProyectoGanadero.Entity;
using ProyectoGanadero.Repositories;

namespace ProyectoGanadero.Services
{
    public class SalidaAnimalService
    {
        private readonly SalidaAnimalRepository _salidaAnimalRepository;

        public SalidaAnimalService(SalidaAnimalRepository salidaAnimalRepository)
        {
            _salidaAnimalRepository = salidaAnimalRepository;
        }

        public async Task<List<SalidaAnimalDetalleDto>> ObtenerTodasAsync()
        {
            List<SalidaAnimal> salidas = await _salidaAnimalRepository.ObtenerTodasAsync();

            return salidas.Select(s => ConvertirADetalleDto(s)).ToList();
        }

        public async Task<SalidaAnimalDetalleDto?> ObtenerPorIdAsync(int id)
        {
            SalidaAnimal? salidaAnimal = await _salidaAnimalRepository.ObtenerPorIdAsync(id);

            if (salidaAnimal == null)
            {
                return null;
            }

            return ConvertirADetalleDto(salidaAnimal);
        }

        public async Task<ResultadoSalidaAnimalDto> CrearSalidaAnimalAsync(CrearSalidaAnimalDto dto)
        {
            string? error = await ValidarDatosCrear(dto);

            if (error != null)
            {
                return new ResultadoSalidaAnimalDto
                {
                    Exito = false,
                    Mensaje = error
                };
            }

            SalidaAnimal salidaAnimal = new SalidaAnimal
            {
                AnimalId = dto.AnimalId,
                TipoSalidaAnimalId = dto.TipoSalidaAnimalId,
                Fecha = dto.Fecha,
                Motivo = dto.Motivo,
                Observacion = dto.Observacion,
                RegistradoPorId = dto.RegistradoPorId,
                FechaRegistro = DateTime.Now
            };

            try
            {
                await _salidaAnimalRepository.CrearAsync(salidaAnimal);

                SalidaAnimal? salidaCreada = await _salidaAnimalRepository.ObtenerPorIdAsync(salidaAnimal.Id);

                return new ResultadoSalidaAnimalDto
                {
                    Exito = true,
                    Mensaje = "Salida de animal registrada correctamente.",
                    SalidaAnimal = ConvertirADetalleDto(salidaCreada!)
                };
            }
            catch (Exception ex)
            {
                return new ResultadoSalidaAnimalDto
                {
                    Exito = false,
                    Mensaje = ex.InnerException?.Message ?? ex.Message
                };
            }
        }

        public async Task<ResultadoSalidaAnimalDto> ActualizarSalidaAnimalAsync(int id, ActualizarSalidaAnimalDto dto)
        {
            SalidaAnimal? salidaAnimal = await _salidaAnimalRepository.ObtenerPorIdAsync(id);

            if (salidaAnimal == null)
            {
                return new ResultadoSalidaAnimalDto
                {
                    Exito = false,
                    Mensaje = "La salida del animal no existe."
                };
            }

            if (!await _salidaAnimalRepository.ExisteUsuarioActivoAsync(dto.RegistradoPorId))
            {
                return new ResultadoSalidaAnimalDto
                {
                    Exito = false,
                    Mensaje = "El usuario que registra no existe o está inactivo."
                };
            }

            salidaAnimal.Motivo = dto.Motivo;
            salidaAnimal.Observacion = dto.Observacion;
            salidaAnimal.RegistradoPorId = dto.RegistradoPorId;

            await _salidaAnimalRepository.ActualizarAsync(salidaAnimal);

            SalidaAnimal? salidaActualizada = await _salidaAnimalRepository.ObtenerPorIdAsync(id);

            return new ResultadoSalidaAnimalDto
            {
                Exito = true,
                Mensaje = "Salida de animal actualizada correctamente.",
                SalidaAnimal = ConvertirADetalleDto(salidaActualizada!)
            };
        }

        public async Task<ResultadoSalidaAnimalDto> EditarSalidaAnimalAdminAsync(int id, EditarSalidaAnimalAdminDto dto)
        {
            SalidaAnimal? salidaAnimal = await _salidaAnimalRepository.ObtenerPorIdAsync(id);

            if (salidaAnimal == null)
            {
                return new ResultadoSalidaAnimalDto
                {
                    Exito = false,
                    Mensaje = "La salida del animal no existe."
                };
            }

            string? error = await ValidarDatosEditarAdmin(salidaAnimal, dto);

            if (error != null)
            {
                return new ResultadoSalidaAnimalDto
                {
                    Exito = false,
                    Mensaje = error
                };
            }

            salidaAnimal.TipoSalidaAnimalId = dto.TipoSalidaAnimalId;
            salidaAnimal.Fecha = dto.Fecha;
            salidaAnimal.Motivo = dto.Motivo;
            salidaAnimal.Observacion = dto.Observacion;
            salidaAnimal.RegistradoPorId = dto.RegistradoPorId;

            await _salidaAnimalRepository.ActualizarAsync(salidaAnimal);

            SalidaAnimal? salidaActualizada = await _salidaAnimalRepository.ObtenerPorIdAsync(id);

            return new ResultadoSalidaAnimalDto
            {
                Exito = true,
                Mensaje = "Salida de animal editada correctamente.",
                SalidaAnimal = ConvertirADetalleDto(salidaActualizada!)
            };
        }

        private async Task<string?> ValidarDatosCrear(CrearSalidaAnimalDto dto)
        {
            if (!await _salidaAnimalRepository.ExisteAnimalActivoAsync(dto.AnimalId))
            {
                return "El animal indicado no existe o ya está inactivo.";
            }

            if (await _salidaAnimalRepository.TieneSalidaRegistradaAsync(dto.AnimalId))
            {
                return "El animal ya tiene una salida registrada.";
            }

            if (!await _salidaAnimalRepository.ExisteTipoSalidaAnimalActivoAsync(dto.TipoSalidaAnimalId))
            {
                return "El tipo de salida indicado no existe o está inactivo.";
            }

            if (dto.Fecha == default)
            {
                return "La fecha de salida es obligatoria.";
            }

            if (dto.Fecha > DateTime.Now)
            {
                return "La fecha de salida no puede ser futura.";
            }

            MovimientoPredio? movimientoActual = await _salidaAnimalRepository.ObtenerMovimientoActualPorAnimalAsync(dto.AnimalId);

            if (movimientoActual == null)
            {
                return "El animal no tiene un predio actual registrado.";
            }

            if (dto.Fecha < movimientoActual.FechaDesde)
            {
                return "La fecha de salida no puede ser anterior a la fecha de ingreso al predio actual.";
            }

            if (!await _salidaAnimalRepository.ExisteUsuarioActivoAsync(dto.RegistradoPorId))
            {
                return "El usuario que registra no existe o está inactivo.";
            }

            return null;
        }

        private async Task<string?> ValidarDatosEditarAdmin(
            SalidaAnimal salidaAnimal,
            EditarSalidaAnimalAdminDto dto)
        {
            if (!await _salidaAnimalRepository.ExisteTipoSalidaAnimalActivoAsync(dto.TipoSalidaAnimalId))
            {
                return "El tipo de salida indicado no existe o está inactivo.";
            }

            if (dto.Fecha == default)
            {
                return "La fecha de salida es obligatoria.";
            }

            if (dto.Fecha > DateTime.Now)
            {
                return "La fecha de salida no puede ser futura.";
            }

            MovimientoPredio? ultimoMovimiento = await _salidaAnimalRepository.ObtenerUltimoMovimientoPorAnimalAsync(salidaAnimal.AnimalId);

            if (ultimoMovimiento == null)
            {
                return "El animal no tiene movimientos de predio registrados.";
            }

            if (dto.Fecha < ultimoMovimiento.FechaDesde)
            {
                return "La fecha de salida no puede ser anterior a la fecha de ingreso al último predio.";
            }

            if (!await _salidaAnimalRepository.ExisteUsuarioActivoAsync(dto.RegistradoPorId))
            {
                return "El usuario que registra no existe o está inactivo.";
            }

            return null;
        }

        private SalidaAnimalDetalleDto ConvertirADetalleDto(SalidaAnimal salidaAnimal)
        {
            return new SalidaAnimalDetalleDto
            {
                Id = salidaAnimal.Id,

                AnimalId = salidaAnimal.AnimalId,
                NumeroCaravanaAnimal = salidaAnimal.Animal != null
                    ? salidaAnimal.Animal.NumeroCaravana
                    : null,

                TipoSalidaAnimalId = salidaAnimal.TipoSalidaAnimalId,
                NombreTipoSalidaAnimal = salidaAnimal.TipoSalidaAnimal != null
                    ? salidaAnimal.TipoSalidaAnimal.Nombre
                    : string.Empty,

                Fecha = salidaAnimal.Fecha,

                Motivo = salidaAnimal.Motivo,

                Observacion = salidaAnimal.Observacion,

                RegistradoPorId = salidaAnimal.RegistradoPorId,
                NombreRegistradoPor = salidaAnimal.RegistradoPor != null
                    ? $"{salidaAnimal.RegistradoPor.Nombre} {salidaAnimal.RegistradoPor.Apellido}"
                    : string.Empty,

                FechaRegistro = salidaAnimal.FechaRegistro,

                TieneProduccionCarne = salidaAnimal.ProduccionCarne != null
            };
        }
    }
}