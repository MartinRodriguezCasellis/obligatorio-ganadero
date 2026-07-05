using ProyectoGanadero.DTOS.ServiciosReproductivos;
using ProyectoGanadero.Entity;
using ProyectoGanadero.Repositories;

namespace ProyectoGanadero.Services
{
    public class ServicioReproductivoService
    {
        private readonly ServicioReproductivoRepository _servicioReproductivoRepository;

        private const string NombreResultadoPendiente = "Pendiente";
        private const string NombreTipoInseminacionArtificial = "Inseminación Artificial";

        public ServicioReproductivoService(ServicioReproductivoRepository servicioReproductivoRepository)
        {
            _servicioReproductivoRepository = servicioReproductivoRepository;
        }

        public async Task<List<ServicioReproductivoDetalleDto>> ObtenerTodosAsync()
        {
            List<ServicioReproductivo> servicios = await _servicioReproductivoRepository.ObtenerTodosAsync();

            return servicios.Select(s => ConvertirADetalleDto(s)).ToList();
        }

        public async Task<ServicioReproductivoDetalleDto?> ObtenerPorIdAsync(int id)
        {
            ServicioReproductivo? servicio = await _servicioReproductivoRepository.ObtenerPorIdAsync(id);

            if (servicio == null)
            {
                return null;
            }

            return ConvertirADetalleDto(servicio);
        }

        public async Task<ResultadoServicioReproductivoDto> CrearServicioReproductivoAsync(CrearServicioReproductivoDto dto)
        {
            string? error = await ValidarDatosCrear(dto);

            if (error != null)
            {
                return new ResultadoServicioReproductivoDto
                {
                    Exito = false,
                    Mensaje = error
                };
            }

            TipoReproduccion? tipoReproduccion;

            if (dto.MuestraSemenId.HasValue)
            {
                tipoReproduccion = await _servicioReproductivoRepository
                    .ObtenerTipoReproduccionActivoPorNombreAsync(NombreTipoInseminacionArtificial);
            }
            else
            {
                tipoReproduccion = null;

                if (dto.TipoReproduccionId.HasValue)
                {
                    tipoReproduccion = new TipoReproduccion
                    {
                        Id = dto.TipoReproduccionId.Value
                    };
                }
            }

            ResultadoReproduccion? resultadoPendiente = await _servicioReproductivoRepository
                .ObtenerResultadoReproduccionPorNombreAsync(NombreResultadoPendiente);

            if (resultadoPendiente == null)
            {
                return new ResultadoServicioReproductivoDto
                {
                    Exito = false,
                    Mensaje = "Debe existir un resultado de reproducción llamado Pendiente."
                };
            }

            ServicioReproductivo servicio = new ServicioReproductivo
            {
                HembraId = dto.HembraId,
                MachoId = dto.MachoId,
                MuestraSemenId = dto.MuestraSemenId,
                TipoReproduccionId = tipoReproduccion!.Id,
                CeloId = dto.CeloId,
                Fecha = dto.Fecha,
                ResponsableId = dto.ResponsableId,
                RegistradoPorId = dto.RegistradoPorId,
                ResultadoReproduccionId = resultadoPendiente.Id,
                FechaConfirmacion = null,
                PartoCerrado = false,
                Observacion = null,
                FechaRegistro = DateTime.Now
            };

            try
            {
                await _servicioReproductivoRepository.CrearAsync(servicio);

                ServicioReproductivo? servicioCreado = await _servicioReproductivoRepository.ObtenerPorIdAsync(servicio.Id);

                return new ResultadoServicioReproductivoDto
                {
                    Exito = true,
                    Mensaje = "Servicio reproductivo registrado correctamente.",
                    ServicioReproductivo = ConvertirADetalleDto(servicioCreado!)
                };
            }
            catch (Exception ex)
            {
                return new ResultadoServicioReproductivoDto
                {
                    Exito = false,
                    Mensaje = ex.InnerException?.Message ?? ex.Message
                };
            }
        }

