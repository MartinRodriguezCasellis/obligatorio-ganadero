using ProyectoGanadero.DTOS.TiposIngresoAnimal;
using ProyectoGanadero.Entity;
using ProyectoGanadero.Repositories;

namespace ProyectoGanadero.Services
{
    public class TipoIngresoAnimalService
    {
        private readonly TipoIngresoAnimalRepository _tipoIngresoAnimalRepository;

        public TipoIngresoAnimalService(TipoIngresoAnimalRepository tipoIngresoAnimalRepository)
        {
            _tipoIngresoAnimalRepository = tipoIngresoAnimalRepository;
        }

        public async Task<List<TipoIngresoAnimalDetalleDto>> ObtenerTodosAsync()
        {
            List<TipoIngresoAnimal> tipos = await _tipoIngresoAnimalRepository.ObtenerTodosAsync();

            return tipos.Select(t => ConvertirADetalleDto(t)).ToList();
        }

        public async Task<TipoIngresoAnimalDetalleDto?> ObtenerPorIdAsync(int id)
        {
            TipoIngresoAnimal? tipo = await _tipoIngresoAnimalRepository.ObtenerPorIdAsync(id);

            if (tipo == null)
            {
                return null;
            }

            return ConvertirADetalleDto(tipo);
        }

        public async Task<ResultadoTipoIngresoAnimalDto> CrearTipoIngresoAnimalAsync(CrearTipoIngresoAnimalDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Nombre))
            {
                return new ResultadoTipoIngresoAnimalDto
                {
                    Exito = false,
                    Mensaje = "El nombre del tipo de ingreso es obligatorio."
                };
            }

            TipoIngresoAnimal? existente = await _tipoIngresoAnimalRepository.ObtenerPorNombreAsync(dto.Nombre);

            if (existente != null)
            {
                return new ResultadoTipoIngresoAnimalDto
                {
                    Exito = false,
                    Mensaje = "Ya existe un tipo de ingreso con ese nombre."
                };
            }

            TipoIngresoAnimal tipoIngresoAnimal = new TipoIngresoAnimal
            {
                Nombre = dto.Nombre,
                Descripcion = dto.Descripcion,
                Activo = true
            };

            await _tipoIngresoAnimalRepository.CrearAsync(tipoIngresoAnimal);

            return new ResultadoTipoIngresoAnimalDto
            {
                Exito = true,
                Mensaje = "Tipo de ingreso creado correctamente.",
                TipoIngresoAnimal = ConvertirADetalleDto(tipoIngresoAnimal)
            };
        }

        public async Task<ResultadoTipoIngresoAnimalDto> ActualizarTipoIngresoAnimalAsync(int id, ActualizarTipoIngresoAnimalDto dto)
        {
            TipoIngresoAnimal? tipoIngresoAnimal = await _tipoIngresoAnimalRepository.ObtenerPorIdAsync(id);

            if (tipoIngresoAnimal == null)
            {
                return new ResultadoTipoIngresoAnimalDto
                {
                    Exito = false,
                    Mensaje = "El tipo de ingreso no existe."
                };
            }

            if (string.IsNullOrWhiteSpace(dto.Nombre))
            {
                return new ResultadoTipoIngresoAnimalDto
                {
                    Exito = false,
                    Mensaje = "El nombre del tipo de ingreso es obligatorio."
                };
            }

            TipoIngresoAnimal? existente = await _tipoIngresoAnimalRepository.ObtenerPorNombreAsync(dto.Nombre);

            if (existente != null && existente.Id != id)
            {
                return new ResultadoTipoIngresoAnimalDto
                {
                    Exito = false,
                    Mensaje = "Ya existe un tipo de ingreso con ese nombre."
                };
            }

            tipoIngresoAnimal.Nombre = dto.Nombre;
            tipoIngresoAnimal.Descripcion = dto.Descripcion;
            tipoIngresoAnimal.Activo = dto.Activo;

            await _tipoIngresoAnimalRepository.ActualizarAsync(tipoIngresoAnimal);

            return new ResultadoTipoIngresoAnimalDto
            {
                Exito = true,
                Mensaje = "Tipo de ingreso actualizado correctamente.",
                TipoIngresoAnimal = ConvertirADetalleDto(tipoIngresoAnimal)
            };
        }

        public async Task<ResultadoTipoIngresoAnimalDto> EliminarTipoIngresoAnimalAsync(int id)
        {
            TipoIngresoAnimal? tipoIngresoAnimal = await _tipoIngresoAnimalRepository.ObtenerPorIdAsync(id);

            if (tipoIngresoAnimal == null)
            {
                return new ResultadoTipoIngresoAnimalDto
                {
                    Exito = false,
                    Mensaje = "El tipo de ingreso no existe."
                };
            }

            bool estaUsado = await _tipoIngresoAnimalRepository.EstaUsadoEnIngresosAsync(id);

            if (estaUsado)
            {
                return new ResultadoTipoIngresoAnimalDto
                {
                    Exito = false,
                    Mensaje = "No se puede eliminar el tipo de ingreso porque está siendo usado por uno o más ingresos de animales."
                };
            }

            await _tipoIngresoAnimalRepository.EliminarAsync(tipoIngresoAnimal);

            return new ResultadoTipoIngresoAnimalDto
            {
                Exito = true,
                Mensaje = "Tipo de ingreso eliminado correctamente."
            };
        }

        private TipoIngresoAnimalDetalleDto ConvertirADetalleDto(TipoIngresoAnimal tipoIngresoAnimal)
        {
            return new TipoIngresoAnimalDetalleDto
            {
                Id = tipoIngresoAnimal.Id,
                Nombre = tipoIngresoAnimal.Nombre,
                Descripcion = tipoIngresoAnimal.Descripcion,
                Activo = tipoIngresoAnimal.Activo
            };
        }
    }
}