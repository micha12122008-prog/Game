using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Game.Storage.Repositories.Base;

public abstract class BaseRepository<TEntity> where TEntity : class
{
    protected readonly GameContext _context;
    protected readonly DbSet<TEntity> _dbSet;

    protected BaseRepository(GameContext context)
    {
        _context = context;
        _dbSet = context.Set<TEntity>();
    }

    public virtual async Task<IEnumerable<TEntity>> GetAll()
    {
        return await _dbSet.AsNoTracking().ToListAsync();
    }

    public virtual async Task<TEntity?> GetById(int id)
    {
        return await _dbSet.FindAsync(id);
    }

    public virtual async Task<TEntity> Add(TEntity entity)
    {
        await _dbSet.AddAsync(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public virtual async Task<TEntity?> Update(TEntity entity)
    {
        _dbSet.Update(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public virtual async Task<bool> Delete(int id)
    {
        var entity = await _dbSet.FindAsync(id);
        if (entity == null)
            return false;

        _dbSet.Remove(entity);
        await _context.SaveChangesAsync();
        return true;
    }

    public virtual async Task<IEnumerable<TEntity>> GetAllAsync(
        Expression<Func<TEntity, bool>>? filter = null,
        int pageNumber = 1,
        int pageSize = 10)
    {
        IQueryable<TEntity> query = _dbSet;

        if (filter != null)
            query = query.Where(filter);

        if (pageNumber > 0 && pageSize > 0)
            query = query.Skip((pageNumber - 1) * pageSize).Take(pageSize);

        return await query.AsNoTracking().ToListAsync();
    }
}