using System.Security.Claims;
using Kros.KORM.Extensions.Asp;
using Mapster;
using Microsoft.Extensions.Options;
using SampleContacts.Authorization;
using SampleContacts.Models;
using SampleContacts.Services;
using SampleContacts.ViewModels;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services
    .AddOpenApi()
    .AddCors(o => o.AddPolicy("MyPolicy", policyBuilder =>
    {
        policyBuilder
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
    }))
    .AddKorm(builder.Configuration).InitDatabaseForIdGenerators();

builder.Services
    .AddRepositories()
    .AddJwtAuthorization(builder.Configuration)
    .AddDirectoryBrowser()
    .AddResponseCompression()
    .AddServices()
    .AddSingleton<IHttpContextAccessor, HttpContextAccessor>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app
    .UseHttpsRedirection()
    .UseCors("MyPolicy")
    .UseResponseCompression()
    .UseAuthentication()
    .UseAuthorization();

app.MapGet("/test", () => Results.Ok(DateTime.Now));

var peopleApi = app
    .MapGroup("/people")
    .RequireAuthorization("User")
    .WithTags("People");

peopleApi.MapGet("/", (IPeopleRepository peopleRepository, IActiveUser activeUser) =>
        peopleRepository.GetAll(activeUser.GetUserId()))
    .Produces(200)
    .Produces(401);

peopleApi.MapGet("/{id:int}", (int id, IPeopleRepository peopleRepository, IActiveUser activeUser) =>
    {
        var person = peopleRepository.Get(id);

        if (person == null)
        {
            return Results.NotFound();
        }

        if (person.OwnerId != activeUser.GetUserId())
        {
            return Results.Forbid();
        }

        return Results.Ok(person);
    })
    .Produces(200)
    .Produces(401)
    .Produces(404);

peopleApi.MapPost("/", (PersonViewModel person, IPeopleRepository peopleRepository, IActiveUser activeUser) =>
    {
        var model = person.Adapt<Person>();
        model.OwnerId = activeUser.GetUserId();

        peopleRepository.Add(model);

        return Results.Created("GetById", new { id = model.Id });
    })
    .Produces(201);

peopleApi.MapPut("/{id:int}",
        (int id, PersonViewModel person, IPeopleRepository peopleRepository, IActiveUser activeUser) =>
        {
            var model = peopleRepository.Get(id);

            if (model == null)
            {
                return Results.NotFound();
            }

            if (model.OwnerId != activeUser.GetUserId())
            {
                return Results.Forbid();
            }

            person.Adapt(model);
            peopleRepository.Edit(model);

            return Results.Ok();
        })
    .Produces(200)
    .Produces(403)
    .Produces(404);

peopleApi.MapDelete("/{id}", (int id, IPeopleRepository peopleRepository) =>
    {
        if (!peopleRepository.Exist(id))
        {
            return Results.NotFound();
        }

        peopleRepository.Delete(id);

        return Results.Ok();
    })
    .RequireAuthorization("Admin")
    .Produces(200)
    .Produces(401)
    .Produces(403)
    .Produces(404);

var tokenApi = app
    .MapGroup("/token")
    .AllowAnonymous()
    .WithTags("Token");

tokenApi.MapPost("/",
        (UserViewModel user, IOptions<AuthenticationOption> optionsAccessor, IUserRepository userRepository) =>
        {
            var authParams = optionsAccessor.Value;

            var model = userRepository.GetByEmail(user.Email);

            if (model == null)
            {
                return Results.Text("Invalid user name.", statusCode: 401);
            }

            var password = new PasswordHasher(authParams.Salt).EncryptPassword(user.Password);

            if (model.PasswordHash != password)
            {
                return Results.Text("Invalid password.", statusCode: 401);
            }

            JwtTokenBuilder tokenBuilder = new JwtTokenBuilder()
                .AddSecurityKey(JwtToken.GetSecret(authParams.Key))
                .AddSubject(authParams.Subject)
                .AddIssuer(authParams.Issuer)
                .AddAudience(authParams.Audience)
                .AddClaim(ClaimTypes.Sid, model.Id.ToString())
                .AddExpiry(authParams.ExpirationTime);

            if (model.IsAdmin)
            {
                tokenBuilder.AddClaim(authParams.AdminClaimName, model.Id.ToString());
            }

            return Results.Ok(tokenBuilder.Build().Value);
        })
    .Produces(200)
    .Produces(401);

app.Run();