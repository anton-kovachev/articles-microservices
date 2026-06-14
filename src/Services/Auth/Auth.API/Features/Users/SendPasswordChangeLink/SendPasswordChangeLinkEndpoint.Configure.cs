namespace Auth.API.Features.Users.SendPasswordChangeLink;

public partial class SendPasswordChangeLinkEndpoint
{
    public override void Configure()
    {
        AllowAnonymous();
        Post("password/forgot");
        Description(x => x
            .WithTags("Password")
            .WithSummary("Sent reset password link to the user")
            .Produces<SendPasswordChangeLinkResponse>(StatusCodes.Status200OK)
            .ProducesValidationProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound));
    }
}