        public async Task<ResultadoServicioReproductivoDto> ActualizarServicioReproductivoAsync(int id, ActualizarServicioReproductivoDto dto)
        {
            ServicioReproductivo? servicio = await _servicioReproductivoRepository.ObtenerPorIdAsync(id);

            if (servicio == null)
            {
                return new ResultadoServicioReproductivoDto
                {
                    Exito = false,
                    Mensaje = "El servicio reproductivo no existe."
                };
            }

            string? error = await ValidarDatosActualizar(servicio, dto);

            if (error != null)
            {
                return new ResultadoServicioReproductivoDto
                {
                    Exito = false,
                    Mensaje = error
                };
            }

            servicio.ResponsableId = dto.ResponsableId;
            servicio.ResultadoReproduccionId = dto.ResultadoReproduccionId;
            servicio.FechaConfirmacion = dto.FechaConfirmacion;
            servicio.PartoCerrado = dto.PartoCerrado;
            servicio.Observacion = dto.Observacion;

            await _servicioReproductivoRepository.ActualizarAsync(servicio);

            ServicioReproductivo? servicioActualizado = await _servicioReproductivoRepository.ObtenerPorIdAsync(id);

            return new ResultadoServicioReproductivoDto
            {
                Exito = true,
                Mensaje = "Servicio reproductivo actualizado correctamente.",
                ServicioReproductivo = ConvertirADetalleDto(servicioActualizado!)
            };
        }

        public async Task<ResultadoServicioReproductivoDto> EditarServicioReproductivoAdminAsync(
            int id,
            EditarServicioReproductivoAdminDto dto)
        {
            ServicioReproductivo? servicio = await _servicioReproductivoRepository.ObtenerPorIdAsync(id);

            if (servicio == null)
            {
                return new ResultadoServicioReproductivoDto
                {
                    Exito = false,
                    Mensaje = "El servicio reproductivo no existe."
                };
            }

            string? error = await ValidarDatosEditarAdmin(dto);

            if (error != null)
            {
                return new ResultadoServicioReproductivoDto
                {
                    Exito = false,
                    Mensaje = error
                };
            }

            int tipoReproduccionIdFinal;

            if (dto.MuestraSemenId.HasValue)
            {
                TipoReproduccion? tipoInseminacion = await _servicioReproductivoRepository
                    .ObtenerTipoReproduccionActivoPorNombreAsync(NombreTipoInseminacionArtificial);

                if (tipoInseminacion == null)
                {
                    return new ResultadoServicioReproductivoDto
                    {
                        Exito = false,
                        Mensaje = "Debe existir un tipo de reproducción activo llamado Inseminación Artificial."
                    };
                }

                tipoReproduccionIdFinal = tipoInseminacion.Id;
            }
            else
            {
                tipoReproduccionIdFinal = dto.TipoReproduccionId!.Value;
            }

            servicio.HembraId = dto.HembraId;
            servicio.MachoId = dto.MachoId;
            servicio.MuestraSemenId = dto.MuestraSemenId;
            servicio.TipoReproduccionId = tipoReproduccionIdFinal;
            servicio.CeloId = dto.CeloId;
            servicio.Fecha = dto.Fecha;
            servicio.ResponsableId = dto.ResponsableId;
            servicio.RegistradoPorId = dto.RegistradoPorId;
            servicio.ResultadoReproduccionId = dto.ResultadoReproduccionId;
            servicio.FechaConfirmacion = dto.FechaConfirmacion;
            servicio.PartoCerrado = dto.PartoCerrado;
            servicio.Observacion = dto.Observacion;

            try
            {
                await _servicioReproductivoRepository.ActualizarAsync(servicio);

                ServicioReproductivo? servicioActualizado = await _servicioReproductivoRepository.ObtenerPorIdAsync(id);

                return new ResultadoServicioReproductivoDto
                {
                    Exito = true,
                    Mensaje = "Servicio reproductivo editado correctamente.",
                    ServicioReproductivo = ConvertirADetalleDto(servicioActualizado!)
                };
            }
            catch (Exception ex)
            {
                return new ResultadoServicioReproductivoDto
                {
                    Exito = false,
                    Mensaje = ex.InnerException?.Message ?? ex.Message
                };
            }
        }

