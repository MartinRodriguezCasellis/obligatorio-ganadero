using ProyectoGanadero.DTOS.Nacimientos;
using ProyectoGanadero.Entity;
using ProyectoGanadero.Repositories;

namespace ProyectoGanadero.Services
{
    public class NacimientoService
    {
        private readonly NacimientoRepository _nacimientoRepository;

        public NacimientoService(NacimientoRepository nacimientoRepository)
        {
            _nacimientoRepository = nacimientoRepository;
        }

        public async Task<List<NacimientoDetalleDto>> ObtenerTodosAsync()
        {
            List<Nacimiento> nacimientos = await _nacimientoRepository.ObtenerTodosAsync();

            return nacimientos.Select(n => ConvertirADetalleDto(n)).ToList();
        }

        public async Task<NacimientoDetalleDto?> ObtenerPorIdAsync(int id)
        {
            Nacimiento? nacimiento = await _nacimientoRepository.ObtenerPorIdAsync(id);

            if (nacimiento == null)
            {
                return null;
            }

            return ConvertirADetalleDto(nacimiento);
        }

        public async Task<ResultadoNacimientoDto> CrearNacimientoAsync(CrearNacimientoDto dto)
        {
            var resultadoPadres = await ResolverYValidarPadres(dto);

            if (resultadoPadres.Error != null)
            {
                return new ResultadoNacimientoDto
                {
                    Exito = false,
                    Mensaje = resultadoPadres.Error
                };
            }

            string? error = await ValidarDatosCriaYRegistro(dto);

            if (error != null)
            {
                return new ResultadoNacimientoDto
                {
                    Exito = false,
                    Mensaje = error
                };
            }

            TipoIngresoAnimal? tipoIngresoNacimiento = await _nacimientoRepository.ObtenerTipoIngresoNacimientoAsync();

            if (tipoIngresoNacimiento == null)
            {
                return new ResultadoNacimientoDto
                {
                    Exito = false,
                    Mensaje = "Debe existir un tipo de ingreso activo llamado Nacimiento."
                };
            }

            Animal cria = new Animal
            {
                NumeroCaravana = dto.NumeroCaravanaCria,
                Descripcion = dto.DescripcionCria,
                FechaNacimiento = dto.FechaNacimientoCria,
                EdadAproximada = null,
                Activo = true,
                RazaId = dto.RazaIdCria,
                SexoAnimalId = dto.SexoAnimalIdCria,
                MadreId = resultadoPadres.MadreIdFinal,
                PadreId = resultadoPadres.PadreIdFinal
            };

            MovimientoPredio movimientoInicial = new MovimientoPredio
            {
                PredioId = dto.PredioInicialId,
                FechaDesde = dto.FechaNacimientoCria,
                FechaHasta = null,
                Observacion = dto.ObservacionMovimientoInicial,
                RegistradoPorId = dto.RegistradoPorId,
                FechaRegistro = DateTime.Now
            };

            IngresoAnimal ingresoAnimal = new IngresoAnimal
            {
                TipoIngresoAnimalId = tipoIngresoNacimiento.Id,
                FechaIngreso = dto.FechaNacimientoCria,
                Origen = "Nacimiento en el establecimiento",
                Observacion = "Ingreso generado automáticamente por registro de nacimiento",
                RegistradoPorId = dto.RegistradoPorId,
                FechaRegistro = DateTime.Now
            };

            Nacimiento nacimiento = new Nacimiento
            {
                ServicioReproductivoId = dto.ServicioReproductivoId,
                AsistidoPorId = dto.AsistidoPorId,
                Observacion = dto.Observacion,
                RegistradoPorId = dto.RegistradoPorId,
                FechaRegistro = DateTime.Now
            };

            try
            {
                await _nacimientoRepository.CrearNacimientoConCriaEIngresoAsync(
                    cria,
                    movimientoInicial,
                    ingresoAnimal,
                    nacimiento,
                    dto.CerrarParto
                );

                Nacimiento? nacimientoCreado = await _nacimientoRepository.ObtenerPorIdAsync(nacimiento.Id);

                return new ResultadoNacimientoDto
                {
                    Exito = true,
                    Mensaje = "Nacimiento registrado correctamente.",
                    Nacimiento = ConvertirADetalleDto(nacimientoCreado!)
                };
            }
            catch (Exception ex)
            {
                return new ResultadoNacimientoDto
                {
                    Exito = false,
                    Mensaje = ex.InnerException?.Message ?? ex.Message
                };
            }
        }

