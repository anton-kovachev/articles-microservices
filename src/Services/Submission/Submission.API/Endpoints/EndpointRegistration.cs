namespace Submission.API.Endpoints;

public static class EndpointRegistration
{
    public static IEndpointRouteBuilder MappAllEndpoints(this IEndpointRouteBuilder app)
    {
        var apiGroup = app.MapGroup("api");

        CreateArticleEndpoint.Map(apiGroup);
        AssignAuthorEndpoint.Map(apiGroup);
        CreateAndAssignAuthorEndpoint.Map(apiGroup);
        UploadManuscriptEndpoint.Map(apiGroup);

        return app;
    }
}
