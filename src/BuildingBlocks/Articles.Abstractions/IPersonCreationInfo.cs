using Articles.Abstractions.Enums;

namespace Articles.Abstractions;

public interface IPersonCreationInfo
{
    string Email { get; }
    string FirstName { get; }
    string LastName { get; }
    Gender Gender { get; }
    string? PictureUrl { get; }
    Honorific? Honorific { get; }
    string? Position { get; }
    string? CompanyName { get; }
    string? Affiliation { get; }
}
