using DemostraciónAPI.Entities;
using DemostraciónAPI.Repositories;
using DemostraciónAPI.DTOs;

namespace DemostraciónAPI.Services
{
    public class ProductoService : IService<Producto, ProductoDto>
    {
        private readonly IRepository<Producto> _repository;
        private readonly IRepository<Categoria> _categoriaRepository;

        public ProductoService(IRepository<Producto> repository, IRepository<Categoria> categoriaRepository)
        {
            _repository = repository;
            _categoriaRepository = categoriaRepository;
        }

        public async Task<IEnumerable<Producto>> Get()
        {
            return await _repository.Get();
        }

        public async Task<Producto> GetById(int id)
        {
            return await _repository.GetById(id);
        }

        public async Task<Producto> Add(ProductoDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Nombre))
                return null;

            if (dto.Precio <= 0)
                return null;

            var categoria = await _categoriaRepository.GetById(dto.CategoriaId);
            if (categoria == null)
                return null;

            var producto = new Producto
            {
                Nombre = dto.Nombre,
                Precio = dto.Precio,
                CategoriaId = dto.CategoriaId
            };

            await _repository.Add(producto);
            await _repository.Save();
            return producto;
        }

        public async Task<Producto> Update(int id, ProductoDto dto)
        {
            var existingProducto = await _repository.GetById(id);
            if (existingProducto == null)
                return null;

            if (string.IsNullOrWhiteSpace(dto.Nombre))
                return null;

            if (dto.Precio <= 0)
                return null;

            var categoria = await _categoriaRepository.GetById(dto.CategoriaId);
            if (categoria == null)
                return null;

            existingProducto.Nombre = dto.Nombre;
            existingProducto.Precio = dto.Precio;
            existingProducto.CategoriaId = dto.CategoriaId;
            
            _repository.Update(existingProducto);
            await _repository.Save();
            
            return existingProducto;
        }

        public async Task<Producto> Delete(int id)
        {
            var producto = await _repository.GetById(id);
            if (producto == null)
                return null;

            _repository.Delete(producto);
            await _repository.Save();
            
            return producto;
        }
    }
}
