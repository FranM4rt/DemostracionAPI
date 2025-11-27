using DemostraciónAPI.Entities;
using Microsoft.EntityFrameworkCore;

namespace DemostraciónAPI.Repositories
{
    public class ProductoRepository : IRepository<Producto>
    {
        private readonly ApplicationDbContext _context;

        public ProductoRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Producto>> Get() =>
            await _context.Productos.Include(p => p.Categoria).ToListAsync();

        public async Task<Producto> GetById(int id) =>
            await _context.Productos.Include(p => p.Categoria)
                                    .FirstOrDefaultAsync(p => p.Id == id);

        public async Task Add(Producto entity) =>
            await _context.Productos.AddAsync(entity);

        public void Update(Producto entity) =>
            _context.Productos.Update(entity);

        public void Delete(Producto entity) =>
            _context.Productos.Remove(entity);

        public async Task Save() =>
            await _context.SaveChangesAsync();
    }
}
