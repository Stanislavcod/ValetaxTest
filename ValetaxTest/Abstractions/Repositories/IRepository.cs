using ValetaxTest.Abstractions.Specifications;

namespace ValetaxTest.Abstractions.Repositories;

public interface IRepository<T> where T : class
{
    Task<T?> GetAsync(int id);

    Task<IReadOnlyList<T>> ListAsync(ISpecification<T> specification);

    Task<T?> GetAsync(ISpecification<T> specification);

    Task AddAsync(T entity);

    void Update(T entity);

    void Remove(T entity);

    IQueryable<T> Query();
}