        public async Task<ResultadoNacimientoDto> ActualizarNacimientoAsync(int id, ActualizarNacimientoDto dto)
        {
            Nacimiento? nacimiento = await _nacimientoRepository.ObtenerPorIdAsync(id);

            if (nacimiento == null)
            {
                return new ResultadoNacimientoDto
                {
                    Exito = false,
                    Mensaje = "El nacimiento no existe."
                };
            }

            if (dto.AsistidoPorId.HasValue)
            {
                if (!await _nacimientoRepository.ExisteUsuarioActivoAsync(dto.AsistidoPorId.Value))
                {
                    return new ResultadoNacimientoDto
                    {
                        Exito = false,
                        Mensaje = "El usuario que asistió el nacimiento no existe o está inactivo."
                    };
                }
            }

            if (!await _nacimientoRepository.ExisteUsuarioActivoAsync(dto.RegistradoPorId))
            {
                return new ResultadoNacimientoDto
                {
                    Exito = false,
                    Mensaje = "El usuario que registra no existe o está inactivo."
                };
            }

            nacimiento.AsistidoPorId = dto.AsistidoPorId;
            nacimiento.Observacion = dto.Observacion;
            nacimiento.RegistradoPorId = dto.RegistradoPorId;

            await _nacimientoRepository.ActualizarAsync(nacimiento);

            Nacimiento? nacimientoActualizado = await _nacimientoRepository.ObtenerPorIdAsync(id);

            return new ResultadoNacimientoDto
            {
                Exito = true,
                Mensaje = "Nacimiento actualizado correctamente.",
                Nacimiento = ConvertirADetalleDto(nacimientoActualizado!)
            };
        }

        public async Task<ResultadoNacimientoDto> EditarNacimientoAdminAsync(int id, EditarNacimientoAdminDto dto)
        {
            Nacimiento? nacimiento = await _nacimientoRepository.ObtenerPorIdAsync(id);

            if (nacimiento == null)
            {
                return new ResultadoNacimientoDto
                {
                    Exito = false,
                    Mensaje = "El nacimiento no existe."
                };
            }

            if (nacimiento.Cria == null)
            {
                return new ResultadoNacimientoDto
                {
                    Exito = false,
                    Mensaje = "El nacimiento no tiene cría asociada."
                };
            }

            var resultadoPadres = await ResolverYValidarPadresEditarAdmin(
                nacimiento.ServicioReproductivoId,
                dto
            );

            if (resultadoPadres.Error != null)
            {
                return new ResultadoNacimientoDto
                {
                    Exito = false,
                    Mensaje = resultadoPadres.Error
                };
            }

            string? error = await ValidarDatosCriaYRegistroEditarAdmin(nacimiento.CriaId, dto);

            if (error != null)
            {
                return new ResultadoNacimientoDto
                {
                    Exito = false,
                    Mensaje = error
                };
            }

            nacimiento.Cria.NumeroCaravana = dto.NumeroCaravanaCria;
            nacimiento.Cria.Descripcion = dto.DescripcionCria;
            nacimiento.Cria.FechaNacimiento = dto.FechaNacimientoCria;
            nacimiento.Cria.RazaId = dto.RazaIdCria;
            nacimiento.Cria.SexoAnimalId = dto.SexoAnimalIdCria;
            nacimiento.Cria.MadreId = resultadoPadres.MadreIdFinal;
            nacimiento.Cria.PadreId = resultadoPadres.PadreIdFinal;

            nacimiento.ServicioReproductivoId = dto.ServicioReproductivoId;
            nacimiento.AsistidoPorId = dto.AsistidoPorId;
            nacimiento.Observacion = dto.Observacion;
            nacimiento.RegistradoPorId = dto.RegistradoPorId;

            await _nacimientoRepository.ActualizarAsync(nacimiento);

            Nacimiento? nacimientoActualizado = await _nacimientoRepository.ObtenerPorIdAsync(id);

            return new ResultadoNacimientoDto
            {
                Exito = true,
                Mensaje = "Nacimiento editado correctamente.",
                Nacimiento = ConvertirADetalleDto(nacimientoActualizado!)
            };
        }

