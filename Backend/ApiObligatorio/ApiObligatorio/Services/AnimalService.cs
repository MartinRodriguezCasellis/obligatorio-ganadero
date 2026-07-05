using ProyectoGanadero.DTOS.Animales;
using ProyectoGanadero.Entity;
using ProyectoGanadero.Repositories;

namespace ProyectoGanadero.Services
{
    public class AnimalService
    {
        private readonly AnimalRepository _animalRepository;

        public AnimalService(AnimalRepository animalRepository)
        {
            _animalRepository = animalRepository;
        }

        public async Task<List<AnimalDetalleDto>> ObtenerTodosAsync()
        {
            List<Animal> animales = await _animalRepository.ObtenerTodosAsync();

            List<AnimalDetalleDto> resultado = new();

            foreach (Animal animal in animales)
            {
                resultado.Add(await ConvertirADetalleDtoAsync(animal));
            }

            return resultado;
        }

        public async Task<AnimalDetalleDto?> ObtenerPorIdAsync(int id)
        {
            Animal? animal = await _animalRepository.ObtenerPorIdAsync(id);

            if (animal == null)
            {
                return null;
            }

            return await ConvertirADetalleDtoAsync(animal);
        }

        public async Task<ResultadoAnimalDto> CrearAnimalAsync(CrearAnimalDto dto)
        {
            string? error = await ValidarDatosAnimal(
                dto.NumeroCaravana,
                dto.RazaId,
                dto.SexoAnimalId,
                dto.PadreId,
                dto.MadreId,
                null,
                true
            );

            if (error != null)
            {
                return new ResultadoAnimalDto
                {
                    Exito = false,
                    Mensaje = error
                };
            }

            if (!await _animalRepository.ExistePredioActivoAsync(dto.PredioInicialId))
            {
                return new ResultadoAnimalDto
                {
                    Exito = false,
                    Mensaje = "El predio inicial no existe o está inactivo."
                };
            }

            if (!await _animalRepository.ExisteUsuarioActivoAsync(dto.RegistradoPorId))
            {
                return new ResultadoAnimalDto
                {
                    Exito = false,
                    Mensaje = "El usuario que registra no existe o está inactivo."
                };
            }

            if (dto.FechaDesdePredio == default)
            {
                return new ResultadoAnimalDto
                {
                    Exito = false,
                    Mensaje = "La fecha desde del predio inicial es obligatoria."
                };
            }

            if (dto.FechaIngreso == default)
            {
                return new ResultadoAnimalDto
                {
                    Exito = false,
                    Mensaje = "La fecha de ingreso es obligatoria."
                };
            }

            if (dto.FechaDesdePredio.Date < dto.FechaIngreso.Date)
            {
                return new ResultadoAnimalDto
                {
                    Exito = false,
                    Mensaje = "La fecha desde del predio inicial no puede ser anterior a la fecha de ingreso."
                };
            }

            TipoIngresoAnimal? tipoIngresoAnimal = await _animalRepository.ObtenerTipoIngresoAnimalActivoPorIdAsync(dto.TipoIngresoAnimalId);

            if (tipoIngresoAnimal == null)
            {
                return new ResultadoAnimalDto
                {
                    Exito = false,
                    Mensaje = "El tipo de ingreso indicado no existe o está inactivo."
                };
            }

            if (tipoIngresoAnimal.Nombre.Equals("Nacimiento", StringComparison.OrdinalIgnoreCase))
            {
                return new ResultadoAnimalDto
                {
                    Exito = false,
                    Mensaje = "Para crear un animal por nacimiento use el registro de nacimientos."
                };
            }

            Animal animal = new Animal
            {
                NumeroCaravana = dto.NumeroCaravana,
                Descripcion = dto.Descripcion,
                FechaNacimiento = dto.FechaNacimiento,
                EdadAproximada = dto.EdadAproximada,
                RazaId = dto.RazaId,
                SexoAnimalId = dto.SexoAnimalId,
                PadreId = dto.PadreId,
                MadreId = dto.MadreId,
                Activo = true
            };

            MovimientoPredio movimientoInicial = new MovimientoPredio
            {
                PredioId = dto.PredioInicialId,
                FechaDesde = dto.FechaDesdePredio,
                FechaHasta = null,
                Observacion = dto.ObservacionMovimientoInicial,
                RegistradoPorId = dto.RegistradoPorId,
                FechaRegistro = DateTime.Now
            };

            IngresoAnimal ingresoAnimal = new IngresoAnimal
            {
                TipoIngresoAnimalId = dto.TipoIngresoAnimalId,
                FechaIngreso = dto.FechaIngreso,
                Origen = dto.Origen,
                Observacion = dto.ObservacionIngreso,
                RegistradoPorId = dto.RegistradoPorId,
                FechaRegistro = DateTime.Now
            };

            await _animalRepository.CrearAnimalConMovimientoInicialEIngresoAsync(
                animal,
                movimientoInicial,
                ingresoAnimal
            );

            Animal? animalCreado = await _animalRepository.ObtenerPorIdAsync(animal.Id);

            return new ResultadoAnimalDto
            {
                Exito = true,
                Mensaje = "Animal creado correctamente.",
                Animal = await ConvertirADetalleDtoAsync(animalCreado!)
            };
        }

