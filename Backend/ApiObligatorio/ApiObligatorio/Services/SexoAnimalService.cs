using ProyectoGanadero.DTOS.SexosAnimal;
using ProyectoGanadero.Entity;
using ProyectoGanadero.Repositories;

namespace ProyectoGanadero.Services
{
    public class SexoAnimalService
    {
        private readonly SexoAnimalRepository _sexoAnimalRepository;

        public SexoAnimalService(SexoAnimalRepository sexoAnimalRepository)
        {
            _sexoAnimalRepository = sexoAnimalRepository;
        }

        public async Task<List<SexoAnimalDetalleDto>> ObtenerTodosAsync()
        {
            List<SexoAnimal> sexosAnimal = await _sexoAnimalRepository.ObtenerTodosAsync();

            return sexosAnimal.Select(s => ConvertirADetalleDto(s)).ToList();
        }

        public async Task<SexoAnimalDetalleDto?> ObtenerPorIdAsync(int id)
        {
            SexoAnimal? sexoAnimal = await _sexoAnimalRepository.ObtenerPorIdAsync(id);

            if (sexoAnimal == null)
            {
                return null;
            }

            return ConvertirADetalleDto(sexoAnimal);
        }

        public async Task<ResultadoSexoAnimalDto> CrearSexoAnimalAsync(CrearSexoAnimalDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Nombre))
            {
                return new ResultadoSexoAnimalDto
                {
                    Exito = false,
                    Mensaje = "El nombre del sexo animal es obligatorio."
                };
            }

            SexoAnimal? existente = await _sexoAnimalRepository.ObtenerPorNombreAsync(dto.Nombre);

            if (existente != null)
            {
                return new ResultadoSexoAnimalDto
                {
                    Exito = false,
                    Mensaje = "Ya existe un sexo animal con ese nombre."
                };
            }

            SexoAnimal sexoAnimal = new SexoAnimal
            {
                Nombre = dto.Nombre
            };

            await _sexoAnimalRepository.CrearAsync(sexoAnimal);

            return new ResultadoSexoAnimalDto
            {
                Exito = true,
                Mensaje = "Sexo animal creado correctamente.",
                SexoAnimal = ConvertirADetalleDto(sexoAnimal)
            };
        }

        public async Task<ResultadoSexoAnimalDto> ActualizarSexoAnimalAsync(int id, ActualizarSexoAnimalDto dto)
        {
            SexoAnimal? sexoAnimal = await _sexoAnimalRepository.ObtenerPorIdAsync(id);

            if (sexoAnimal == null)
            {
                return new ResultadoSexoAnimalDto
                {
                    Exito = false,
                    Mensaje = "El sexo animal no existe."
                };
            }

            if (string.IsNullOrWhiteSpace(dto.Nombre))
            {
                return new ResultadoSexoAnimalDto
                {
                    Exito = false,
                    Mensaje = "El nombre del sexo animal es obligatorio."
                };
            }

            SexoAnimal? existente = await _sexoAnimalRepository.ObtenerPorNombreAsync(dto.Nombre);

            if (existente != null && existente.Id != id)
            {
                return new ResultadoSexoAnimalDto
                {
                    Exito = false,
                    Mensaje = "Ya existe un sexo animal con ese nombre."
                };
            }

            sexoAnimal.Nombre = dto.Nombre;

            await _sexoAnimalRepository.ActualizarAsync(sexoAnimal);

            return new ResultadoSexoAnimalDto
            {
                Exito = true,
                Mensaje = "Sexo animal actualizado correctamente.",
                SexoAnimal = ConvertirADetalleDto(sexoAnimal)
            };
        }

        public async Task<ResultadoSexoAnimalDto> EliminarSexoAnimalAsync(int id)
        {
            SexoAnimal? sexoAnimal = await _sexoAnimalRepository.ObtenerPorIdAsync(id);

            if (sexoAnimal == null)
            {
                return new ResultadoSexoAnimalDto
                {
                    Exito = false,
                    Mensaje = "El sexo animal no existe."
                };
            }

            await _sexoAnimalRepository.EliminarAsync(sexoAnimal);

            return new ResultadoSexoAnimalDto
            {
                Exito = true,
                Mensaje = "Sexo animal eliminado correctamente."
            };
        }

        private SexoAnimalDetalleDto ConvertirADetalleDto(SexoAnimal sexoAnimal)
        {
            return new SexoAnimalDetalleDto
            {
                Id = sexoAnimal.Id,
                Nombre = sexoAnimal.Nombre
            };
        }
    }
}