        public async Task<ResultadoNacimientoDto> EliminarNacimientoAsync(int id)
        {
            Nacimiento? nacimiento = await _nacimientoRepository.ObtenerPorIdAsync(id);

            if (nacimiento == null)
            {
                return new ResultadoNacimientoDto
                {
                    Exito = false,
                    Mensaje = "El nacimiento no existe."
                };
            }

            await _nacimientoRepository.EliminarAsync(nacimiento);

            return new ResultadoNacimientoDto
            {
                Exito = true,
                Mensaje = "Nacimiento eliminado correctamente. La cría no se elimina automáticamente."
            };
        }

        private async Task<string?> ValidarDatosCriaYRegistro(CrearNacimientoDto dto)
        {
            if (dto.CerrarParto && !dto.ServicioReproductivoId.HasValue)
            {
                return "Para cerrar el parto debe seleccionar un servicio reproductivo.";
            }

            if (dto.FechaNacimientoCria == default)
            {
                return "La fecha de nacimiento de la cría es obligatoria.";
            }

            if (dto.FechaNacimientoCria > DateTime.Now)
            {
                return "La fecha de nacimiento de la cría no puede ser futura.";
            }

            if (dto.NumeroCaravanaCria.HasValue)
            {
                if (dto.NumeroCaravanaCria.Value < 1 || dto.NumeroCaravanaCria.Value > 9999)
                {
                    return "El número de caravana debe estar entre 1 y 9999.";
                }

                bool disponible = await _nacimientoRepository.CaravanaDisponibleAsync(dto.NumeroCaravanaCria.Value);

                if (!disponible)
                {
                    return "El número de caravana ya está en uso por un animal activo.";
                }
            }

            if (!await _nacimientoRepository.ExisteRazaActivaAsync(dto.RazaIdCria))
            {
                return "La raza indicada para la cría no existe o está inactiva.";
            }

            if (!await _nacimientoRepository.ExisteSexoAnimalAsync(dto.SexoAnimalIdCria))
            {
                return "El sexo indicado para la cría no existe.";
            }

            if (!await _nacimientoRepository.ExistePredioActivoAsync(dto.PredioInicialId))
            {
                return "El predio inicial no existe o está inactivo.";
            }

            if (dto.AsistidoPorId.HasValue)
            {
                if (!await _nacimientoRepository.ExisteUsuarioActivoAsync(dto.AsistidoPorId.Value))
                {
                    return "El usuario que asistió el nacimiento no existe o está inactivo.";
                }
            }

            if (!await _nacimientoRepository.ExisteUsuarioActivoAsync(dto.RegistradoPorId))
            {
                return "El usuario que registra no existe o está inactivo.";
            }

            return null;
        }

        private async Task<string?> ValidarDatosCriaYRegistroEditarAdmin(
            int criaId,
            EditarNacimientoAdminDto dto)
        {
            if (dto.FechaNacimientoCria == default)
            {
                return "La fecha de nacimiento de la cría es obligatoria.";
            }

            if (dto.FechaNacimientoCria > DateTime.Now)
            {
                return "La fecha de nacimiento de la cría no puede ser futura.";
            }

            if (dto.NumeroCaravanaCria.HasValue)
            {
                if (dto.NumeroCaravanaCria.Value < 1 || dto.NumeroCaravanaCria.Value > 9999)
                {
                    return "El número de caravana debe estar entre 1 y 9999.";
                }

                bool disponible = await _nacimientoRepository.CaravanaDisponibleParaAnimalAsync(
                    dto.NumeroCaravanaCria.Value,
                    criaId
                );

                if (!disponible)
                {
                    return "El número de caravana ya está en uso por otro animal activo.";
                }
            }

            if (!await _nacimientoRepository.ExisteRazaActivaAsync(dto.RazaIdCria))
            {
                return "La raza indicada para la cría no existe o está inactiva.";
            }

            if (!await _nacimientoRepository.ExisteSexoAnimalAsync(dto.SexoAnimalIdCria))
            {
                return "El sexo indicado para la cría no existe.";
            }

            if (dto.AsistidoPorId.HasValue)
            {
                if (!await _nacimientoRepository.ExisteUsuarioActivoAsync(dto.AsistidoPorId.Value))
                {
                    return "El usuario que asistió el nacimiento no existe o está inactivo.";
                }
            }

            if (!await _nacimientoRepository.ExisteUsuarioActivoAsync(dto.RegistradoPorId))
            {
                return "El usuario que registra no existe o está inactivo.";
            }

            return null;
        }

