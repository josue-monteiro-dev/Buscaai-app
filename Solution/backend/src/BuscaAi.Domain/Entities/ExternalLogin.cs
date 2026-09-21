using BuscaAi.Domain.Common;
using BuscaAi.Domain.Enums;

namespace BuscaAi.Domain.Entities;

public class ExternalLogin : BaseEntity
{
    public Guid UserId { get; private set; }
    public ExternalLoginProvider Provider { get; private set; }
    public string ProviderUserId { get; private set; } = null!;

    private ExternalLogin() { }

    public ExternalLogin(Guid userId, ExternalLoginProvider provider, string providerUserId)
    {
        UserId = userId;
        Provider = provider;
        ProviderUserId = providerUserId;
    }
}
