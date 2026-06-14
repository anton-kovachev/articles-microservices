namespace Auth.API.Features.Users.SendPasswordChangeLink;

public record SendPasswordChangeLinkCommand(string Email);
public record SendPasswordChangeLinkResponse(string Email, string Code);
