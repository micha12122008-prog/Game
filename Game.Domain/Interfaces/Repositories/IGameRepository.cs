using Game.Domain.Models;

namespace Game.Domain.Interfaces.Repositories;

public interface IGameRepository
{
    Task<IEnumerable<Models.Game>> GetAll();
    Task<IEnumerable<Models.Game>> GetByFilter(GameFilter filter);
    Task<Models.Game?> GetById(int id);
    Task<Models.Game> Add(Models.Game game);
    Task<Models.Game?> Update(Models.Game game);
    Task<bool> Delete(int id);
}