using AutoMapper;
using Games.WebApi.Requests;
using Games.WebApi.Responses;

namespace Games.WebApi;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<GameRequest, Game.Domain.Models.Game>()
            .ReverseMap();
        CreateMap<Game.Domain.Models.Game, GameResponse>()
            .ReverseMap();
    }
}