        public async Task<ResultadoServicioReproductivoDto> EliminarServicioReproductivoAsync(int id)
        {
            ServicioReproductivo? servicio = await _servicioReproductivoRepository.ObtenerPorIdAsync(id);

            if (servicio == null)
            {
                return new ResultadoServicioReproductivoDto
                {
                    Exito = false,
                    Mensaje = "El servicio reproductivo no existe."
                };
            }

            bool tieneNacimientos = await _servicioReproductivoRepository.TieneNacimientosAsync(id);

            if (tieneNacimientos)
            {
                return new ResultadoServicioReproductivoDto
                {
                    Exito = false,
                    Mensaje = "No se puede eliminar el servicio porque tiene nacimientos asociados."
                };
            }

            if (servicio.MuestraSemenId != null)
            {
                return new ResultadoServicioReproductivoDto
                {
                    Exito = false,
                    Mensaje = "No se puede eliminar el servicio porque usó una muestra de semen y ya se descontó del stock."
                };
            }

            await _servicioReproductivoRepository.EliminarAsync(servicio);

            return new ResultadoServicioReproductivoDto
            {
                Exito = true,
                Mensaje = "Servicio reproductivo eliminado correctamente."
            };
        }

        private async Task<string?> ValidarDatosCrear(CrearServicioReproductivoDto dto)
        {
            if (!await _servicioReproductivoRepository.AnimalActivoEsHembraAsync(dto.HembraId))
            {
                return "La hembra indicada no existe, está inactiva o no es hembra.";
            }

            if (dto.MachoId == null && dto.MuestraSemenId == null)
            {
                return "Debe indicar un macho o una muestra de semen.";
            }

            if (dto.MachoId != null && dto.MuestraSemenId != null)
            {
                return "No debe indicar macho y muestra de semen al mismo tiempo.";
            }

            int? machoIdParaValidarParentesco = null;

            if (dto.MachoId != null)
            {
                if (!await _servicioReproductivoRepository.AnimalActivoEsMachoAsync(dto.MachoId.Value))
                {
                    return "El macho indicado no existe, está inactivo o no es macho.";
                }

                machoIdParaValidarParentesco = dto.MachoId.Value;
            }

            if (dto.MuestraSemenId != null)
            {
                if (!await _servicioReproductivoRepository.ExisteMuestraSemenDisponibleAsync(dto.MuestraSemenId.Value))
                {
                    return "La muestra de semen no existe o no tiene cantidad disponible.";
                }

                TipoReproduccion? tipoInseminacion = await _servicioReproductivoRepository
                    .ObtenerTipoReproduccionActivoPorNombreAsync(NombreTipoInseminacionArtificial);

                if (tipoInseminacion == null)
                {
                    return "Debe existir un tipo de reproducción activo llamado Inseminación Artificial.";
                }

                machoIdParaValidarParentesco = await _servicioReproductivoRepository
                    .ObtenerDonanteAnimalIdDeMuestraAsync(dto.MuestraSemenId.Value);
            }

            if (dto.MachoId != null)
            {
                if (!dto.TipoReproduccionId.HasValue)
                {
                    return "Debe indicar el tipo de reproducción.";
                }

                if (!await _servicioReproductivoRepository.ExisteTipoReproduccionActivoAsync(dto.TipoReproduccionId.Value))
                {
                    return "El tipo de reproducción indicado no existe o está inactivo.";
                }
            }

            if (machoIdParaValidarParentesco.HasValue)
            {
                bool sonParientes = await _servicioReproductivoRepository
                    .SonParientesHastaTerceraGeneracionAsync(dto.HembraId, machoIdParaValidarParentesco.Value);

                if (sonParientes)
                {
                    return "No se puede registrar el servicio reproductivo porque la hembra y el macho son parientes hasta tercera generación.";
                }
            }

            if (dto.CeloId != null)
            {
                if (!await _servicioReproductivoRepository.ExisteCeloDeHembraAsync(dto.CeloId.Value, dto.HembraId))
                {
                    return "El celo indicado no existe o no pertenece a la hembra indicada.";
                }
            }

            if (dto.Fecha == default)
            {
                return "La fecha del servicio reproductivo es obligatoria.";
            }

            if (!await _servicioReproductivoRepository.ExisteUsuarioActivoAsync(dto.ResponsableId))
            {
                return "El responsable indicado no existe o está inactivo.";
            }

            if (!await _servicioReproductivoRepository.ExisteUsuarioActivoAsync(dto.RegistradoPorId))
            {
                return "El usuario que registra no existe o está inactivo.";
            }

            ResultadoReproduccion? resultadoPendiente = await _servicioReproductivoRepository
                .ObtenerResultadoReproduccionPorNombreAsync(NombreResultadoPendiente);

            if (resultadoPendiente == null)
            {
                return "Debe existir un resultado de reproducción llamado Pendiente.";
            }

            return null;
        }

