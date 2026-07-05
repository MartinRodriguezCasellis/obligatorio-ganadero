using Microsoft.EntityFrameworkCore;
using ProyectoGanadero.Data;
using ProyectoGanadero.Entity;

namespace ProyectoGanadero.Repositories
{
    public class EspecieRepository
    {
        private readonly AppDbContext _context;

        public EspecieRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<Especie> ObtenerTodas()
        {
            return _context.Especies
                .OrderBy(e => e.Nombre)
                .ToList();
        }

        public Especie? ObtenerPorId(int id)
        {
            return _context.Especies
                .FirstOrDefault(e => e.Id == id);
        }

        public Especie? ObtenerPorNombre(string nombre)
        {
            return _context.Especies
                .FirstOrDefault(e => e.Nombre == nombre);
        }

        public void Crear(Especie especie)
        {
            _context.Especies.Add(especie);
            _context.SaveChanges();
        }

        public void Actualizar(Especie especie)
        {
            _context.Especies.Update(especie);
            _context.SaveChanges();
        }

        public void Eliminar(Especie especie)
        {
            especie.Activo = false;
            _context.Especies.Update(especie);
            _context.SaveChanges();
        }
    }
}