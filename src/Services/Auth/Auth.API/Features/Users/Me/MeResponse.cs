namespace Auth.API.Features.Users.Me;

public record MeResponse(int UserId, string FirstName, string LastName, string UserName, string Email, IEnumerable<string> AssignedRoles);
