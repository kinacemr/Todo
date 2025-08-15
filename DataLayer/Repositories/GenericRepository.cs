using DataLayer.Contexts;
using Domain;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace DataLayer.Repositories;
public class GenericRepository<T>(TodoDbContext context) : IGenericRepository<T> where T : class
{

    private readonly DbSet<T> _dbSet = context.Set<T>();

    public IQueryable<T> GetAll() => _dbSet.AsQueryable().AsNoTracking(); 
    public IQueryable<T> Where(Expression<Func<T, bool>> predicate) => _dbSet.Where(predicate).AsNoTracking();

    public ValueTask<T> GetByIdAsync(int id) => _dbSet.FindAsync(id);

    public async ValueTask AddAsync(T entity) => await _dbSet.AddAsync(entity);

    public void Update(T entity)
    {
        _dbSet.Update(entity);
        context.SaveChanges();
    }

    public void Delete(T entity)
    {
        _dbSet.Remove(entity);
        context.SaveChanges();
    }

    public void Create(T entity)
    {
        _dbSet.Add(entity);
        context.SaveChanges();
    }
}
