namespace CTMEDTECH.api.Common;

/// <summary>
/// Standard envelope returned by all HTTP API endpoints.
/// </summary>
public sealed record ApiResponse<T>(
    bool Success,
    string Message,
    T? Data,
    IReadOnlyList<string>? Errors = null);

public static class ApiResponse
{
    public static ApiResponse<T> Ok<T>(T data, string message = "Thành công.") =>
        new(true, message, data);

    public static ApiResponse<object?> Fail(string message, IReadOnlyList<string>? errors = null) =>
        new(false, message, null, errors);
}