        public async Task<ResultadoAnimalDto> EditarAnimalAdminAsync(int id, EditarAnimalAdminDto dto)
        {
            Animal? animal = await _animalRepository.ObtenerPorIdAsync(id);

            if (animal == null)
            {
                return new ResultadoAnimalDto
                {
                    Exito = false,
                    Mensaje = "El animal no existe."
                };
            }

            bool cambioCaravana = dto.NumeroCaravana != animal.NumeroCaravana;

            string? error = await ValidarDatosAnimal(
                dto.NumeroCaravana,
                dto.RazaId,
                dto.SexoAnimalId,
                dto.PadreId,
                dto.MadreId,
                id,
                cambioCaravana || dto.Activo
            );

            if (error != null)
            {
                return new ResultadoAnimalDto
                {
                    Exito = false,
                    Mensaje = error
                };
            }

            animal.NumeroCaravana = dto.NumeroCaravana;
            animal.Descripcion = dto.Descripcion;
            animal.FechaNacimiento = dto.FechaNacimiento;
            animal.EdadAproximada = dto.EdadAproximada;
            animal.RazaId = dto.RazaId;
            animal.SexoAnimalId = dto.SexoAnimalId;
            animal.PadreId = dto.PadreId;
            animal.MadreId = dto.MadreId;
            animal.Activo = dto.Activo;

            await _animalRepository.ActualizarAsync(animal);

            Animal? animalActualizado = await _animalRepository.ObtenerPorIdAsync(id);

            return new ResultadoAnimalDto
            {
                Exito = true,
                Mensaje = "Animal editado correctamente.",
                Animal = await ConvertirADetalleDtoAsync(animalActualizado!)
            };
        }

        public async Task<ResultadoAnimalDto> ActualizarAnimalAsync(int id, ActualizarAnimalDto dto)
        {
            Animal? animal = await _animalRepository.ObtenerPorIdAsync(id);

            if (animal == null)
            {
                return new ResultadoAnimalDto
                {
                    Exito = false,
                    Mensaje = "El animal no existe."
                };
            }

            bool cambioCaravana = dto.NumeroCaravana != animal.NumeroCaravana;

            string? error = await ValidarDatosAnimal(
                dto.NumeroCaravana,
                dto.RazaId,
                dto.SexoAnimalId,
                dto.PadreId,
                dto.MadreId,
                id,
                cambioCaravana
            );

            if (error != null)
            {
                return new ResultadoAnimalDto
                {
                    Exito = false,
                    Mensaje = error
                };
            }

            animal.NumeroCaravana = dto.NumeroCaravana;
            animal.Descripcion = dto.Descripcion;
            animal.FechaNacimiento = dto.FechaNacimiento;
            animal.EdadAproximada = dto.EdadAproximada;
            animal.RazaId = dto.RazaId;
            animal.SexoAnimalId = dto.SexoAnimalId;
            animal.PadreId = dto.PadreId;
            animal.MadreId = dto.MadreId;

            await _animalRepository.ActualizarAsync(animal);

            Animal? animalActualizado = await _animalRepository.ObtenerPorIdAsync(id);

            return new ResultadoAnimalDto
            {
                Exito = true,
                Mensaje = "Animal actualizado correctamente.",
                Animal = await ConvertirADetalleDtoAsync(animalActualizado!)
            };
        }

