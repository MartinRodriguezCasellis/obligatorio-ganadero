using ProyectoGanadero.Entity;
using ProyectoGanadero.Repositories;

namespace ProyectoGanadero.Services
{
    public class EspecieService
    {
        private readonly EspecieRepository _especieRepository;

        public EspecieService(EspecieRepository especieRepository)
        {
            _especieRepository = especieRepository;
        }

        public List<Especie> ObtenerTodas()
        {
            return _especieRepository.ObtenerTodas();
        }

        public Especie? ObtenerPorId(int id)
        {
            return _especieRepository.ObtenerPorId(id);
        }

        public string Crear(Especie especie)
        {
            if (string.IsNullOrWhiteSpace(especie.Nombre))
            {
                return "El nombre de la especie es obligatorio.";
            }

            Especie? especieExistente = _especieRepository.ObtenerPorNombre(especie.Nombre);

            if (especieExistente != null)
            {
                return "Ya existe una especie con ese nombre.";
            }

            especie.Activo = true;

            _especieRepository.Crear(especie);

            return "OK";
        }

        public string Actualizar(int id, Especie especie)
        {
            Especie? especieBuscada = _especieRepository.ObtenerPorId(id);

            if (especieBuscada == null)
            {
                return "La especie no existe.";
            }

            if (string.IsNullOrWhiteSpace(especie.Nombre))
            {
                return "El nombre de la especie es obligatorio.";
            }

            especieBuscada.Nombre = especie.Nombre;
            especieBuscada.Activo = especie.Activo;

            _especieRepository.Actualizar(especieBuscada);

            return "OK";
        }

        public string Eliminar(int id)
        {
            Especie? especieBuscada = _especieRepository.ObtenerPorId(id);

            if (especieBuscada == null)
            {
                return "La especie no existe.";
            }

            _especieRepository.Eliminar(especieBuscada);

            return "OK";
        }
    }
}