namespace Auth.API.Features.Users.RefreshToken;

public partial class RefreshTokenEndpoint
{
    public override void Configure()
    {
        AllowAnonymous();
        Post("tokens/refresh");

        Description(x => x
            .WithTags("tokens")
            .WithSummary("Generate new JWT token based on a valid Refresh Token")
            .Produces<RefreshTokenResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status404NotFound)
        );
    }
}
