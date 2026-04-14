using API.Data;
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
