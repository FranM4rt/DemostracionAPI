using DemostraciónAPI.Entities;
using Microsoft.EntityFrameworkCore;

namespace DemostraciónAPI.Repositories
{
    public class CategoriaRepository : IRepository<Categoria>
    {
        private readonly ApplicationDbContext _context;

        public CategoriaRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Categoria>> Get() =>
            await _context.Categorias.Include(c => c.Productos).ToListAsync();

        public async Task<Categoria> GetById(int id) =>
            await _context.Categorias.Include(c => c.Productos)
                                     .FirstOrDefaultAsync(c => c.Id == id);

        public async Task Add(Categoria entity) =>
            await _context.Categorias.AddAsync(entity);

        public void Update(Categoria entity) =>
            _context.Categorias.Update(entity);

        public void Delete(Categoria entity) =>
            _context.Categorias.Remove(entity);

        public async Task Save() =>
            await _context.SaveChangesAsync();
    }
}
