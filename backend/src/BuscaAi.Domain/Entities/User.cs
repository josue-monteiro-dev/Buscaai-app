using BuscaAi.Domain.Common;

namespace BuscaAi.Domain.Entities;

public class User : BaseEntity
{
    public string Name { get; private set; } = null!;
    public string Email { get; private set; } = null!;
    public string? Phone { get; private set; }
    public string PasswordHash { get; private set; } = null!;

    private User() { }

    public User(string name, string email, string passwordHash, string? phone = null)
    {
        Name = name;
        Email = email;
        PasswordHash = passwordHash;
        Phone = phone;
    }
}
