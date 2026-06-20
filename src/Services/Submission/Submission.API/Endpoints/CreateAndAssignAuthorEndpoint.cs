using MediatR;
using Articles.Security;
using Submission.Application.Features.CreateAndAssignAuthor;
using Microsoft.AspNetCore.Mvc;

namespace Submission.API.Endpoints;

public static class CreateAndAssignAuthorEndpoint
{
    public static void Map(this IEndpointRouteBuilder app)
    {
        app.MapPost("articles/{articleId:int}/authors", async (int articleId, [FromBody] CreateAndAssignAuthorCommand command, ISender sender) =>
        {
            var response = await sender.Send(command with { ArticleId = articleId });
            return Results.Ok(response);
        })
        .RequireRoleAuthorization(Role.USERADMIN)
        .WithName("CreateAndAssignAuthor")
        .WithTags("Articles")
        .Produces(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status401Unauthorized)
        .ProducesProblem(StatusCodes.Status403Forbidden)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesValidationProblem(StatusCodes.Status400BadRequest);
    }
}