        private async Task<string?> ValidarDatosActualizar(
            ServicioReproductivo servicio,
            ActualizarServicioReproductivoDto dto)
        {
            if (!await _servicioReproductivoRepository.ExisteUsuarioActivoAsync(dto.ResponsableId))
            {
                return "El responsable indicado no existe o está inactivo.";
            }

            if (!await _servicioReproductivoRepository.ExisteResultadoReproduccionAsync(dto.ResultadoReproduccionId))
            {
                return "El resultado de reproducción indicado no existe.";
            }

            if (dto.FechaConfirmacion != null && dto.FechaConfirmacion.Value < servicio.Fecha)
            {
                return "La fecha de confirmación no puede ser anterior a la fecha del servicio.";
            }

            return null;
        }

        private async Task<string?> ValidarDatosEditarAdmin(EditarServicioReproductivoAdminDto dto)
        {
            if (!await _servicioReproductivoRepository.AnimalActivoEsHembraAsync(dto.HembraId))
            {
                return "La hembra indicada no existe, está inactiva o no es hembra.";
            }

            if (dto.MachoId == null && dto.MuestraSemenId == null)
            {
                return "Debe indicar un macho o una muestra de semen.";
            }

            if (dto.MachoId != null && dto.MuestraSemenId != null)
            {
                return "No debe indicar macho y muestra de semen al mismo tiempo.";
            }

            int? machoIdParaValidarParentesco = null;

            if (dto.MachoId != null)
            {
                if (!await _servicioReproductivoRepository.AnimalActivoEsMachoAsync(dto.MachoId.Value))
                {
                    return "El macho indicado no existe, está inactivo o no es macho.";
                }

                machoIdParaValidarParentesco = dto.MachoId.Value;

                if (!dto.TipoReproduccionId.HasValue)
                {
                    return "Debe indicar el tipo de reproducción.";
                }

                if (!await _servicioReproductivoRepository.ExisteTipoReproduccionActivoAsync(dto.TipoReproduccionId.Value))
                {
                    return "El tipo de reproducción indicado no existe o está inactivo.";
                }
            }

            if (dto.MuestraSemenId != null)
            {
                if (!await _servicioReproductivoRepository.ExisteMuestraSemenAsync(dto.MuestraSemenId.Value))
                {
                    return "La muestra de semen indicada no existe.";
                }

                TipoReproduccion? tipoInseminacion = await _servicioReproductivoRepository
                    .ObtenerTipoReproduccionActivoPorNombreAsync(NombreTipoInseminacionArtificial);

                if (tipoInseminacion == null)
                {
                    return "Debe existir un tipo de reproducción activo llamado Inseminación Artificial.";
                }

                machoIdParaValidarParentesco = await _servicioReproductivoRepository
                    .ObtenerDonanteAnimalIdDeMuestraAsync(dto.MuestraSemenId.Value);
            }

            if (machoIdParaValidarParentesco.HasValue)
            {
                bool sonParientes = await _servicioReproductivoRepository
                    .SonParientesHastaTerceraGeneracionAsync(dto.HembraId, machoIdParaValidarParentesco.Value);

                if (sonParientes)
                {
                    return "No se puede registrar el servicio reproductivo porque la hembra y el macho son parientes hasta tercera generación.";
                }
            }

            if (dto.CeloId != null)
            {
                if (!await _servicioReproductivoRepository.ExisteCeloDeHembraAsync(dto.CeloId.Value, dto.HembraId))
                {
                    return "El celo indicado no existe o no pertenece a la hembra indicada.";
                }
            }

            if (dto.Fecha == default)
            {
                return "La fecha del servicio reproductivo es obligatoria.";
            }

            if (!await _servicioReproductivoRepository.ExisteUsuarioActivoAsync(dto.ResponsableId))
            {
                return "El responsable indicado no existe o está inactivo.";
            }

            if (!await _servicioReproductivoRepository.ExisteUsuarioActivoAsync(dto.RegistradoPorId))
            {
                return "El usuario que registra no existe o está inactivo.";
            }

            if (!await _servicioReproductivoRepository.ExisteResultadoReproduccionAsync(dto.ResultadoReproduccionId))
            {
                return "El resultado de reproducción indicado no existe.";
            }

            if (dto.FechaConfirmacion != null && dto.FechaConfirmacion.Value < dto.Fecha)
            {
                return "La fecha de confirmación no puede ser anterior a la fecha del servicio.";
            }

            return null;
        }

