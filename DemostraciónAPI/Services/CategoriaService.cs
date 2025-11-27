using DemostraciónAPI.Entities;
using DemostraciónAPI.Repositories;
using DemostraciónAPI.DTOs;

namespace DemostraciónAPI.Services
{
    public class CategoriaService : IService<Categoria, CategoriaDto>
    {
        private readonly IRepository<Categoria> _repository;

        public CategoriaService(IRepository<Categoria> repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Categoria>> Get()
        {
            return await _repository.Get();
        }

        public async Task<Categoria> GetById(int id)
        {
            return await _repository.GetById(id);
        }

        public async Task<Categoria> Add(CategoriaDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Nombre))
                return null;

            if (dto.Nombre.Length > 100)
                return null;

            var categoria = new Categoria
            {
                Nombre = dto.Nombre
            };

            await _repository.Add(categoria);
            await _repository.Save();
            return categoria;
        }

        public async Task<Categoria> Update(int id, CategoriaDto dto)
        {
            var existingCategoria = await _repository.GetById(id);
            if (existingCategoria == null)
                return null;

            if (string.IsNullOrWhiteSpace(dto.Nombre))
                return null;

            if (dto.Nombre.Length > 100)
                return null;
            
            existingCategoria.Nombre = dto.Nombre;
            
            _repository.Update(existingCategoria);
            await _repository.Save();
            
            return existingCategoria;
        }

        public async Task<Categoria> Delete(int id)
        {
            var categoria = await _repository.GetById(id);
            if (categoria == null)
                return null;
            
            _repository.Delete(categoria);
            await _repository.Save();
            
            return categoria;
        }
    }
}
