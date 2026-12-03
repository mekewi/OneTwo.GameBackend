namespace OneTwo.Api.Dtos
{
    public record PlayerDTO(
        int id,
        string name,
        string email,
        int age,
        DateOnly dateCreated
        );
}
