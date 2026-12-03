namespace OneTwo.Api.Dtos
{
    public record PlayerDTO(
        int id,
        string name,
        string email,
        string experience,
        int level,
        int age,
        DateOnly createdAt,
        DateOnly updatedAt
        );
}
