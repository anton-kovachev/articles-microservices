using Blocks.AspNetCore.Filters;
using Blocks.AspNetCore.Middlewares;
using Blocks.EntityFrameworkCore.Extensions;
using Submission.API;
using Submission.API.Endpoints;
using Submission.Application;
using Submission.Persistence;
using Submission.Persistence.Data.Test;

var builder = WebApplication.CreateBuilder(args);

#region Add Services

builder.Services.ConfigureApiOptions(builder.Configuration);
builder.Services
    .AddApiServices(builder.Configuration)
    .AddApplicationServices(builder.Configuration)
    .AddPersistenceServices(builder.Configuration);

#endregion

var app = builder.Build();

#region Use Services
app
    .UseSwagger()
    .UseSwaggerUI()
    .UseRouting()
    .UseMiddleware<GlobalExceptionMiddleware>()
    .UseAuthentication()
    .UseAuthorization();

app.MappAllEndpoints();
app.MapGroup("/api").AddEndpointFilter<AssignUserIdFilter>();
app.Migrate<SubmissionDbContext>();

if (app.Environment.IsDevelopment())
{
    //TODO: Seed test data
    app.Services.SeedTestData();
}
#endregion

app.Run();
