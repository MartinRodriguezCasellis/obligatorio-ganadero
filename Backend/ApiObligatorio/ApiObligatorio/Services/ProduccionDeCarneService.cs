using ProyectoGanadero.DTOS.ProduccionesCarne;
using ProyectoGanadero.Entity;
using ProyectoGanadero.Repositories;

namespace ProyectoGanadero.Services
{
    public class ProduccionCarneService
    {
        private readonly ProduccionCarneRepository _produccionCarneRepository;

        public ProduccionCarneService(ProduccionCarneRepository produccionCarneRepository)
        {
            _produccionCarneRepository = produccionCarneRepository;
        }

        public async Task<List<ProduccionCarneDetalleDto>> ObtenerTodasAsync()
        {
            List<ProduccionCarne> producciones = await _produccionCarneRepository.ObtenerTodasAsync();

            return producciones.Select(p => ConvertirADetalleDto(p)).ToList();
        }

        public async Task<ProduccionCarneDetalleDto?> ObtenerPorIdAsync(int id)
        {
            ProduccionCarne? produccionCarne = await _produccionCarneRepository.ObtenerPorIdAsync(id);

            if (produccionCarne == null)
            {
                return null;
            }

            return ConvertirADetalleDto(produccionCarne);
        }

        public async Task<ProduccionCarneDetalleDto?> ObtenerPorSalidaAnimalIdAsync(int salidaAnimalId)
        {
            ProduccionCarne? produccionCarne = await _produccionCarneRepository.ObtenerPorSalidaAnimalIdAsync(salidaAnimalId);

            if (produccionCarne == null)
            {
                return null;
            }

            return ConvertirADetalleDto(produccionCarne);
        }

        public async Task<ResultadoProduccionCarneDto> CrearProduccionCarneAsync(CrearProduccionCarneDto dto)
        {
            string? error = await ValidarDatosCrear(dto);

            if (error != null)
            {
                return new ResultadoProduccionCarneDto
                {
                    Exito = false,
                    Mensaje = error
                };
            }

            TipoSalidaAnimal? tipoFaena = await _produccionCarneRepository.ObtenerTipoSalidaFaenaAsync();

            if (tipoFaena == null)
            {
                return new ResultadoProduccionCarneDto
                {
                    Exito = false,
                    Mensaje = "No existe un tipo de salida activo llamado Faena."
                };
            }

            SalidaAnimal salidaAnimal = new SalidaAnimal
            {
                AnimalId = dto.AnimalId,
                TipoSalidaAnimalId = tipoFaena.Id,
                Fecha = dto.FechaSalida,
                Motivo = dto.MotivoSalida,
                Observacion = dto.ObservacionSalida,
                RegistradoPorId = dto.RegistradoPorId,
                FechaRegistro = DateTime.Now
            };

            ProduccionCarne produccionCarne = new ProduccionCarne
            {
                PesoVivoKg = dto.PesoVivoKg,
                KilosCarneObtenidos = dto.KilosCarneObtenidos,
                Observacion = dto.ObservacionProduccion,
                RegistradoPorId = dto.RegistradoPorId,
                FechaRegistro = DateTime.Now
            };

            try
            {
                await _produccionCarneRepository.CrearProduccionCarneConSalidaAsync(
                    salidaAnimal,
                    produccionCarne
                );

                ProduccionCarne? produccionCreada = await _produccionCarneRepository.ObtenerPorIdAsync(produccionCarne.Id);

                return new ResultadoProduccionCarneDto
                {
                    Exito = true,
                    Mensaje = "Producción de carne registrada correctamente.",
                    ProduccionCarne = ConvertirADetalleDto(produccionCreada!)
                };
            }
            catch (Exception ex)
            {
                return new ResultadoProduccionCarneDto
                {
                    Exito = false,
                    Mensaje = ex.InnerException?.Message ?? ex.Message
                };
            }
        }

        public async Task<ResultadoProduccionCarneDto> ActualizarProduccionCarneAsync(int id, ActualizarProduccionCarneDto dto)
        {
            ProduccionCarne? produccionCarne = await _produccionCarneRepository.ObtenerPorIdAsync(id);

            if (produccionCarne == null)
            {
                return new ResultadoProduccionCarneDto
                {
                    Exito = false,
                    Mensaje = "La producción de carne no existe."
                };
            }

            string? error = await ValidarDatosActualizar(dto);

            if (error != null)
            {
                return new ResultadoProduccionCarneDto
                {
                    Exito = false,
                    Mensaje = error
                };
            }

            produccionCarne.PesoVivoKg = dto.PesoVivoKg;
            produccionCarne.KilosCarneObtenidos = dto.KilosCarneObtenidos;
            produccionCarne.Observacion = dto.ObservacionProduccion;
            produccionCarne.RegistradoPorId = dto.RegistradoPorId;

            if (produccionCarne.SalidaAnimal != null)
            {
                produccionCarne.SalidaAnimal.Motivo = dto.MotivoSalida;
                produccionCarne.SalidaAnimal.Observacion = dto.ObservacionSalida;
                produccionCarne.SalidaAnimal.RegistradoPorId = dto.RegistradoPorId;
            }

            await _produccionCarneRepository.ActualizarAsync(produccionCarne);

            ProduccionCarne? produccionActualizada = await _produccionCarneRepository.ObtenerPorIdAsync(id);

            return new ResultadoProduccionCarneDto
            {
                Exito = true,
                Mensaje = "Producción de carne actualizada correctamente.",
                ProduccionCarne = ConvertirADetalleDto(produccionActualizada!)
            };
        }

