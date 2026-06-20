using Auth.Grpc;

namespace Submission.Domain.Entities;

public partial class Author
{
    public static Author Create(string firstName, string lastName, string email, Honorific? honorific, string affiliation)
    {
        return new Author
        {
            Email = EmailAddress.Create(email),
            FirstName = firstName,
            LastName = lastName,
            Honorific = honorific?.ToString(),
            Affiliation = affiliation
        };

        //TODO: Emit Create Author Event
    }

    public static Author Create(PersonInfo personInfo, IArticleAction articleAction)
    {
        return new Author
        {
            Email = EmailAddress.Create(personInfo.Email),
            FirstName = personInfo.FirstName,
            LastName = personInfo.LastName,
            Affiliation = personInfo.ProfessionalProfile.Affiliation,
        };

        //TODO: Emit Create Author Event
    }
}
