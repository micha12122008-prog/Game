using Game.Domain.Interfaces.Repositories;
using Game.Domain.Models;
using Game.Storage.Repositories.Base;
using Microsoft.EntityFrameworkCore;

namespace Game.Storage.Repositories;

public class GameRepository : BaseRepository<Domain.Models.Game>, IGameRepository
{
    public GameRepository(GameContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Domain.Models.Game>> GetByFilter(GameFilter filter)
    {
        var query = _dbSet.AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Title))
            query = query.Where(g => g.Title.Contains(filter.Title));

        if (!string.IsNullOrWhiteSpace(filter.Genre))
            query = query.Where(g => g.Genre == filter.Genre);

        if (!string.IsNullOrWhiteSpace(filter.Studio))
            query = query.Where(g => g.Studio.Contains(filter.Studio));

        if (filter.MinRating.HasValue)
            query = query.Where(g => g.Rating >= filter.MinRating.Value);

        if (filter.MaxRating.HasValue)
            query = query.Where(g => g.Rating <= filter.MaxRating.Value);

        if (filter.MinPrice.HasValue)
            query = query.Where(g => g.Price >= filter.MinPrice.Value);

        if (filter.MaxPrice.HasValue)
            query = query.Where(g => g.Price <= filter.MaxPrice.Value);

        if (filter.MinYear.HasValue)
            query = query.Where(g => g.ReleaseTime.Year >= filter.MinYear.Value);

        if (filter.MaxYear.HasValue)
            query = query.Where(g => g.ReleaseTime.Year <= filter.MaxYear.Value);

        query = query.OrderBy(g => g.Title);

        if (filter.Limit > 0)
            query = query.Skip(filter.Offset).Take(filter.Limit);

        return await query
            .AsNoTracking()
            .ToListAsync();
    }
}