        public async Task<ResultadoAnimalDto> EliminarAnimalAsync(int id)
        {
            Animal? animal = await _animalRepository.ObtenerPorIdAsync(id);

            if (animal == null)
            {
                return new ResultadoAnimalDto
                {
                    Exito = false,
                    Mensaje = "El animal no existe."
                };
            }

            await _animalRepository.EliminarAsync(animal);

            return new ResultadoAnimalDto
            {
                Exito = true,
                Mensaje = "Animal eliminado correctamente."
            };
        }

        public async Task<AnimalDetalleCompletoDto?> ObtenerDetalleCompletoAsync(int id)
        {
            Animal? animal = await _animalRepository.ObtenerDetalleCompletoPorIdAsync(id);

            if (animal == null)
            {
                return null;
            }

            return await ConvertirADetalleCompletoDtoAsync(animal);
        }

        private async Task<string?> ValidarDatosAnimal(
            int? numeroCaravana,
            int razaId,
            int sexoAnimalId,
            int? padreId,
            int? madreId,
            int? animalIdActual,
            bool validarDisponibilidadCaravana)
        {
            if (numeroCaravana.HasValue)
            {
                if (numeroCaravana.Value < 1 || numeroCaravana.Value > 9999)
                {
                    return "El número de caravana debe estar entre 1 y 9999.";
                }

                if (validarDisponibilidadCaravana)
                {
                    bool caravanaDisponible;

                    if (animalIdActual.HasValue)
                    {
                        caravanaDisponible = await _animalRepository.CaravanaDisponibleParaAnimalAsync(
                            numeroCaravana.Value,
                            animalIdActual.Value
                        );
                    }
                    else
                    {
                        caravanaDisponible = await _animalRepository.CaravanaDisponibleAsync(numeroCaravana.Value);
                    }

                    if (!caravanaDisponible)
                    {
                        return "La caravana no está disponible.";
                    }
                }
            }

            if (!await _animalRepository.ExisteRazaAsync(razaId))
            {
                return "La raza indicada no existe.";
            }

            if (!await _animalRepository.ExisteSexoAnimalAsync(sexoAnimalId))
            {
                return "El sexo animal indicado no existe.";
            }

            if (padreId.HasValue)
            {
                if (animalIdActual.HasValue && padreId.Value == animalIdActual.Value)
                {
                    return "El animal no puede ser su propio padre.";
                }

                if (!await _animalRepository.AnimalEsMachoAsync(padreId.Value))
                {
                    return "El padre indicado no existe o no es macho.";
                }
            }

            if (madreId.HasValue)
            {
                if (animalIdActual.HasValue && madreId.Value == animalIdActual.Value)
                {
                    return "El animal no puede ser su propia madre.";
                }

                if (!await _animalRepository.AnimalEsHembraAsync(madreId.Value))
                {
                    return "La madre indicada no existe o no es hembra.";
                }
            }

            if (padreId.HasValue && madreId.HasValue && padreId.Value == madreId.Value)
            {
                return "El padre y la madre no pueden ser el mismo animal.";
            }

            return null;
        }

        private async Task<AnimalDetalleDto> ConvertirADetalleDtoAsync(Animal animal)
        {
            return new AnimalDetalleDto
            {
                Id = animal.Id,
                NumeroCaravana = animal.NumeroCaravana,
                Descripcion = animal.Descripcion,
                FechaNacimiento = animal.FechaNacimiento,
                EdadAproximada = animal.EdadAproximada,
                EdadCalculada = await _animalRepository.ObtenerEdadCalculadaAsync(animal.Id),
                Activo = animal.Activo,

                RazaId = animal.RazaId,
                NombreRaza = animal.Raza != null ? animal.Raza.Nombre : string.Empty,

                SexoAnimalId = animal.SexoAnimalId,
                NombreSexoAnimal = animal.SexoAnimal != null ? animal.SexoAnimal.Nombre : string.Empty,

                PadreId = animal.PadreId,
                NumeroCaravanaPadre = animal.Padre != null ? animal.Padre.NumeroCaravana : null,

                MadreId = animal.MadreId,
                NumeroCaravanaMadre = animal.Madre != null ? animal.Madre.NumeroCaravana : null,

                PredioActual = await _animalRepository.ObtenerPredioActualAsync(animal.Id),
                TotalLitrosProducidos = await _animalRepository.ObtenerTotalLitrosAsync(animal.Id)
            };
        }

