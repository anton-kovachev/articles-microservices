using Auth.Domain.Users;
using Blocks.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Auth.Persistence.Repositories;

public class UserRepository(AuthDbContext dbContext) : RepositoryBase<AuthDbContext, User>(dbContext)
{
    public override DbSet<User> Entity => base.Entity;

    protected override IQueryable<User> Query => base.Query
        //.Include(x => x.RefreshTokens.Where(rt => rt.RevokedOn == null && rt.ExpiresOn > DateTime.UtcNow))
        .Include(x => x.UserRoles)
        .Include(x => x.Person);
    
    public async Task<User?> GetByRefreshTokenAsync(string refreshToken, CancellationToken cancellationToken = default)
        => await Query.Include(x => x.RefreshTokens).FirstOrDefaultAsync(x => x.RefreshTokens.Any(rt => rt.Token == refreshToken && rt.RevokedOn == null && rt.ExpiresOn > DateTime.UtcNow), cancellationToken);
}
