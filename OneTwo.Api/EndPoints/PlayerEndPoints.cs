using OneTwo.Api.Dtos;

namespace OneTwo.Api.EndPoints
{

    public static class PlayerEndPoints
    {
        const string GetPlayerEndPointName = "GetPlayer";
        static List<PlayerDTO> games = new List<PlayerDTO>
        {
            new PlayerDTO(1, "Mohamed Rashad", "m.rashad@example.com", 25, DateOnly.FromDateTime(DateTime.Now)),
            new PlayerDTO(2, "Krio", "kiro@example.com", 36, DateOnly.FromDateTime(DateTime.Now))
        };
        public static void MapEndPoints(this WebApplication app)
        {
            var gameGroup = app.MapGroup("/Games");
            gameGroup.MapGet("", () => games);

            gameGroup.MapGet("/{id}", (int id) =>
            {
                var game = games.FirstOrDefault(g => g.id == id);
                if (game == null)
                {
                    return Results.NotFound();
                }
                return Results.Ok(game);
            }).WithName(GetPlayerEndPointName);


            gameGroup.MapPost("", (PlayerDTO GameToCreate) =>
            {
                PlayerDTO newGame = new PlayerDTO(games.Count + 1, GameToCreate.name, GameToCreate.email, GameToCreate.age, GameToCreate.dateCreated);
                games.Add(newGame);
                return Results.CreatedAtRoute(GetPlayerEndPointName, new { id = newGame.id }, newGame);
            });


            gameGroup.MapPut("/{id}", (int id, PlayerDTO GameToUpdate) =>
            {
                var existingGame = games.FirstOrDefault(g => g.id == id);
                if (existingGame is null)
                {
                    return Results.NotFound();
                }
                var updatedGame = new PlayerDTO(id, GameToUpdate.name, GameToUpdate.email, GameToUpdate.age, GameToUpdate.dateCreated);
                games.Remove(existingGame);
                games.Add(updatedGame);
                return Results.NoContent();
            });
            gameGroup.MapDelete("/{id}", (int id) =>
            {
                var existingGame = games.FirstOrDefault(g => g.id == id);
                if (existingGame is null)
                {
                    return Results.NotFound();
                }
                games.Remove(existingGame);
                return Results.NoContent();
            });
        }
    }
}
