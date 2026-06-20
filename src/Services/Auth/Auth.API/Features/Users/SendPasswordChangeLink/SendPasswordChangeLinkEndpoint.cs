using Microsoft.AspNetCore.Identity;
using Auth.Domain.Users.Events;

namespace Auth.API.Features.Users.SendPasswordChangeLink;

public partial class SendPasswordChangeLinkEndpoint(UserManager<User> _userManager, IWebHostEnvironment _env) : Endpoint<SendPasswordChangeLinkCommand, SendPasswordChangeLinkResponse>
{
    public override async Task HandleAsync(SendPasswordChangeLinkCommand command, CancellationToken cancellationToken)
    {
        var user = Guard.NotFound(await _userManager.FindByEmailAsync(command.Email));

        var resetToken = await _userManager.GeneratePasswordResetTokenAsync(user);
        var result = await _userManager.ResetPasswordAsync(user, resetToken, "Pass.1234!");

        await PublishAsync(new ResetPasswordTokenGenerated(user, resetToken));

        if (_env.IsDevelopment())
            await Send.OkAsync(new SendPasswordChangeLinkResponse(command.Email, resetToken), cancellationToken);
        else
            await Send.ResponseAsync(null!, StatusCodes.Status202Accepted,  cancellationToken);
    }
}
