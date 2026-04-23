namespace Contracts;

public record OutputDTO(bool Ok, string? Code = null);

public record OutputDTO<T>(bool Ok, string? Code = null, T? Data = default);