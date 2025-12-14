using AutoMapper;
using Game.Domain.Interfaces.Repositories;
using Game.Domain.Models;
using Games.WebApi.Requests;
using Games.WebApi.Responses;

namespace Games.WebApi.Services;

public class GameService
{
    private readonly IGameRepository _repo;
    private readonly IMapper _mapper;

    public GameService(IGameRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }
    
    public async Task<IEnumerable<GameResponse>> GetAll()
    {
        var games = await _repo.GetAll();
        return _mapper.Map<IEnumerable<GameResponse>>(games);
    }
    
    public async Task<GameResponse?> GetById(int id)
    {
        var game = await _repo.GetById(id);
        return _mapper.Map<GameResponse?>(game);
    }
    
    public async Task<GameResponse> Add(GameRequest request)
    {
        var game = _mapper.Map<Game.Domain.Models.Game>(request);
        await _repo.Add(game);
        return _mapper.Map<GameResponse>(game);
    }
    
    public async Task<GameResponse?> Update(int id, GameRequest request)
    {
        var game = await _repo.GetById(id);
        if (game == null)
            return null;

        _mapper.Map(request, game);
        await _repo.Update(game);

        return _mapper.Map<GameResponse>(game);
    }
    
    public async Task<bool> Delete(int id)
    {
        return await _repo.Delete(id);
    }
    
    public async Task<PagedResponse<GameResponse>> GetByFilter(GameFilter filter)
    {
        var games = await _repo.GetByFilter(filter);

        var totalCount = games.Count();

        var data = games
            .Skip(filter.Offset)
            .Take(filter.Limit)
            .ToList();

        return new PagedResponse<GameResponse>
        {
            Page = (filter.Offset / Math.Max(filter.Limit, 1)) + 1,
            PageSize = filter.Limit,
            Count = data.Count,
            TotalCount = totalCount,
            Data = _mapper.Map<IEnumerable<GameResponse>>(data)
        };
    }
}
