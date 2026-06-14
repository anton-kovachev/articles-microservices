using Blocks.Core.Constraints;

namespace Auth.API.Features.Users.SetPassword;

public class SetPasswordCommandValidator : Validator<SetPasswordCommand>
{
    public SetPasswordCommandValidator()
    {
        RuleFor(c => c.Email).NotEmpty().EmailAddress();
        RuleFor(c => c.NewPassword).NotEmpty().MinimumLength(4).MaximumLength(MaxLength.C16);
        RuleFor(c => c.ConfirmPassword).NotEmpty().Equal(c => c.NewPassword);
        RuleFor(c => c.TwoFactorToken).NotEmpty();
    }
}
