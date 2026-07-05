using ProyectoGanadero.DTOS.IngresosAnimal;
using ProyectoGanadero.Entity;
using ProyectoGanadero.Repositories;

namespace ProyectoGanadero.Services
{
    public class IngresoAnimalService
    {
        private readonly IngresoAnimalRepository _ingresoAnimalRepository;

        public IngresoAnimalService(IngresoAnimalRepository ingresoAnimalRepository)
        {
            _ingresoAnimalRepository = ingresoAnimalRepository;
        }

        public async Task<List<IngresoAnimalDetalleDto>> ObtenerTodosAsync()
        {
            List<IngresoAnimal> ingresos = await _ingresoAnimalRepository.ObtenerTodosAsync();

            return ingresos.Select(i => ConvertirADetalleDto(i)).ToList();
        }

        public async Task<IngresoAnimalDetalleDto?> ObtenerPorIdAsync(int id)
        {
            IngresoAnimal? ingresoAnimal = await _ingresoAnimalRepository.ObtenerPorIdAsync(id);

            if (ingresoAnimal == null)
            {
                return null;
            }

            return ConvertirADetalleDto(ingresoAnimal);
        }

        public async Task<IngresoAnimalDetalleDto?> ObtenerPorAnimalIdAsync(int animalId)
        {
            IngresoAnimal? ingresoAnimal = await _ingresoAnimalRepository.ObtenerPorAnimalIdAsync(animalId);

            if (ingresoAnimal == null)
            {
                return null;
            }

            return ConvertirADetalleDto(ingresoAnimal);
        }

        public async Task<ResultadoIngresoAnimalDto> CrearIngresoAnimalAsync(CrearIngresoAnimalDto dto)
        {
            string? error = await ValidarDatosCrear(dto);

            if (error != null)
            {
                return new ResultadoIngresoAnimalDto
                {
                    Exito = false,
                    Mensaje = error
                };
            }

            IngresoAnimal ingresoAnimal = new IngresoAnimal
            {
                AnimalId = dto.AnimalId,
                TipoIngresoAnimalId = dto.TipoIngresoAnimalId,
                FechaIngreso = dto.FechaIngreso,
                Origen = dto.Origen,
                Observacion = dto.Observacion,
                RegistradoPorId = dto.RegistradoPorId,
                FechaRegistro = DateTime.Now
            };

            await _ingresoAnimalRepository.CrearAsync(ingresoAnimal);

            IngresoAnimal? ingresoCreado = await _ingresoAnimalRepository.ObtenerPorIdAsync(ingresoAnimal.Id);

            return new ResultadoIngresoAnimalDto
            {
                Exito = true,
                Mensaje = "Ingreso de animal registrado correctamente.",
                IngresoAnimal = ConvertirADetalleDto(ingresoCreado!)
            };
        }

        public async Task<ResultadoIngresoAnimalDto> ActualizarIngresoAnimalAsync(int id, ActualizarIngresoAnimalDto dto)
        {
            IngresoAnimal? ingresoAnimal = await _ingresoAnimalRepository.ObtenerPorIdAsync(id);

            if (ingresoAnimal == null)
            {
                return new ResultadoIngresoAnimalDto
                {
                    Exito = false,
                    Mensaje = "El ingreso del animal no existe."
                };
            }

            string? error = await ValidarDatosActualizar(dto);

            if (error != null)
            {
                return new ResultadoIngresoAnimalDto
                {
                    Exito = false,
                    Mensaje = error
                };
            }

            ingresoAnimal.TipoIngresoAnimalId = dto.TipoIngresoAnimalId;
            ingresoAnimal.FechaIngreso = dto.FechaIngreso;
            ingresoAnimal.Origen = dto.Origen;
            ingresoAnimal.Observacion = dto.Observacion;
            ingresoAnimal.RegistradoPorId = dto.RegistradoPorId;

            await _ingresoAnimalRepository.ActualizarAsync(ingresoAnimal);

            IngresoAnimal? ingresoActualizado = await _ingresoAnimalRepository.ObtenerPorIdAsync(id);

            return new ResultadoIngresoAnimalDto
            {
                Exito = true,
                Mensaje = "Ingreso de animal actualizado correctamente.",
                IngresoAnimal = ConvertirADetalleDto(ingresoActualizado!)
            };
        }

