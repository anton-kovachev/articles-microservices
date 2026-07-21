using Auth.API;
using Auth.API.Features.Persons;
using Auth.Application;
using Auth.Persistence;
using Auth.Persistence.Data.Test;
using Blocks.FastEndpoints;
using Blocks.AspNetCore.Middlewares;
using Blocks.EntityFrameworkCore.Extensions;
using FastEndpoints.Swagger;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureApiOptions(builder.Configuration);
builder.Services
    .AddApiServices(builder.Configuration)
    .AddApplicationServices()
    .AddPersistenceServices(builder.Configuration);

var app = builder.Build();
app.Migrate<AuthDbContext>();

if (builder.Environment.IsDevelopment())
{
    app.SeedTestData();
}

app
    .UseSwagger()
    .UseSwaggerUI()
    .UseMiddleware<GlobalExceptionMiddleware>()
    .UseHttpsRedirection()
    .UseRouting()
    .UseAuthentication()
    .UseAuthorization()
    .UseCustomFastEndpoints()
    .UseSwaggerGen();

app.MapGrpcService<PersonGrpcService>();

if (builder.Environment.IsDevelopment())
{
    app.MapGrpcReflectionService().AllowAnonymous();
}

app.Run();
