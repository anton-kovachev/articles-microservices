namespace Auth.API.Features.Users.SendPasswordChangeLink;

public class SendPasswordChangeLinkCommandValidator : Validator<SendPasswordChangeLinkCommand>
{
    public SendPasswordChangeLinkCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
    }
}
