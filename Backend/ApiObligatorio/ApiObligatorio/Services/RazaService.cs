using ProyectoGanadero.Dtos.Razas;
using ProyectoGanadero.DTOs.Razas;
using ProyectoGanadero.Entity;
using ProyectoGanadero.Repositories;

namespace ProyectoGanadero.Services
{
    public class RazaService
    {
        private readonly RazaRepository _razaRepository;

        public RazaService(RazaRepository razaRepository)
        {
            _razaRepository = razaRepository;
        }

        public async Task<List<RazaDetalleDto>> ObtenerTodasAsync()
        {
            List<Raza> razas = await _razaRepository.ObtenerTodasAsync();

            return razas.Select(r => ConvertirADetalleDto(r)).ToList();
        }

        public async Task<RazaDetalleDto?> ObtenerPorIdAsync(int id)
        {
            Raza? raza = await _razaRepository.ObtenerPorIdAsync(id);

            if (raza == null)
            {
                return null;
            }

            return ConvertirADetalleDto(raza);
        }

        public async Task<ResultadoRazaDto> CrearRazaAsync(CrearRazaDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Nombre))
            {
                return new ResultadoRazaDto
                {
                    Exito = false,
                    Mensaje = "El nombre de la raza es obligatorio."
                };
            }

            bool existeEspecie = await _razaRepository.ExisteEspecieAsync(dto.EspecieId);

            if (!existeEspecie)
            {
                return new ResultadoRazaDto
                {
                    Exito = false,
                    Mensaje = "La especie indicada no existe."
                };
            }

            Raza? razaExistente = await _razaRepository.ObtenerPorNombreYEspecieAsync(dto.Nombre, dto.EspecieId);

            if (razaExistente != null)
            {
                return new ResultadoRazaDto
                {
                    Exito = false,
                    Mensaje = "Ya existe una raza con ese nombre para esa especie."
                };
            }

            Raza raza = new Raza
            {
                Nombre = dto.Nombre,
                EspecieId = dto.EspecieId,
                Activo = true
            };

            await _razaRepository.CrearAsync(raza);

            Raza? razaCreada = await _razaRepository.ObtenerPorIdAsync(raza.Id);

            return new ResultadoRazaDto
            {
                Exito = true,
                Mensaje = "Raza creada correctamente.",
                Raza = ConvertirADetalleDto(razaCreada!)
            };
        }

        public async Task<ResultadoRazaDto> ActualizarRazaAsync(int id, ActualizarRazaDto dto)
        {
            Raza? raza = await _razaRepository.ObtenerPorIdAsync(id);

            if (raza == null)
            {
                return new ResultadoRazaDto
                {
                    Exito = false,
                    Mensaje = "La raza no existe."
                };
            }

            if (string.IsNullOrWhiteSpace(dto.Nombre))
            {
                return new ResultadoRazaDto
                {
                    Exito = false,
                    Mensaje = "El nombre de la raza es obligatorio."
                };
            }

            bool existeEspecie = await _razaRepository.ExisteEspecieAsync(dto.EspecieId);

            if (!existeEspecie)
            {
                return new ResultadoRazaDto
                {
                    Exito = false,
                    Mensaje = "La especie indicada no existe."
                };
            }

            Raza? razaExistente = await _razaRepository.ObtenerPorNombreYEspecieAsync(dto.Nombre, dto.EspecieId);

            if (razaExistente != null && razaExistente.Id != id)
            {
                return new ResultadoRazaDto
                {
                    Exito = false,
                    Mensaje = "Ya existe una raza con ese nombre para esa especie."
                };
            }

            raza.Nombre = dto.Nombre;
            raza.EspecieId = dto.EspecieId;
            raza.Activo = dto.Activo;

            await _razaRepository.ActualizarAsync(raza);

            Raza? razaActualizada = await _razaRepository.ObtenerPorIdAsync(id);

            return new ResultadoRazaDto
            {
                Exito = true,
                Mensaje = "Raza actualizada correctamente.",
                Raza = ConvertirADetalleDto(razaActualizada!)
            };
        }

        public async Task<ResultadoRazaDto> EliminarRazaAsync(int id)
        {
            Raza? raza = await _razaRepository.ObtenerPorIdAsync(id);

            if (raza == null)
            {
                return new ResultadoRazaDto
                {
                    Exito = false,
                    Mensaje = "La raza no existe."
                };
            }

            await _razaRepository.EliminarAsync(raza);

            return new ResultadoRazaDto
            {
                Exito = true,
                Mensaje = "Raza eliminada correctamente."
            };
        }

        private RazaDetalleDto ConvertirADetalleDto(Raza raza)
        {
            return new RazaDetalleDto
            {
                Id = raza.Id,
                Nombre = raza.Nombre,
                EspecieId = raza.EspecieId,
                NombreEspecie = raza.Especie != null ? raza.Especie.Nombre : string.Empty,
                Activo = raza.Activo
            };
        }
    }
}