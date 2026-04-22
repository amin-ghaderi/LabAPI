//
using LabAPI.Data;
using LabAPI.Models;
using LabAPI.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=app.db"));
builder.Services.AddScoped<IMessageService, ConsoleMessenger>();
builder.Services.AddScoped<IGameService, GameService>();
var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    db.Database.EnsureCreated();

    if (!db.Games.Any())
    {
        db.Games.Add(new Game
        {
            TargetNumber = new Random().Next(1, 101),
            GuessCount = 0
        });

        db.SaveChanges();
    }
}

app.MapGet("/guess", (int number, IGameService gameService) =>
{
    return gameService.Guess(number);
});

app.MapPost("/reset", (IGameService gameService) =>
{
    return gameService.Reset();
});

app.MapPost("/remove", (IMessageService service, string message) =>
{
    service.SendMessage(message);
    return Results.Ok("Message sent");
});

app.MapGet("/game", (IGameService gameService) =>
{
    return gameService.GetGame();
});

app.Run();






/*using API.Data;
using API.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=appdatabase.db"));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/", () => "Hello World!");

app.MapGet("/posts", (AppDbContext db) =>
    Results.Ok(db.Posts.ToList()));

app.MapPost("/posts", (Post post, AppDbContext db) =>
{
    db.Posts.Add(post);
    db.SaveChanges();
    return Results.Created($"/posts/{post.Id}", post);
});

app.MapDelete("/posts/{id}", (int id, AppDbContext db) =>
{
    var post = db.Posts.Find(id);
    if (post is null)
        return Results.NotFound();

    db.Posts.Remove(post);
    db.SaveChanges();
    return Results.Ok();
});

app.Run();
*/