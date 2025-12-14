using Game.Domain.Models;
using Games.WebApi.Requests;
using Games.WebApi.Services;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Games.WebApi.Controllers;

[ApiController]
[Route("api/games")]
public class GamesController : ControllerBase
{
    private readonly GameService _service;

    public GamesController(GameService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var sw = Stopwatch.StartNew();

        try
        {
            var data = await _service.GetAll();
            sw.Stop();

            return Ok(new
            {
                ExecutionTimeMs = sw.ElapsedMilliseconds,
                Data = data
            });
        }
        catch (Exception ex)
        {
            sw.Stop();
            return StatusCode(500, new
            {
                Error = "Server error while fetching games",
                Details = ex.Message,
                ExecutionTimeMs = sw.ElapsedMilliseconds
            });
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var sw = Stopwatch.StartNew();

        try
        {
            var data = await _service.GetById(id);
            sw.Stop();

            if (data == null)
                return NotFound(new
                {
                    Message = $"Game with id {id} not found",
                    ExecutionTimeMs = sw.ElapsedMilliseconds
                });

            return Ok(new
            {
                ExecutionTimeMs = sw.ElapsedMilliseconds,
                Data = data
            });
        }
        catch (Exception ex)
        {
            sw.Stop();
            return StatusCode(500, new
            {
                Error = "Server error while fetching game",
                Details = ex.Message,
                ExecutionTimeMs = sw.ElapsedMilliseconds
            });
        }
    }

    [HttpPost]
    public async Task<IActionResult> Add(GameRequest request)
    {
        var sw = Stopwatch.StartNew();

        try
        {
            var data = await _service.Add(request);
            sw.Stop();

            return Ok(new
            {
                ExecutionTimeMs = sw.ElapsedMilliseconds,
                Data = data
            });
        }
        catch (Exception ex)
        {
            sw.Stop();
            return StatusCode(500, new
            {
                Error = "Server error while adding game",
                Details = ex.Message,
                ExecutionTimeMs = sw.ElapsedMilliseconds
            });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, GameRequest request)
    {
        var sw = Stopwatch.StartNew();

        try
        {
            var data = await _service.Update(id, request);
            sw.Stop();

            if (data == null)
                return NotFound(new
                {
                    Message = $"Game with id {id} not found",
                    ExecutionTimeMs = sw.ElapsedMilliseconds
                });

            return Ok(new
            {
                ExecutionTimeMs = sw.ElapsedMilliseconds,
                Data = data
            });
        }
        catch (Exception ex)
        {
            sw.Stop();
            return StatusCode(500, new
            {
                Error = "Server error while updating game",
                Details = ex.Message,
                ExecutionTimeMs = sw.ElapsedMilliseconds
            });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var sw = Stopwatch.StartNew();

        try
        {
            var success = await _service.Delete(id);
            sw.Stop();

            if (!success)
                return NotFound(new
                {
                    Message = $"Game with id {id} not found",
                    ExecutionTimeMs = sw.ElapsedMilliseconds
                });

            return Ok(new
            {
                Message = "Game deleted successfully",
                ExecutionTimeMs = sw.ElapsedMilliseconds
            });
        }
        catch (Exception ex)
        {
            sw.Stop();
            return StatusCode(500, new
            {
                Error = "Server error while deleting game",
                Details = ex.Message,
                ExecutionTimeMs = sw.ElapsedMilliseconds
            });
        }
    }

    [HttpGet("filter")]
    public async Task<IActionResult> GetByFilter([FromQuery] GameFilter filter)
    {
        try
        {
            var result = await _service.GetByFilter(filter);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new
            {
                Error = "Server error while filtering games",
                Details = ex.Message
            });
        }
    }
}
