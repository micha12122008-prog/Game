namespace Game.Domain.Interfaces.Repositories;

public interface ICountryRepository
{
    Task<IEnumerable<Models.Country>> GetAll();
    Task<Models.Country?> GetById(string isoCode);
    Task<Models.Country> Add(Models.Country country);
    Task<Models.Country?> Update(Models.Country country);
    Task<bool> Delete(string isoCode);
}