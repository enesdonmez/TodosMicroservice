using Microsoft.EntityFrameworkCore;
using TodosMicroservice.WebAPI.Context;
using TodosMicroservice.WebAPI.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseInMemoryDatabase("TodoDB");

});

var app = builder.Build();

app.MapGet("/todos/create", (string title, AppDbContext context) =>
{
    Todo todo = new()
    {
        Title = title,
        IsCompleted = false
    };

    context.Add(todo);
    context.SaveChanges();

    return Results.Created();

});

app.MapGet("/todos/getall", (AppDbContext context) =>
{
    var todos = context.Todos.ToList();
    return Results.Ok(todos);
});

app.Run();
