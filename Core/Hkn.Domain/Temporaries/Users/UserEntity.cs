namespace Hkn.Domain.Temporaries.Users;

public class UserEntity
{
    public Guid Id { get; set; }

    public required string Email { get; set; }

    public required string Prenom { get; set; }

    public required string Nom { get; set; }
}
