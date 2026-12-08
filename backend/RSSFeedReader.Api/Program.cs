using RSSFeedReader.Api.Subscriptions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<SubscriptionStore>();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy
            .WithOrigins("http://localhost:5213", "https://localhost:7025")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseHttpsRedirection();
app.UseCors();

app.MapGet("/api/subscriptions", (SubscriptionStore store) =>
    Results.Ok(store.GetAll()));

app.MapPost(
    "/api/subscriptions",
    (AddSubscriptionRequest? request, SubscriptionStore store) =>
{
    if (request?.Url is not { } url || !store.TryAdd(url))
    {
        return Results.BadRequest();
    }

    return Results.Ok(new AddSubscriptionResponse(url));
});

app.Run();

public sealed record AddSubscriptionRequest(string? Url);

public sealed record AddSubscriptionResponse(string Url);

public partial class Program { }
