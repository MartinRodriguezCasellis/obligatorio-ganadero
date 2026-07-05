using ProyectoGanadero.DTOS.MuestrasSemen;
using ProyectoGanadero.Entity;
using ProyectoGanadero.Repositories;

namespace ProyectoGanadero.Services
{
    public class MuestraSemenService
    {
        private readonly MuestraSemenRepository _muestraSemenRepository;

        public MuestraSemenService(MuestraSemenRepository muestraSemenRepository)
        {
            _muestraSemenRepository = muestraSemenRepository;
        }

        public async Task<List<MuestraSemenDetalleDto>> ObtenerTodasAsync()
        {
            List<MuestraSemen> muestras = await _muestraSemenRepository.ObtenerTodasAsync();

            return muestras.Select(m => ConvertirADetalleDto(m)).ToList();
        }

        public async Task<MuestraSemenDetalleDto?> ObtenerPorIdAsync(int id)
        {
            MuestraSemen? muestraSemen = await _muestraSemenRepository.ObtenerPorIdAsync(id);

            if (muestraSemen == null)
            {
                return null;
            }

            return ConvertirADetalleDto(muestraSemen);
        }

        public async Task<ResultadoMuestraSemenDto> CrearMuestraSemenAsync(CrearMuestraSemenDto dto)
        {
            string? error = await ValidarDatosMuestraSemen(
                dto.Codigo,
                dto.DonanteAnimalId,
                dto.NombreDonanteExterno,
                dto.Proveedor,
                dto.RazaId,
                dto.CantidadDisponible,
                dto.RegistradoPorId,
                null
            );

            if (error != null)
            {
                return new ResultadoMuestraSemenDto
                {
                    Exito = false,
                    Mensaje = error
                };
            }

            int? razaIdFinal = await ObtenerRazaFinalAsync(dto.DonanteAnimalId, dto.RazaId);

            MuestraSemen muestraSemen = new MuestraSemen
            {
                Codigo = dto.Codigo,
                DonanteAnimalId = dto.DonanteAnimalId,
                NombreDonanteExterno = dto.DonanteAnimalId.HasValue ? null : dto.NombreDonanteExterno,
                Proveedor = dto.DonanteAnimalId.HasValue ? null : dto.Proveedor,
                RazaId = razaIdFinal,
                CantidadDisponible = dto.CantidadDisponible,
                Observacion = dto.Observacion,
                RegistradoPorId = dto.RegistradoPorId,
                FechaRegistro = DateTime.Now
            };

            await _muestraSemenRepository.CrearAsync(muestraSemen);

            MuestraSemen? muestraCreada = await _muestraSemenRepository.ObtenerPorIdAsync(muestraSemen.Id);

            return new ResultadoMuestraSemenDto
            {
                Exito = true,
                Mensaje = "Muestra de semen registrada correctamente.",
                MuestraSemen = ConvertirADetalleDto(muestraCreada!)
            };
        }

        public async Task<ResultadoMuestraSemenDto> ActualizarMuestraSemenAsync(int id, ActualizarMuestraSemenDto dto)
        {
            MuestraSemen? muestraSemen = await _muestraSemenRepository.ObtenerPorIdAsync(id);

            if (muestraSemen == null)
            {
                return new ResultadoMuestraSemenDto
                {
                    Exito = false,
                    Mensaje = "La muestra de semen no existe."
                };
            }

            string? error = await ValidarDatosMuestraSemen(
                dto.Codigo,
                dto.DonanteAnimalId,
                dto.NombreDonanteExterno,
                dto.Proveedor,
                dto.RazaId,
                dto.CantidadDisponible,
                dto.RegistradoPorId,
                id
            );

            if (error != null)
            {
                return new ResultadoMuestraSemenDto
                {
                    Exito = false,
                    Mensaje = error
                };
            }

            int? razaIdFinal = await ObtenerRazaFinalAsync(dto.DonanteAnimalId, dto.RazaId);

            bool tieneServicios = await _muestraSemenRepository.TieneServiciosReproductivosAsync(id);

            if (tieneServicios)
            {
                if (muestraSemen.DonanteAnimalId != dto.DonanteAnimalId || muestraSemen.RazaId != razaIdFinal)
                {
                    return new ResultadoMuestraSemenDto
                    {
                        Exito = false,
                        Mensaje = "No se puede cambiar el donante o la raza porque la muestra ya fue usada en servicios reproductivos."
                    };
                }
            }

            muestraSemen.Codigo = dto.Codigo;
            muestraSemen.DonanteAnimalId = dto.DonanteAnimalId;
            muestraSemen.NombreDonanteExterno = dto.DonanteAnimalId.HasValue ? null : dto.NombreDonanteExterno;
            muestraSemen.Proveedor = dto.DonanteAnimalId.HasValue ? null : dto.Proveedor;
            muestraSemen.RazaId = razaIdFinal;
            muestraSemen.CantidadDisponible = dto.CantidadDisponible;
            muestraSemen.Observacion = dto.Observacion;
            muestraSemen.RegistradoPorId = dto.RegistradoPorId;

            await _muestraSemenRepository.ActualizarAsync(muestraSemen);

            MuestraSemen? muestraActualizada = await _muestraSemenRepository.ObtenerPorIdAsync(id);

            return new ResultadoMuestraSemenDto
            {
                Exito = true,
                Mensaje = "Muestra de semen actualizada correctamente.",
                MuestraSemen = ConvertirADetalleDto(muestraActualizada!)
            };
        }

