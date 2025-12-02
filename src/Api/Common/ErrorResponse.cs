namespace DeveloperStore.Api.Common;

public class ErrorResponse
{
    public string Type { get; init; } = string.Empty;
    public string Error { get; init; } = string.Empty;
    public string Detail { get; init; } = string.Empty;

    public ErrorResponse()
    {
    }

    public ErrorResponse(string type, string error, string detail)
    {
        Type = type;
        Error = error;
        Detail = detail;
    }
}