        private ServicioReproductivoDetalleDto ConvertirADetalleDto(ServicioReproductivo servicio)
        {
            return new ServicioReproductivoDetalleDto
            {
                Id = servicio.Id,

                HembraId = servicio.HembraId,
                NumeroCaravanaHembra = servicio.Hembra != null ? servicio.Hembra.NumeroCaravana : null,

                MachoId = servicio.MachoId,
                NumeroCaravanaMacho = servicio.Macho != null ? servicio.Macho.NumeroCaravana : null,

                MuestraSemenId = servicio.MuestraSemenId,
                CodigoMuestraSemen = servicio.MuestraSemen != null ? servicio.MuestraSemen.Codigo : null,

                TipoReproduccionId = servicio.TipoReproduccionId,
                NombreTipoReproduccion = servicio.TipoReproduccion != null ? servicio.TipoReproduccion.Nombre : string.Empty,

                CeloId = servicio.CeloId,

                Fecha = servicio.Fecha,

                ResponsableId = servicio.ResponsableId,
                NombreResponsable = servicio.Responsable != null
                    ? $"{servicio.Responsable.Nombre} {servicio.Responsable.Apellido}"
                    : string.Empty,

                RegistradoPorId = servicio.RegistradoPorId,
                NombreRegistradoPor = servicio.RegistradoPor != null
                    ? $"{servicio.RegistradoPor.Nombre} {servicio.RegistradoPor.Apellido}"
                    : string.Empty,

                ResultadoReproduccionId = servicio.ResultadoReproduccionId,
                NombreResultadoReproduccion = servicio.ResultadoReproduccion != null
                    ? servicio.ResultadoReproduccion.Nombre
                    : string.Empty,

                FechaConfirmacion = servicio.FechaConfirmacion,

                PartoCerrado = servicio.PartoCerrado,

                Observacion = servicio.Observacion,

                FechaRegistro = servicio.FechaRegistro
            };
        }
    }
}