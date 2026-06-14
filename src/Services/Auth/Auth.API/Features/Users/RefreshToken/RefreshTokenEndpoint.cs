using Auth.Application;
using Auth.Persistence.Repositories;
using Blocks.AspNetCore.Extensions;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace Auth.API.Features.Users.RefreshToken;

public partial class RefreshTokenEndpoint(UserManager<User> _userManager, UserRepository _userRepository, TokenFactory tokenFactory) : Endpoint<RefreshTokenCommand, RefreshTokenResponse>
{
    public override async Task HandleAsync(RefreshTokenCommand command, CancellationToken cancellationToken)
    {
        var user = Guard.NotFound(await _userRepository.GetByRefreshTokenAsync(command.RefreshToken, cancellationToken), 
                                        $"User with a valid refresh token of {command.RefreshToken} not found.");

        var userRoles = await _userManager.GetRolesAsync(user);
        var jwtToken = tokenFactory.GenerateJWTToken(user.Id.ToString(), user.Person.FullName, user.Email!, userRoles, new List<Claim>());
        var newRefreshToken = tokenFactory.GenerateRefreshToken(HttpContext.GetClientIpAddress());

        user.RevokeRefreshToken(command.RefreshToken);
        user.AddRefreshToken(newRefreshToken);

        await _userRepository.SaveChangesAsync(cancellationToken);

        await Send.OkAsync(new RefreshTokenResponse(user.Email!, jwtToken, newRefreshToken.Token));
    }
}