        private async Task<AnimalDetalleCompletoDto> ConvertirADetalleCompletoDtoAsync(Animal animal)
        {
            return new AnimalDetalleCompletoDto
            {
                Id = animal.Id,
                NumeroCaravana = animal.NumeroCaravana,
                Descripcion = animal.Descripcion,
                FechaNacimiento = animal.FechaNacimiento,
                EdadAproximada = animal.EdadAproximada,
                EdadCalculada = await _animalRepository.ObtenerEdadCalculadaAsync(animal.Id),
                Activo = animal.Activo,

                RazaId = animal.RazaId,
                NombreRaza = animal.Raza != null ? animal.Raza.Nombre : string.Empty,
                NombreEspecie = animal.Raza != null && animal.Raza.Especie != null
                    ? animal.Raza.Especie.Nombre
                    : string.Empty,

                SexoAnimalId = animal.SexoAnimalId,
                NombreSexoAnimal = animal.SexoAnimal != null ? animal.SexoAnimal.Nombre : string.Empty,

                PadreId = animal.PadreId,
                NumeroCaravanaPadre = animal.Padre != null ? animal.Padre.NumeroCaravana : null,

                MadreId = animal.MadreId,
                NumeroCaravanaMadre = animal.Madre != null ? animal.Madre.NumeroCaravana : null,

                PredioActual = await _animalRepository.ObtenerPredioActualAsync(animal.Id),
                TotalLitrosProducidos = await _animalRepository.ObtenerTotalLitrosAsync(animal.Id),

                Ingreso = animal.IngresoAnimal == null ? null : new AnimalIngresoDetalleDto
                {
                    Id = animal.IngresoAnimal.Id,
                    TipoIngreso = animal.IngresoAnimal.TipoIngresoAnimal.Nombre,
                    FechaIngreso = animal.IngresoAnimal.FechaIngreso,
                    Origen = animal.IngresoAnimal.Origen,
                    Observacion = animal.IngresoAnimal.Observacion,
                    RegistradoPor = ObtenerNombreUsuario(animal.IngresoAnimal.RegistradoPor),
                    FechaRegistro = animal.IngresoAnimal.FechaRegistro
                },

                MovimientosPredio = animal.MovimientosPredio
                    .OrderByDescending(m => m.FechaDesde)
                    .Select(m => new AnimalMovimientoDetalleDto
                    {
                        Id = m.Id,
                        Predio = m.Predio.Nombre,
                        FechaDesde = m.FechaDesde,
                        FechaHasta = m.FechaHasta,
                        Observacion = m.Observacion,
                        RegistradoPor = ObtenerNombreUsuario(m.RegistradoPor)
                    })
                    .ToList(),

                Salida = animal.SalidaAnimal == null ? null : new AnimalSalidaDetalleDto
                {
                    Id = animal.SalidaAnimal.Id,
                    TipoSalida = animal.SalidaAnimal.TipoSalidaAnimal.Nombre,
                    Fecha = animal.SalidaAnimal.Fecha,
                    Motivo = animal.SalidaAnimal.Motivo,
                    Observacion = animal.SalidaAnimal.Observacion,
                    RegistradoPor = ObtenerNombreUsuario(animal.SalidaAnimal.RegistradoPor)
                },

                ProduccionCarne = animal.SalidaAnimal?.ProduccionCarne == null ? null : new AnimalProduccionCarneDetalleDto
                {
                    Id = animal.SalidaAnimal.ProduccionCarne.Id,
                    PesoVivoKg = animal.SalidaAnimal.ProduccionCarne.PesoVivoKg,
                    KilosCarneObtenidos = animal.SalidaAnimal.ProduccionCarne.KilosCarneObtenidos,
                    Observacion = animal.SalidaAnimal.ProduccionCarne.Observacion,
                    RegistradoPor = ObtenerNombreUsuario(animal.SalidaAnimal.ProduccionCarne.RegistradoPor),
                    FechaRegistro = animal.SalidaAnimal.ProduccionCarne.FechaRegistro
                },

                ProduccionesLeche = animal.ProduccionesLeche
                    .OrderByDescending(p => p.Fecha)
                    .Select(p => new AnimalProduccionLecheDetalleDto
                    {
                        Id = p.Id,
                        Fecha = p.Fecha,
                        CantidadDeLitros = p.CantidadDeLitros,
                        Observacion = p.Observacion,
                        RegistradoPor = ObtenerNombreUsuario(p.RegistradoPor)
                    })
                    .ToList(),

                Celos = animal.Celos
                    .OrderByDescending(c => c.FechaDeteccion)
                    .Select(c => new AnimalCeloDetalleDto
                    {
                        Id = c.Id,
                        FechaDeteccion = c.FechaDeteccion,
                        FechaFin = c.FechaFin,
                        DetectadoPor = ObtenerNombreUsuario(c.DetectadoPor),
                        RegistradoPor = ObtenerNombreUsuario(c.RegistradoPor),
                        Observacion = c.Observacion
                    })
                    .ToList(),

                ServiciosComoHembra = animal.ServiciosComoHembra
                    .OrderByDescending(s => s.Fecha)
                    .Select(s => ConvertirServicioAnimalDto(s))
                    .ToList(),

                ServiciosComoMacho = animal.ServiciosComoMacho
                    .OrderByDescending(s => s.Fecha)
                    .Select(s => ConvertirServicioAnimalDto(s))
                    .ToList(),

                NacimientoComoCria = animal.NacimientoComoCria == null ? null : new AnimalNacimientoComoCriaDetalleDto
                {
                    Id = animal.NacimientoComoCria.Id,
                    ServicioReproductivoId = animal.NacimientoComoCria.ServicioReproductivoId,
                    AsistidoPor = animal.NacimientoComoCria.AsistidoPor != null
                        ? ObtenerNombreUsuario(animal.NacimientoComoCria.AsistidoPor)
                        : null,
                    Observacion = animal.NacimientoComoCria.Observacion,
                    RegistradoPor = ObtenerNombreUsuario(animal.NacimientoComoCria.RegistradoPor),
                    FechaRegistro = animal.NacimientoComoCria.FechaRegistro
                },

                HijosComoMadre = animal.HijosComoMadre
                    .OrderByDescending(h => h.FechaNacimiento)
                    .Select(h => new AnimalHijoDetalleDto
                    {
                        Id = h.Id,
                        NumeroCaravana = h.NumeroCaravana,
                        Descripcion = h.Descripcion,
                        FechaNacimiento = h.FechaNacimiento,
                        Activo = h.Activo
                    })
                    .ToList(),

                HijosComoPadre = animal.HijosComoPadre
                    .OrderByDescending(h => h.FechaNacimiento)
                    .Select(h => new AnimalHijoDetalleDto
                    {
                        Id = h.Id,
                        NumeroCaravana = h.NumeroCaravana,
                        Descripcion = h.Descripcion,
                        FechaNacimiento = h.FechaNacimiento,
                        Activo = h.Activo
                    })
                    .ToList(),

                MuestrasSemenDonadas = animal.MuestrasSemenDonadas
                    .OrderByDescending(m => m.FechaRegistro)
                    .Select(m => new AnimalMuestraSemenDonadaDetalleDto
                    {
                        Id = m.Id,
                        Codigo = m.Codigo,
                        Proveedor = m.Proveedor,
                        Raza = m.Raza != null ? m.Raza.Nombre : null,
                        CantidadDisponible = m.CantidadDisponible,
                        Observacion = m.Observacion,
                        RegistradoPor = ObtenerNombreUsuario(m.RegistradoPor),
                        FechaRegistro = m.FechaRegistro,
                        ServiciosUsados = m.ServiciosReproductivos.Count
                    })
                    .ToList()
            };
        }

        private AnimalServicioDetalleDto ConvertirServicioAnimalDto(ServicioReproductivo servicio)
        {
            return new AnimalServicioDetalleDto
            {
                Id = servicio.Id,
                Fecha = servicio.Fecha,
                TipoReproduccion = servicio.TipoReproduccion.Nombre,
                Resultado = servicio.ResultadoReproduccion.Nombre,
                Responsable = ObtenerNombreUsuario(servicio.Responsable),
                NumeroCaravanaHembra = servicio.Hembra != null ? servicio.Hembra.NumeroCaravana : null,
                NumeroCaravanaMacho = servicio.Macho != null ? servicio.Macho.NumeroCaravana : null,
                CodigoMuestraSemen = servicio.MuestraSemen != null ? servicio.MuestraSemen.Codigo : null,
                FechaConfirmacion = servicio.FechaConfirmacion,
                PartoCerrado = servicio.PartoCerrado,
                Observacion = servicio.Observacion
            };
        }

        private string ObtenerNombreUsuario(Usuario usuario)
        {
            return $"{usuario.Nombre} {usuario.Apellido}".Trim();
        }
    }
}