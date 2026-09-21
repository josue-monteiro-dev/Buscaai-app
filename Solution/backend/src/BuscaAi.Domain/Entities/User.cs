using BuscaAi.Domain.Common;
using BuscaAi.Domain.Enums;

namespace BuscaAi.Domain.Entities;

public class User : BaseEntity
{
    public string Name { get; private set; } = null!;
    public string Email { get; private set; } = null!;
    public string? Phone { get; private set; }
    public string? PasswordHash { get; private set; }
    public UserRole Role { get; private set; }

    private User() { }

    public User(string name, string email, string passwordHash, string? phone = null, UserRole role = UserRole.Customer)
    {
        Name = name;
        Email = email;
        PasswordHash = passwordHash;
        Phone = phone;
        Role = role;
    }

    // Conta criada via login social (Google/Microsoft/Apple): sem senha local.
    public static User CreateExternal(string name, string email, string? phone = null, UserRole role = UserRole.Customer)
        => new() { Name = name, Email = email, Phone = phone, Role = role };
}