        public async Task<ResultadoProduccionCarneDto> EliminarProduccionCarneAsync(int id)
        {
            ProduccionCarne? produccionCarne = await _produccionCarneRepository.ObtenerPorIdAsync(id);

            if (produccionCarne == null)
            {
                return new ResultadoProduccionCarneDto
                {
                    Exito = false,
                    Mensaje = "La producción de carne no existe."
                };
            }

            await _produccionCarneRepository.EliminarAsync(produccionCarne);

            return new ResultadoProduccionCarneDto
            {
                Exito = true,
                Mensaje = "Producción de carne eliminada correctamente. La salida del animal no se elimina ni se revierte."
            };
        }

        private async Task<string?> ValidarDatosCrear(CrearProduccionCarneDto dto)
        {
            if (!await _produccionCarneRepository.ExisteAnimalActivoAsync(dto.AnimalId))
            {
                return "El animal indicado no existe o ya está inactivo.";
            }

            if (await _produccionCarneRepository.TieneSalidaRegistradaAsync(dto.AnimalId))
            {
                return "El animal ya tiene una salida registrada.";
            }

            if (dto.FechaSalida == default)
            {
                return "La fecha de salida es obligatoria.";
            }

            if (dto.FechaSalida > DateTime.Now)
            {
                return "La fecha de salida no puede ser futura.";
            }

            MovimientoPredio? movimientoActual = await _produccionCarneRepository.ObtenerMovimientoActualPorAnimalAsync(dto.AnimalId);

            if (movimientoActual == null)
            {
                return "El animal no tiene un predio actual registrado.";
            }

            if (dto.FechaSalida < movimientoActual.FechaDesde)
            {
                return "La fecha de salida no puede ser anterior a la fecha de ingreso al predio actual.";
            }

            if (dto.PesoVivoKg.HasValue && dto.PesoVivoKg.Value <= 0)
            {
                return "El peso vivo debe ser mayor a 0.";
            }

            if (dto.KilosCarneObtenidos <= 0)
            {
                return "Los kilos de carne obtenidos deben ser mayores a 0.";
            }

            if (dto.PesoVivoKg.HasValue && dto.KilosCarneObtenidos > dto.PesoVivoKg.Value)
            {
                return "Los kilos de carne obtenidos no pueden ser mayores al peso vivo.";
            }

            if (!await _produccionCarneRepository.ExisteUsuarioActivoAsync(dto.RegistradoPorId))
            {
                return "El usuario que registra no existe o está inactivo.";
            }

            return null;
        }

        private async Task<string?> ValidarDatosActualizar(ActualizarProduccionCarneDto dto)
        {
            if (dto.PesoVivoKg.HasValue && dto.PesoVivoKg.Value <= 0)
            {
                return "El peso vivo debe ser mayor a 0.";
            }

            if (dto.KilosCarneObtenidos <= 0)
            {
                return "Los kilos de carne obtenidos deben ser mayores a 0.";
            }

            if (dto.PesoVivoKg.HasValue && dto.KilosCarneObtenidos > dto.PesoVivoKg.Value)
            {
                return "Los kilos de carne obtenidos no pueden ser mayores al peso vivo.";
            }

            if (!await _produccionCarneRepository.ExisteUsuarioActivoAsync(dto.RegistradoPorId))
            {
                return "El usuario que registra no existe o está inactivo.";
            }

            return null;
        }

        private ProduccionCarneDetalleDto ConvertirADetalleDto(ProduccionCarne produccionCarne)
        {
            return new ProduccionCarneDetalleDto
            {
                Id = produccionCarne.Id,

                SalidaAnimalId = produccionCarne.SalidaAnimalId,

                AnimalId = produccionCarne.SalidaAnimal != null
                    ? produccionCarne.SalidaAnimal.AnimalId
                    : 0,

                NumeroCaravanaAnimal = produccionCarne.SalidaAnimal != null &&
                                       produccionCarne.SalidaAnimal.Animal != null
                    ? produccionCarne.SalidaAnimal.Animal.NumeroCaravana
                    : null,

                TipoSalidaAnimalId = produccionCarne.SalidaAnimal != null
                    ? produccionCarne.SalidaAnimal.TipoSalidaAnimalId
                    : 0,

                NombreTipoSalidaAnimal = produccionCarne.SalidaAnimal != null &&
                                          produccionCarne.SalidaAnimal.TipoSalidaAnimal != null
                    ? produccionCarne.SalidaAnimal.TipoSalidaAnimal.Nombre
                    : string.Empty,

                FechaSalidaAnimal = produccionCarne.SalidaAnimal != null
                    ? produccionCarne.SalidaAnimal.Fecha
                    : default,

                MotivoSalida = produccionCarne.SalidaAnimal != null
                    ? produccionCarne.SalidaAnimal.Motivo
                    : null,

                ObservacionSalida = produccionCarne.SalidaAnimal != null
                    ? produccionCarne.SalidaAnimal.Observacion
                    : null,

                PesoVivoKg = produccionCarne.PesoVivoKg,

                KilosCarneObtenidos = produccionCarne.KilosCarneObtenidos,

                ObservacionProduccion = produccionCarne.Observacion,

                RegistradoPorId = produccionCarne.RegistradoPorId,

                NombreRegistradoPor = produccionCarne.RegistradoPor != null
                    ? $"{produccionCarne.RegistradoPor.Nombre} {produccionCarne.RegistradoPor.Apellido}"
                    : string.Empty,

                FechaRegistro = produccionCarne.FechaRegistro
            };
        }
    }
}