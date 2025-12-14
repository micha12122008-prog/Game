using Game.Domain.Interfaces.Repositories;
using Game.Storage;
using Game.Storage.Repositories;
using Games.WebApi.Services;
using Microsoft.EntityFrameworkCore;

namespace Games.WebApi;

public static class DependencyInjection
{
    public static IServiceCollection AddWeb(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<GameContext>(options => options.UseInMemoryDatabase("Game"));

        services.AddScoped<IGameRepository, GameRepository>();
        services.AddScoped<GameService>();
        
        return services;
    }
}