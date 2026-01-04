using Microsoft.EntityFrameworkCore;
using TodosMicroservice.Categories.WebAPI.Context;
using TodosMicroservice.Categories.WebAPI.Dtos;
using TodosMicroservice.Categories.WebAPI.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("CategoriesDatabase"));
});

var app = builder.Build();

app.MapGet("/categories/getall", async (ApplicationDbContext context, CancellationToken cancellationToken) =>
{
    var categories = await context.Categories.ToListAsync(cancellationToken);
    if (categories is null)
    {
        return Results.NotFound();
    }
    return Results.Ok(categories);
});

app.MapPost("/categories/create", async (ApplicationDbContext context, CreateCategoryDto request, CancellationToken cancellationToken) =>
{
    bool isExists = await context.Categories.AnyAsync(c => c.Name == request.Name, cancellationToken);
    if (isExists)
    {
        return Results.Conflict($"Category with name '{request.Name}' already exists.");
    }

    Category category = new()
    {
        Name = request.Name
    };

    await context.Categories.AddAsync(category, cancellationToken);
    await context.SaveChangesAsync(cancellationToken);
    return Results.Ok(category);
});

using (var scoped = app.Services.CreateScope())
{
    var srv = scoped.ServiceProvider;
    var context = srv.GetRequiredService<ApplicationDbContext>();
    context.Database.Migrate();
}

app.Run();
