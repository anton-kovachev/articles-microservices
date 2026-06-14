
using Microsoft.AspNetCore.Identity;
using Blocks.Exceptions;

namespace Auth.API.Features.Users.SetPassword;

public partial class SetPasswordEndpoint(UserManager<User> _userManager) : Endpoint<SetPasswordCommand, SetPasswordResponse>
{
    public override async Task HandleAsync(SetPasswordCommand command, CancellationToken cancellationToken)
    {
        var user = Guard.NotFound(await _userManager.FindByEmailAsync(command.Email));

        IdentityResult result; 
        if (!await _userManager.HasPasswordAsync(user))
            result = await _userManager.AddPasswordAsync(user, command.NewPassword);
        else 
            result = await _userManager.ResetPasswordAsync(user, command.TwoFactorToken, command.NewPassword);

        if (result.Succeeded is not true)
            throw new BadRequestException(string.Join(", ", result.Errors.Select(err => $"{err.Code}: {err.Description}")));

        await Send.OkAsync(new SetPasswordResponse(user.Email!, command.NewPassword));
    }
}
