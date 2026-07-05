using Microsoft.EntityFrameworkCore;
using ProyectoGanadero.Data;
using ProyectoGanadero.Entity;

namespace ProyectoGanadero.Repositories
{
    public class AuthRepository
    {
        private readonly AppDbContext _context;

        public AuthRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Usuario?> ObtenerUsuarioPorEmailAsync(string email)
        {
            return await _context.Usuarios
                .Include(u => u.Rol)
                .FirstOrDefaultAsync(u => u.Email == email && u.Activo);
        }
    }
}