namespace ETMS.Application.Dtos;

/// <summary>
/// Represents a simple lookup item (Id–Name pair).
/// </summary>
public sealed record LookupDto(
    int Id,
    string Name
);
