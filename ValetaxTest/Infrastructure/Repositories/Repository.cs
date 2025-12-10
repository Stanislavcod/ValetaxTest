using Microsoft.EntityFrameworkCore;
using ValetaxTest.Abstractions.Repositories;
using ValetaxTest.Abstractions.Specifications;
using ValetaxTest.Data;
using ValetaxTest.Infrastructure.Specifications;

namespace ValetaxTest.Infrastructure.Repositories;

public class Repository<T> : IRepository<T> where T : class
{
    private readonly ApplicationDbContext _dbContext;
    private readonly DbSet<T> _dbSet;

    public Repository(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
        _dbSet = _dbContext.Set<T>();
    }

    public IQueryable<T> Query() => _dbSet.AsQueryable();

    public async Task<T?> GetByIdAsync(int id)
    {
        return await _dbSet.FindAsync(id);
    }

    public async Task<IReadOnlyList<T>> ListAsync(ISpecification<T> specification)
    {
        var queryable = SpecificationEvaluator.GetQuery(_dbSet.AsQueryable(), specification);
        return await queryable.ToListAsync();
    }

    public async Task<T?> FirstOrDefaultAsync(ISpecification<T> specification)
    {
        var queryable = SpecificationEvaluator.GetQuery(_dbSet.AsQueryable(), specification);
        return await queryable.FirstOrDefaultAsync();
    }

    public async Task AddAsync(T entity)
    {
        await _dbSet.AddAsync(entity);
    }

    public void Update(T entity)
    {
        _dbSet.Update(entity);
    }

    public void Remove(T entity)
    {
        _dbSet.Remove(entity);
    }
}