        private async Task<(string? Error, int? MadreIdFinal, int? PadreIdFinal)> ResolverYValidarPadres(CrearNacimientoDto dto)
        {
            int? madreIdFinal = dto.MadreId;
            int? padreIdFinal = dto.PadreId;

            if (dto.ServicioReproductivoId.HasValue)
            {
                ServicioReproductivo? servicio = await _nacimientoRepository.ObtenerServicioReproductivoAsync(dto.ServicioReproductivoId.Value);

                if (servicio == null)
                {
                    return ("El servicio reproductivo indicado no existe.", null, null);
                }

                if (servicio.PartoCerrado)
                {
                    return ("No se puede registrar nacimiento porque el parto de ese servicio ya está cerrado.", null, null);
                }

                if (dto.FechaNacimientoCria != default && dto.FechaNacimientoCria < servicio.Fecha)
                {
                    return ("La fecha de nacimiento no puede ser anterior a la fecha del servicio reproductivo.", null, null);
                }

                if (dto.MadreId.HasValue && dto.MadreId.Value != servicio.HembraId)
                {
                    return ("La madre seleccionada no coincide con la hembra del servicio reproductivo.", null, null);
                }

                madreIdFinal = servicio.HembraId;

                int? padreDesdeServicio = servicio.MachoId;

                if (!padreDesdeServicio.HasValue && servicio.MuestraSemen != null)
                {
                    padreDesdeServicio = servicio.MuestraSemen.DonanteAnimalId;
                }

                if (padreDesdeServicio.HasValue)
                {
                    if (dto.PadreId.HasValue && dto.PadreId.Value != padreDesdeServicio.Value)
                    {
                        return ("El padre seleccionado no coincide con el macho del servicio reproductivo.", null, null);
                    }

                    padreIdFinal = padreDesdeServicio.Value;
                }
            }

            if (madreIdFinal.HasValue && padreIdFinal.HasValue && madreIdFinal.Value == padreIdFinal.Value)
            {
                return ("El padre y la madre no pueden ser el mismo animal.", null, null);
            }

            if (madreIdFinal.HasValue)
            {
                bool madreValida = await _nacimientoRepository.AnimalActivoEsHembraAsync(madreIdFinal.Value);

                if (!madreValida)
                {
                    return ("La madre indicada no existe, está inactiva o no es hembra.", null, null);
                }
            }

            if (padreIdFinal.HasValue)
            {
                bool padreValido = await _nacimientoRepository.AnimalEsMachoAsync(padreIdFinal.Value);

                if (!padreValido)
                {
                    return ("El padre indicado no existe o no es macho.", null, null);
                }
            }

            return (null, madreIdFinal, padreIdFinal);
        }

