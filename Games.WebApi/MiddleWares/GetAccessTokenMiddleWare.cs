namespace Games.WebApi.MiddleWares;

public class GetAccessTokenMiddleWare
{
    private readonly RequestDelegate _next;
    private const string ValidToken = "hello";

    public GetAccessTokenMiddleWare(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var hasValidToken =
            context.Request.Headers.TryGetValue("token", out var token)
            && token == ValidToken;

        if (!hasValidToken && !HttpMethods.IsGet(context.Request.Method))
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            await context.Response.WriteAsJsonAsync(new
            {
                Error = "Forbidden",
                Message = "Only GET requests are allowed without valid token"
            });
            return;
        }

        await _next(context);
    }
}