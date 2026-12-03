using System.ComponentModel.DataAnnotations;

namespace OneTwo.Api.Dtos
{
    public record UpdatePlayerDTO(
        [property: Required][StringLength(100)] string name,
        [property: Required][EmailAddress] string email,
        [property: Required] string experience,
        [property: Required] int level,
        [property: Required][Range(1, 100)] int age
    );
}
