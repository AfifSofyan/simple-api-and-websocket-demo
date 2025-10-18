using System.ComponentModel.DataAnnotations;

public record TodoCreateDto
{
    [Required]
    [MinLength(1)]
    public string? Title { get; init; }
}

public record TodoUpdateDto
{
    [Required]
    [MinLength(1)]
    public string? Title { get; init; }

    public bool IsComplete { get; init; }
}
