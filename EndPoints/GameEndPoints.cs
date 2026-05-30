using GameStore.Api.Data;
using GameStore.Api.Dtos;
using GameStore.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Api.EndPoints;

public static class GameEndPoints
{
  const string GetGameEndPointName = "GetGame";

  public static void MapGameEndPoints(this WebApplication app)
  {
    var group = app.MapGroup("/games");
    //GET/games
    group.MapGet("/", async (GameStoreContext dbContext) =>
      await dbContext.Games.Include(game => game.Genre).
      Select(game => new GameSummaryDto(game.Id,
      game.Name,
       game.Genre!.Name,
       game.Price,
        game.ReleaseDate)).AsNoTracking().ToListAsync());

    group.MapGet("/{id}", async (int id, GameStoreContext dbContext) =>
    {
      var game = await dbContext.Games.FindAsync(id);
      return game is null ? Results.NotFound() : Results.Ok(
        new GameDetailsDto(game.Id, game.Name, game.GenreId, game.Price, game.ReleaseDate)
          );

    }).WithName(GetGameEndPointName);

    //POST/games
    group.MapPost("/", async (CreateGameDto newGame, GameStoreContext dbContext) =>
      {
        Game game = new()
        {
          Name = newGame.Name,
          GenreId = newGame.GenreId,
          Price = newGame.Price,
          ReleaseDate = newGame.ReleaseDate
        };
        dbContext.Games.Add(game);
        await dbContext.SaveChangesAsync();
        GameDetailsDto gameDto = new(game.Id, game.Name, game.GenreId, game.Price, game.ReleaseDate);
        return Results.CreatedAtRoute(GetGameEndPointName, new { id = gameDto.Id }, gameDto);
      });


    //PUT/ games
    group.MapPut("/{id}", async (int id, UpdateGameDto updatedGame, GameStoreContext dbContext) =>
    {
      var existing = await dbContext.Games.FindAsync(id);
      if (existing is null) return Results.NotFound();
      existing.Name = updatedGame.Name;
      existing.Price = updatedGame.Price;
      existing.GenreId = updatedGame.GenreId;
      existing.ReleaseDate = updatedGame.ReleaseDate;
      await dbContext.SaveChangesAsync();
      return Results.NoContent();
    });

    //DELETE/ games
    group.MapDelete("/{id}", async (int id, GameStoreContext dbContext) =>
    {
      await dbContext.Games
        .Where(game => game.Id == id)
        .ExecuteDeleteAsync();
      return Results.NoContent();
    });

  }

}