        public async Task<ResultadoIngresoAnimalDto> EliminarIngresoAnimalAsync(int id)
        {
            IngresoAnimal? ingresoAnimal = await _ingresoAnimalRepository.ObtenerPorIdAsync(id);

            if (ingresoAnimal == null)
            {
                return new ResultadoIngresoAnimalDto
                {
                    Exito = false,
                    Mensaje = "El ingreso del animal no existe."
                };
            }

            await _ingresoAnimalRepository.EliminarAsync(ingresoAnimal);

            return new ResultadoIngresoAnimalDto
            {
                Exito = true,
                Mensaje = "Ingreso de animal eliminado correctamente."
            };
        }

        private async Task<string?> ValidarDatosCrear(CrearIngresoAnimalDto dto)
        {
            if (!await _ingresoAnimalRepository.ExisteAnimalAsync(dto.AnimalId))
            {
                return "El animal indicado no existe.";
            }

            if (await _ingresoAnimalRepository.AnimalTieneIngresoAsync(dto.AnimalId))
            {
                return "El animal ya tiene un ingreso registrado.";
            }

            if (!await _ingresoAnimalRepository.ExisteTipoIngresoAnimalActivoAsync(dto.TipoIngresoAnimalId))
            {
                return "El tipo de ingreso indicado no existe o está inactivo.";
            }

            if (dto.FechaIngreso == default)
            {
                return "La fecha de ingreso es obligatoria.";
            }

            if (dto.FechaIngreso > DateTime.Now)
            {
                return "La fecha de ingreso no puede ser futura.";
            }

            if (!await _ingresoAnimalRepository.ExisteUsuarioActivoAsync(dto.RegistradoPorId))
            {
                return "El usuario que registra no existe o está inactivo.";
            }

            return null;
        }

        private async Task<string?> ValidarDatosActualizar(ActualizarIngresoAnimalDto dto)
        {
            if (!await _ingresoAnimalRepository.ExisteTipoIngresoAnimalActivoAsync(dto.TipoIngresoAnimalId))
            {
                return "El tipo de ingreso indicado no existe o está inactivo.";
            }

            if (dto.FechaIngreso == default)
            {
                return "La fecha de ingreso es obligatoria.";
            }

            if (dto.FechaIngreso > DateTime.Now)
            {
                return "La fecha de ingreso no puede ser futura.";
            }

            if (!await _ingresoAnimalRepository.ExisteUsuarioActivoAsync(dto.RegistradoPorId))
            {
                return "El usuario que registra no existe o está inactivo.";
            }

            return null;
        }

        private IngresoAnimalDetalleDto ConvertirADetalleDto(IngresoAnimal ingresoAnimal)
        {
            return new IngresoAnimalDetalleDto
            {
                Id = ingresoAnimal.Id,
                AnimalId = ingresoAnimal.AnimalId,
                NumeroCaravanaAnimal = ingresoAnimal.Animal != null ? ingresoAnimal.Animal.NumeroCaravana : null,
                TipoIngresoAnimalId = ingresoAnimal.TipoIngresoAnimalId,
                NombreTipoIngresoAnimal = ingresoAnimal.TipoIngresoAnimal != null ? ingresoAnimal.TipoIngresoAnimal.Nombre : string.Empty,
                FechaIngreso = ingresoAnimal.FechaIngreso,
                Origen = ingresoAnimal.Origen,
                Observacion = ingresoAnimal.Observacion,
                RegistradoPorId = ingresoAnimal.RegistradoPorId,
                NombreRegistradoPor = ingresoAnimal.RegistradoPor != null ? $"{ingresoAnimal.RegistradoPor.Nombre} {ingresoAnimal.RegistradoPor.Apellido}" : string.Empty,
                FechaRegistro = ingresoAnimal.FechaRegistro
            };
        }
    }
}