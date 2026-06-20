using Blocks.Core;
using Blocks.Domain.ValueObjects;
using Newtonsoft.Json;
using System.Text.RegularExpressions;

namespace Submission.Domain.ValueObjects;

public class EmailAddress : StringValueObject
{
    [JsonConstructor]
    private EmailAddress(string value) => Value = value;

    public static EmailAddress Create(string value)
    {
        Guard.ThrowIfNullOrWhiteSpace(value);

        if (!IsValidEmail(value))
            throw new ArgumentException("${value} is not a valid email address");

        return new EmailAddress(value);
    }

    private static bool IsValidEmail(string email)
    {
        const string emailRegex = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        return Regex.IsMatch(email, emailRegex, RegexOptions.IgnoreCase);
    }

    public override int GetHashCode() => Value.GetHashCode();

    public static implicit operator EmailAddress(string value)
        => Create(value);

    public static implicit operator string(EmailAddress @object) => @object.Value;
}
