using Auth.Domain.Users.Events;
using Auth.Persistence.Repositories;
using Blocks.AspNetCore.Extensions;
using EmailService.Contract;
using Microsoft.Extensions.Options;

namespace Auth.API.Features.Users.SendPasswordChangeLink;

public class SendPasswordChangeEmailOnResetPasswordTokenGeneratedHandler(
    IHttpContextAccessor _httpContextAccessor, 
    IEmailService _emailService, 
    IOptions<EmailOptions> _emailOptions,
    IServiceScopeFactory _serviceScopeFactory) : IEventHandler<ResetPasswordTokenGenerated>
{
    public async Task HandleAsync(ResetPasswordTokenGenerated eventModel, CancellationToken ct)
    {
        using var scope = _serviceScopeFactory.CreateScope();
        var personRepository = scope.ServiceProvider.GetRequiredService<PersonRepository>();

        var baseUrl = _httpContextAccessor.HttpContext?.Request.BaseUrl();
        Guard.ThrowIfNullOrWhiteSpace(baseUrl);

        var person = Guard.NotFound(await personRepository.GetByIdAsync(eventModel.user.PersonId, ct));

        await _emailService.SendEmailAsync(new EmailMessage
        (
            Subject: "Password Change Request",
            Content: new EmailContent(ContentType.Html, 
                $"You have requested to change your password. Please use the following link to reset your password: <a href=\"{GeneratePasswordResetLink(baseUrl!, eventModel.ResetPasswordToken)}\">Reset Password</a>"),
            From: new EmailAddress("Articles", _emailOptions.Value.EmailFromAddress),    
            To: new() { new EmailAddress(person.FullName, eventModel.user.Email!) }
        ), ct);
    }

    private string GeneratePasswordResetLink(string baseUrl, string resetPasswordToken)
    {
        //TODO: This should ideally be a frontend route, but since we don't have a frontend yet, we'll just point it to the API endpoint that would handle the password reset.
        return $"{baseUrl}/api/users/reset-password?token={resetPasswordToken}";
    }
}
