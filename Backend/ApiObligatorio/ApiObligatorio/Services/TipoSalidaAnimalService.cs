using ProyectoGanadero.DTOS.TiposSalidaAnimal;
using ProyectoGanadero.Entity;
using ProyectoGanadero.Repositories;

namespace ProyectoGanadero.Services
{
    public class TipoSalidaAnimalService
    {
        private readonly TipoSalidaAnimalRepository _tipoSalidaAnimalRepository;

        public TipoSalidaAnimalService(TipoSalidaAnimalRepository tipoSalidaAnimalRepository)
        {
            _tipoSalidaAnimalRepository = tipoSalidaAnimalRepository;
        }

        public async Task<List<TipoSalidaAnimalDetalleDto>> ObtenerTodosAsync()
        {
            List<TipoSalidaAnimal> tipos = await _tipoSalidaAnimalRepository.ObtenerTodosAsync();

            return tipos.Select(t => ConvertirADetalleDto(t)).ToList();
        }

        public async Task<TipoSalidaAnimalDetalleDto?> ObtenerPorIdAsync(int id)
        {
            TipoSalidaAnimal? tipoSalidaAnimal = await _tipoSalidaAnimalRepository.ObtenerPorIdAsync(id);

            if (tipoSalidaAnimal == null)
            {
                return null;
            }

            return ConvertirADetalleDto(tipoSalidaAnimal);
        }

        public async Task<ResultadoTipoSalidaAnimalDto> CrearTipoSalidaAnimalAsync(CrearTipoSalidaAnimalDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Nombre))
            {
                return new ResultadoTipoSalidaAnimalDto
                {
                    Exito = false,
                    Mensaje = "El nombre del tipo de salida es obligatorio."
                };
            }

            TipoSalidaAnimal? existente = await _tipoSalidaAnimalRepository.ObtenerPorNombreAsync(dto.Nombre);

            if (existente != null)
            {
                return new ResultadoTipoSalidaAnimalDto
                {
                    Exito = false,
                    Mensaje = "Ya existe un tipo de salida con ese nombre."
                };
            }

            TipoSalidaAnimal tipoSalidaAnimal = new TipoSalidaAnimal
            {
                Nombre = dto.Nombre,
                Descripcion = dto.Descripcion,
                Activo = true
            };

            await _tipoSalidaAnimalRepository.CrearAsync(tipoSalidaAnimal);

            return new ResultadoTipoSalidaAnimalDto
            {
                Exito = true,
                Mensaje = "Tipo de salida creado correctamente.",
                TipoSalidaAnimal = ConvertirADetalleDto(tipoSalidaAnimal)
            };
        }

        public async Task<ResultadoTipoSalidaAnimalDto> ActualizarTipoSalidaAnimalAsync(int id, ActualizarTipoSalidaAnimalDto dto)
        {
            TipoSalidaAnimal? tipoSalidaAnimal = await _tipoSalidaAnimalRepository.ObtenerPorIdAsync(id);

            if (tipoSalidaAnimal == null)
            {
                return new ResultadoTipoSalidaAnimalDto
                {
                    Exito = false,
                    Mensaje = "El tipo de salida no existe."
                };
            }

            if (string.IsNullOrWhiteSpace(dto.Nombre))
            {
                return new ResultadoTipoSalidaAnimalDto
                {
                    Exito = false,
                    Mensaje = "El nombre del tipo de salida es obligatorio."
                };
            }

            TipoSalidaAnimal? existente = await _tipoSalidaAnimalRepository.ObtenerPorNombreAsync(dto.Nombre);

            if (existente != null && existente.Id != id)
            {
                return new ResultadoTipoSalidaAnimalDto
                {
                    Exito = false,
                    Mensaje = "Ya existe un tipo de salida con ese nombre."
                };
            }

            tipoSalidaAnimal.Nombre = dto.Nombre;
            tipoSalidaAnimal.Descripcion = dto.Descripcion;
            tipoSalidaAnimal.Activo = dto.Activo;

            await _tipoSalidaAnimalRepository.ActualizarAsync(tipoSalidaAnimal);

            return new ResultadoTipoSalidaAnimalDto
            {
                Exito = true,
                Mensaje = "Tipo de salida actualizado correctamente.",
                TipoSalidaAnimal = ConvertirADetalleDto(tipoSalidaAnimal)
            };
        }

        public async Task<ResultadoTipoSalidaAnimalDto> EliminarTipoSalidaAnimalAsync(int id)
        {
            TipoSalidaAnimal? tipoSalidaAnimal = await _tipoSalidaAnimalRepository.ObtenerPorIdAsync(id);

            if (tipoSalidaAnimal == null)
            {
                return new ResultadoTipoSalidaAnimalDto
                {
                    Exito = false,
                    Mensaje = "El tipo de salida no existe."
                };
            }

            bool estaUsado = await _tipoSalidaAnimalRepository.EstaUsadoEnSalidasAsync(id);

            if (estaUsado)
            {
                return new ResultadoTipoSalidaAnimalDto
                {
                    Exito = false,
                    Mensaje = "No se puede eliminar el tipo de salida porque está siendo usado por una o más salidas de animales."
                };
            }

            await _tipoSalidaAnimalRepository.EliminarAsync(tipoSalidaAnimal);

            return new ResultadoTipoSalidaAnimalDto
            {
                Exito = true,
                Mensaje = "Tipo de salida eliminado correctamente."
            };
        }

        private TipoSalidaAnimalDetalleDto ConvertirADetalleDto(TipoSalidaAnimal tipoSalidaAnimal)
        {
            return new TipoSalidaAnimalDetalleDto
            {
                Id = tipoSalidaAnimal.Id,
                Nombre = tipoSalidaAnimal.Nombre,
                Descripcion = tipoSalidaAnimal.Descripcion,
                Activo = tipoSalidaAnimal.Activo
            };
        }
    }
}