        public async Task<ResultadoMuestraSemenDto> EliminarMuestraSemenAsync(int id)
        {
            MuestraSemen? muestraSemen = await _muestraSemenRepository.ObtenerPorIdAsync(id);

            if (muestraSemen == null)
            {
                return new ResultadoMuestraSemenDto
                {
                    Exito = false,
                    Mensaje = "La muestra de semen no existe."
                };
            }

            bool tieneServicios = await _muestraSemenRepository.TieneServiciosReproductivosAsync(id);

            if (tieneServicios)
            {
                return new ResultadoMuestraSemenDto
                {
                    Exito = false,
                    Mensaje = "No se puede eliminar la muestra porque ya fue usada en servicios reproductivos."
                };
            }

            await _muestraSemenRepository.EliminarAsync(muestraSemen);

            return new ResultadoMuestraSemenDto
            {
                Exito = true,
                Mensaje = "Muestra de semen eliminada correctamente."
            };
        }

        private async Task<string?> ValidarDatosMuestraSemen(
            string? codigo,
            int? donanteAnimalId,
            string? nombreDonanteExterno,
            string? proveedor,
            int? razaId,
            int cantidadDisponible,
            int registradoPorId,
            int? idActual)
        {
            if (!string.IsNullOrWhiteSpace(codigo))
            {
                MuestraSemen? existente = await _muestraSemenRepository.ObtenerPorCodigoAsync(codigo);

                if (existente != null && (!idActual.HasValue || existente.Id != idActual.Value))
                {
                    return "Ya existe una muestra de semen con ese código.";
                }
            }

            if (donanteAnimalId.HasValue)
            {
                if (!await _muestraSemenRepository.ExisteAnimalActivoAsync(donanteAnimalId.Value))
                {
                    return "El animal donante no existe o está inactivo.";
                }

                if (!await _muestraSemenRepository.AnimalActivoEsMachoAsync(donanteAnimalId.Value))
                {
                    return "Solo se puede registrar muestra de semen de animales machos.";
                }

                int? razaDonanteId = await _muestraSemenRepository.ObtenerRazaIdAnimalAsync(donanteAnimalId.Value);

                if (!razaDonanteId.HasValue)
                {
                    return "El animal donante no tiene raza asignada.";
                }

                if (razaId.HasValue && razaId.Value != razaDonanteId.Value)
                {
                    return "La raza de la muestra debe coincidir con la raza del animal donante.";
                }
            }
            else
            {
                if (string.IsNullOrWhiteSpace(nombreDonanteExterno) && string.IsNullOrWhiteSpace(proveedor))
                {
                    return "Debe indicar un donante animal o datos del donante externo.";
                }

                if (razaId.HasValue)
                {
                    if (!await _muestraSemenRepository.ExisteRazaAsync(razaId.Value))
                    {
                        return "La raza indicada no existe.";
                    }
                }
            }

            if (cantidadDisponible < 0)
            {
                return "La cantidad disponible no puede ser negativa.";
            }

            if (!await _muestraSemenRepository.ExisteUsuarioActivoAsync(registradoPorId))
            {
                return "El usuario que registra no existe o está inactivo.";
            }

            return null;
        }

        private async Task<int?> ObtenerRazaFinalAsync(int? donanteAnimalId, int? razaId)
        {
            if (donanteAnimalId.HasValue)
            {
                return await _muestraSemenRepository.ObtenerRazaIdAnimalAsync(donanteAnimalId.Value);
            }

            return razaId;
        }

        private MuestraSemenDetalleDto ConvertirADetalleDto(MuestraSemen muestraSemen)
        {
            return new MuestraSemenDetalleDto
            {
                Id = muestraSemen.Id,

                Codigo = muestraSemen.Codigo,

                DonanteAnimalId = muestraSemen.DonanteAnimalId,
                NumeroCaravanaDonante = muestraSemen.DonanteAnimal != null
                    ? muestraSemen.DonanteAnimal.NumeroCaravana
                    : null,

                NombreDonanteExterno = muestraSemen.NombreDonanteExterno,

                Proveedor = muestraSemen.Proveedor,

                RazaId = muestraSemen.RazaId,
                NombreRaza = muestraSemen.Raza != null ? muestraSemen.Raza.Nombre : null,

                CantidadDisponible = muestraSemen.CantidadDisponible,

                Observacion = muestraSemen.Observacion,

                RegistradoPorId = muestraSemen.RegistradoPorId,
                NombreRegistradoPor = muestraSemen.RegistradoPor != null
                    ? $"{muestraSemen.RegistradoPor.Nombre} {muestraSemen.RegistradoPor.Apellido}"
                    : string.Empty,

                FechaRegistro = muestraSemen.FechaRegistro
            };
        }
    }
}