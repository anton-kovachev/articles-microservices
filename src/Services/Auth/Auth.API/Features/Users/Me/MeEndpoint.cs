using Auth.Persistence.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

namespace Auth.API.Features.Users.Me;

[Authorize]
[HttpGet("users/me")]
public class MeEndpoint(PersonRepository _personRepository, UserManager<User> _userManager) : EndpointWithoutRequest<MeResponse>
{
    public override async Task HandleAsync(CancellationToken cancellationToken)
    {
        var user = Guard.NotFound(await _userManager.GetUserAsync(User));
        var person = Guard.NotFound(await _personRepository.GetByIdAsync(user.PersonId, cancellationToken));
        var userRoles = await _userManager.GetRolesAsync(user);

        await Send.OkAsync(new MeResponse(user.Id, person.FirstName, person.LastName, user.UserName!, user.Email!, userRoles));
    }
}
