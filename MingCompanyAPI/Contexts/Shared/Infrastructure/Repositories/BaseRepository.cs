using MingCompanyAPI.Contexts.Shared.Domain.Repositories;

namespace MingCompanyAPI.Contexts.Shared.Infrastructure.Repositories;

public class BaseRepository<TEntity> : IBaseRepository<TEntity> where TEntity : class
{
    protected readonly List<TEntity> _entities = new();

    public Task AddAsync(TEntity entity)
    {
        _entities.Add(entity);
        return Task.CompletedTask;
    }

    public Task<TEntity?> FindByIdAsync(int id)
    {
        var idProperty = typeof(TEntity).GetProperty("Id");
        if (idProperty == null)
            throw new InvalidOperationException($"Entity {typeof(TEntity).Name} does not have an Id property.");

        var entity = _entities.FirstOrDefault(e =>
        {
            var entityId = idProperty.GetValue(e);
            return entityId?.Equals(id) == true;
        });

        return Task.FromResult(entity);
    }

    public void Update(TEntity entity)
    {
        // En memoria no necesita hacer nada porque la referencia ya está actualizada
    }

    public void Remove(TEntity entity)
    {
        _entities.Remove(entity);
    }

    public Task<IEnumerable<TEntity>> ListAsync()
    {
        return Task.FromResult<IEnumerable<TEntity>>(_entities.ToList());
    }
}