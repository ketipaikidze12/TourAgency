namespace TourAgency.Repositories.Interfaces;

public interface IBaseRepository<T> : IDisposable
{
     public T? GetById(params object []id);

     public IEnumerable<T> GetAll();

     public void Insert(T entity);

     public void Update(T entity);

     public void Delete(params object [] id);
}