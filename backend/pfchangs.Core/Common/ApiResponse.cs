namespace PFChangs.Core.Common;

public record ApiResponse<T>
{
    public bool Success { get; init; }
    public T? Data { get; init; }
    public object? Meta { get; init; }
    public Dictionary<string, string[]>? Errors { get; init; }

    public static ApiResponse<T> Ok(T data) => new() { Success = true, Data = data };

    public static ApiResponse<T> Fail(Dictionary<string, string[]> errors) =>
        new() { Success = false, Errors = errors };

    /// <summary>Convenience overload — wraps a plain message under the "general" key.</summary>
    public static ApiResponse<T> Fail(string message) =>
        Fail(new Dictionary<string, string[]> { ["general"] = [message] });
}
