namespace AuthService.Services;

public sealed class SupabaseAuthException : Exception
{
    public int StatusCode { get; }
    public string ResponseBody { get; }

    public SupabaseAuthException(int statusCode, string responseBody)
        : base(responseBody)
    {
        StatusCode = statusCode;
        ResponseBody = responseBody;
    }
}