namespace Game.Domain.Interfaces.Repositories;

public interface IStudioRepository
{
    Task<IEnumerable<Models.Studio>> GetAll();
    Task<Models.Studio?> GetById(int id);
    Task<Models.Studio> Add(Models.Studio studio);
    Task<Models.Studio?> Update(Models.Studio studio);
    Task<bool> Delete(int id);
}