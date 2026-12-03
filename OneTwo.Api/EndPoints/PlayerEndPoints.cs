using OneTwo.Api.Dtos;

namespace OneTwo.Api.EndPoints
{

    public static class PlayerEndPoints
    {
        const string GetPlayerEndPointName = "GetPlayer";
        static List<PlayerDTO> games = new List<PlayerDTO>
        {
            new PlayerDTO(1, "Mohamed Rashad", "m.rashad@example.com", "Beginner", 1000, 25, DateOnly.FromDateTime(DateTime.Now), DateOnly.FromDateTime(DateTime.Now)),
            new PlayerDTO(2, "Kiro", "kiro@example.com", "Intermediate", 2000, 36, DateOnly.FromDateTime(DateTime.Now), DateOnly.FromDateTime(DateTime.Now))
        };
        public static void MapPlayersEndPoints(this WebApplication app)
        {
            var playersGroup = app.MapGroup("/Players");
            playersGroup.MapGet("", () => games);

            playersGroup.MapGet("/{id}", (int id) =>
            {
                var game = games.FirstOrDefault(g => g.id == id);
                if (game == null)
                {
                    return Results.NotFound();
                }
                return Results.Ok(game);
            }).WithName(GetPlayerEndPointName);


            playersGroup.MapPost("", (CreatePlayerDTO playerToCreate) =>
            {
                PlayerDTO newGame = new PlayerDTO(games.Count + 1, playerToCreate.name, playerToCreate.email, playerToCreate.experience,playerToCreate.level, playerToCreate.age, DateOnly.FromDateTime(DateTime.Now), DateOnly.FromDateTime(DateTime.Now));
                games.Add(newGame);
                return Results.CreatedAtRoute(GetPlayerEndPointName, new { id = newGame.id }, newGame);
            });


            playersGroup.MapPut("/{id}", (int id, UpdatePlayerDTO playerToUpdate) =>
            {
                var existingPlayer = games.FirstOrDefault(g => g.id == id);
                if (existingPlayer is null)
                {
                    return Results.NotFound();
                }
                var updatedPlayer = new PlayerDTO(id, playerToUpdate.name, playerToUpdate.email, playerToUpdate.experience, playerToUpdate.level, playerToUpdate.age, existingPlayer.createdAt, DateOnly.FromDateTime(DateTime.Now));
                games.Remove(existingPlayer);
                games.Add(updatedPlayer);
                return Results.NoContent();
            });
            playersGroup.MapDelete("/{id}", (int id) =>
            {
                var existingPlayer = games.FirstOrDefault(g => g.id == id);
                if (existingPlayer is null)
                {
                    return Results.NotFound();
                }
                games.Remove(existingPlayer);
                return Results.NoContent();
            });
        }
    }
}
