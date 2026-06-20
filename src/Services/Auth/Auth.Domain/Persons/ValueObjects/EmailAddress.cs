using Blocks.Core;
using Blocks.Domain.ValueObjects;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace Auth.Domain.Persons.ValueObjects;

public class EmailAddress : StringValueObject
{
    [JsonConstructor]
    private EmailAddress(string value)
    {
        Value = value;
        NormalizedEmail = value.ToUpperInvariant();
    }

    public string NormalizedEmail { get; internal set; }

    public static EmailAddress Create(string value)
    {
        Guard.ThrowIfNullOrWhiteSpace(value);
        Guard.ThrowIfFalse(IsValidEmail(value), "Invalid email format.");

        return new EmailAddress(value);
    }

    private static bool IsValidEmail(string email)
    {
        const string emailRegex = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        return Regex.IsMatch(email, emailRegex, RegexOptions.IgnoreCase);
    }

    public override int GetHashCode() => NormalizedEmail.GetHashCode();

    public static implicit operator EmailAddress(string value)
        => Create(value);

    public static implicit operator string(EmailAddress @object) => @object.Value;
}
