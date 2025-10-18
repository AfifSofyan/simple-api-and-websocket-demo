using Microsoft.OpenApi.Models;
using System.Collections.Concurrent;
using System.ComponentModel.DataAnnotations;

var builder = WebApplication.CreateBuilder(args);

// Add Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Todo API", Version = "v1" })
);

// In-memory thread-safe store
var store = new ConcurrentDictionary<Guid, Todo>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
app.UseSwagger();
app.UseSwaggerUI();

// Health
app.MapGet("/health", () => Results.Ok(new { status = "healthy", time = DateTimeOffset.UtcNow }));

// Get all
app.MapGet("/api/todos", () =>
{
    return Results.Ok(store.Values.OrderByDescending(t => t.CreatedAt));
});

// Get by id
app.MapGet("/api/todos/{id:guid}", (Guid id) =>
{
    if (store.TryGetValue(id, out var todo)) return Results.Ok(todo);
    return Results.NotFound();
});

// Create
app.MapPost("/api/todos", (TodoCreateDto dto) =>
{
    var validation = Validate(dto);
    if (validation is not null) return Results.ValidationProblem(validation);

    var todo = new Todo
    {
        Id = Guid.NewGuid(),
        Title = dto.Title!,
        IsComplete = false,
        CreatedAt = DateTimeOffset.UtcNow
    };

    store[todo.Id] = todo;
    return Results.Created($"/api/todos/{todo.Id}", todo);
});

// Update
app.MapPut("/api/todos/{id:guid}", (Guid id, TodoUpdateDto dto) =>
{
    var validation = Validate(dto);
    if (validation is not null) return Results.ValidationProblem(validation);

    if (!store.TryGetValue(id, out var existing)) return Results.NotFound();

    var updated = existing with
    {
        Title = dto.Title!,
        IsComplete = dto.IsComplete
    };

    store[id] = updated;
    return Results.Ok(updated);
});

// Delete
app.MapDelete("/api/todos/{id:guid}", (Guid id) =>
{
    if (store.TryRemove(id, out _)) return Results.NoContent();
    return Results.NotFound();
});

app.Lifetime.ApplicationStopping.Register(() => Console.WriteLine("Shutting down..."));

app.Run();

static IDictionary<string, string[]>? Validate(object dto)
{
    var ctx = new ValidationContext(dto);
    var results = new List<ValidationResult>();
    if (!Validator.TryValidateObject(dto, ctx, results, true))
    {
        var dict = results
            .GroupBy(r => r.MemberNames.FirstOrDefault() ?? "")
            .ToDictionary(g => g.Key, g => g.Select(r => r.ErrorMessage ?? "").ToArray());
        return dict;
    }
    return null;
}
