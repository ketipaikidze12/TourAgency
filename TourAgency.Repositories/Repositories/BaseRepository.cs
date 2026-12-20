using Microsoft.EntityFrameworkCore;
using TourAgency.Entities.Interface;
using TourAgency.Repositories.Interfaces;

namespace TourAgency.Repositories.Repositories;

internal abstract class BaseRepository<T> : IBaseRepository<T> where T : class
{
    private readonly DbSet<T> _dbSet;
    private bool _disposed = false;
    
    
    protected DbSet<T> DbSet => _disposed
        ? throw new ObjectDisposedException(GetType().Name)
        : _dbSet;

    public BaseRepository(TourAgencyDbContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        _dbSet = context.Set<T>();
    }
    
    public virtual T? GetById( params object []id)
    {
        ArgumentNullException.ThrowIfNull(id);
        return DbSet.Find(id) ?? throw new KeyNotFoundException($"{typeof(T).Name} with ID {id} was not found.");
    }
    
    public virtual IEnumerable<T> GetAll()
    {
        return DbSet.AsNoTracking().ToList();
    }
    
    public virtual void Insert(T entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        DbSet.Add(entity);
    }

    public virtual void Update(T entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        if (entity is IUpdatable item)
            item.UpdateDate = DateTime.Now;
        DbSet.Update(entity);
    }
    
    public virtual void Delete(params object [] id)
    {
        ArgumentNullException.ThrowIfNull(id);
        var entity = GetById(id);
        if (entity is ISoftDeletable item)
        {
            item.IsActive = false;
            item.UpdateDate = DateTime.Now;
        }
        else
        {
            DbSet.Remove(entity!);
        }
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    private void Dispose(bool disposing)
    {
        if (_disposed)
            return;
        _disposed = true;
    }
    
    ~BaseRepository()
    {
        Dispose(false);
    }
}