
using Auth.Grpc;
using Blocks.EntityFrameworkCore;
using Grpc.Core;
using Mapster;
using Microsoft.EntityFrameworkCore;
using Submission.Persistence;
namespace Submission.Application.Features.CreateAndAssignAuthor;

public class CreateAndAssignAuthorCommandHandler(ArticleRepository _articleRepository, SubmissionDbContext _dbContext, IPersonService _personClient)
    : IRequestHandler<CreateAndAssignAuthorCommand, IdResponse>
{
    public async Task<IdResponse> Handle(CreateAndAssignAuthorCommand command, CancellationToken cancellationToken)
    {
        Article article = await _articleRepository.GetByIdOrThrowAsync(command.ArticleId);
        Author? author = null;

        if (command.PersonId is null)
        {
            author = await GetOrCreateAuthorByEmailAsync(command, cancellationToken);
        } 
        else
        {
            author = await GetOrCreateAuthorByPersonIdAsync(command, cancellationToken);
        }


        article.AssignAuthor(author, command.ContributionAreas, command.IsCorrespondingAuthor);
        await _articleRepository.SaveChangesAsync();

        return new IdResponse(article.Id);
    }

    private async Task<Author> GetOrCreateAuthorByEmailAsync(CreateAndAssignAuthorCommand command, CancellationToken ct)
    {
        var author = await _dbContext.Authors.SingleOrDefaultAsync(x => x.Email.Value == command.Email, ct);
        if (author is null)
        {
            var createPersonRequest = command.Adapt<CreatePersonRequest>();
            var response = await _personClient.GetOrCreatePersonAsync(createPersonRequest, new CallOptions(cancellationToken: ct));
            author = Author.Create(response.PersonInfo, command);
        }

        return author;
    }

    private async Task<Author> GetOrCreateAuthorByPersonIdAsync(CreateAndAssignAuthorCommand command, CancellationToken ct)
    {
        var author = await _dbContext.Authors.SingleOrDefaultAsync(x => x.Id == command.PersonId, ct);
        if (author is null)
        {
            var response = await _personClient.GetPersonByIdAsync(new() { Id = command.PersonId!.Value } , new CallOptions(cancellationToken: ct));
            author = Author.Create(response.PersonInfo, command);
        }

        return author;
    }
}
