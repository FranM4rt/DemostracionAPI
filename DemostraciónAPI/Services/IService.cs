namespace DemostraciónAPI.Services
{
    public interface IService<TEntity, TDto>
    {
        Task<IEnumerable<TEntity>> Get();
        Task<TEntity> GetById(int id);
        Task<TEntity> Add(TDto dto);
        Task<TEntity> Update(int id, TDto dto);
        Task<TEntity> Delete(int id);
    }
}
