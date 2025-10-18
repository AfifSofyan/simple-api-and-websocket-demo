using System.ComponentModel.DataAnnotations;

public record Todo
{
    public Guid Id { get; init; } = Guid.NewGuid();

    [Required]
    [MinLength(1)]
    public string Title { get; init; } = string.Empty;

    public bool IsComplete { get; init; } = false;

    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
}
