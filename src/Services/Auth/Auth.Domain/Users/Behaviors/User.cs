using Blocks.Core.Extensions;

namespace Auth.Domain.Users;

public partial class User
{
    public static User Create(IUserCreationInfo userInfo)
    {
        if (userInfo.UserRoles.IsNullOrEmpty())
            throw new Exception();

        var user = new User
        {
            UserName = userInfo.Email,
            Email = userInfo.Email,
            NormalizedEmail = userInfo.Email.ToUpper(),
            PhoneNumber = userInfo.PhoneNumber,
            _userRoles = userInfo.UserRoles.Select(r => UserRole.Create(r)).ToList()
        };
    
        //TODO: Add User Created domain event
        return user;
    }

    public void AddRefreshToken(RefreshToken refreshToken)
    {
        _refreshTokens.Add(refreshToken);
    }

    public void RevokeRefreshToken(string refreshToken)
    {
        var token = _refreshTokens.FirstOrDefault(rt => rt.Token == refreshToken && rt.RevokedOn == null);

        if (token != null)
            token.RevokedOn = DateTime.UtcNow;
    }
}