        private async Task<(string? Error, int? MadreIdFinal, int? PadreIdFinal)> ResolverYValidarPadresEditarAdmin(
            int? servicioActualId,
            EditarNacimientoAdminDto dto)
        {
            int? madreIdFinal = dto.MadreId;
            int? padreIdFinal = dto.PadreId;

            if (dto.ServicioReproductivoId.HasValue)
            {
                ServicioReproductivo? servicio = await _nacimientoRepository.ObtenerServicioReproductivoAsync(dto.ServicioReproductivoId.Value);

                if (servicio == null)
                {
                    return ("El servicio reproductivo indicado no existe.", null, null);
                }

                if (servicio.PartoCerrado && servicioActualId != dto.ServicioReproductivoId)
                {
                    return ("No se puede asociar el nacimiento a un servicio con parto cerrado.", null, null);
                }

                if (dto.FechaNacimientoCria != default && dto.FechaNacimientoCria < servicio.Fecha)
                {
                    return ("La fecha de nacimiento no puede ser anterior a la fecha del servicio reproductivo.", null, null);
                }

                if (dto.MadreId.HasValue && dto.MadreId.Value != servicio.HembraId)
                {
                    return ("La madre seleccionada no coincide con la hembra del servicio reproductivo.", null, null);
                }

                madreIdFinal = servicio.HembraId;

                int? padreDesdeServicio = servicio.MachoId;

                if (!padreDesdeServicio.HasValue && servicio.MuestraSemen != null)
                {
                    padreDesdeServicio = servicio.MuestraSemen.DonanteAnimalId;
                }

                if (padreDesdeServicio.HasValue)
                {
                    if (dto.PadreId.HasValue && dto.PadreId.Value != padreDesdeServicio.Value)
                    {
                        return ("El padre seleccionado no coincide con el macho del servicio reproductivo.", null, null);
                    }

                    padreIdFinal = padreDesdeServicio.Value;
                }
            }

            if (madreIdFinal.HasValue && padreIdFinal.HasValue && madreIdFinal.Value == padreIdFinal.Value)
            {
                return ("El padre y la madre no pueden ser el mismo animal.", null, null);
            }

            if (madreIdFinal.HasValue)
            {
                bool madreValida = await _nacimientoRepository.AnimalActivoEsHembraAsync(madreIdFinal.Value);

                if (!madreValida)
                {
                    return ("La madre indicada no existe, está inactiva o no es hembra.", null, null);
                }
            }

            if (padreIdFinal.HasValue)
            {
                bool padreValido = await _nacimientoRepository.AnimalEsMachoAsync(padreIdFinal.Value);

                if (!padreValido)
                {
                    return ("El padre indicado no existe o no es macho.", null, null);
                }
            }

            return (null, madreIdFinal, padreIdFinal);
        }

        private NacimientoDetalleDto ConvertirADetalleDto(Nacimiento nacimiento)
        {
            return new NacimientoDetalleDto
            {
                Id = nacimiento.Id,

                CriaId = nacimiento.CriaId,
                NumeroCaravanaCria = nacimiento.Cria != null ? nacimiento.Cria.NumeroCaravana : null,
                DescripcionCria = nacimiento.Cria != null ? nacimiento.Cria.Descripcion : null,
                FechaNacimientoCria = nacimiento.Cria != null ? nacimiento.Cria.FechaNacimiento : null,

                RazaIdCria = nacimiento.Cria != null ? nacimiento.Cria.RazaId : 0,
                NombreRazaCria = nacimiento.Cria != null && nacimiento.Cria.Raza != null
                    ? nacimiento.Cria.Raza.Nombre
                    : string.Empty,

                SexoAnimalIdCria = nacimiento.Cria != null ? nacimiento.Cria.SexoAnimalId : 0,
                NombreSexoAnimalCria = nacimiento.Cria != null && nacimiento.Cria.SexoAnimal != null
                    ? nacimiento.Cria.SexoAnimal.Nombre
                    : string.Empty,

                MadreId = nacimiento.Cria != null ? nacimiento.Cria.MadreId : null,
                NumeroCaravanaMadre = nacimiento.Cria != null && nacimiento.Cria.Madre != null
                    ? nacimiento.Cria.Madre.NumeroCaravana
                    : null,

                PadreId = nacimiento.Cria != null ? nacimiento.Cria.PadreId : null,
                NumeroCaravanaPadre = nacimiento.Cria != null && nacimiento.Cria.Padre != null
                    ? nacimiento.Cria.Padre.NumeroCaravana
                    : null,

                ServicioReproductivoId = nacimiento.ServicioReproductivoId,

                AsistidoPorId = nacimiento.AsistidoPorId,
                NombreAsistidoPor = nacimiento.AsistidoPor != null
                    ? $"{nacimiento.AsistidoPor.Nombre} {nacimiento.AsistidoPor.Apellido}"
                    : null,

                Observacion = nacimiento.Observacion,

                RegistradoPorId = nacimiento.RegistradoPorId,
                NombreRegistradoPor = nacimiento.RegistradoPor != null
                    ? $"{nacimiento.RegistradoPor.Nombre} {nacimiento.RegistradoPor.Apellido}"
                    : string.Empty,

                FechaRegistro = nacimiento.FechaRegistro
            };
        }
    }
}