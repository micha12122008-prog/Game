using System.Text;
namespace Games.WebApi.MiddleWares;

public class ResponseCopyrightMiddleware
{
    private readonly RequestDelegate _next;

    public ResponseCopyrightMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var originalBody = context.Response.Body;

        using var memoryStream = new MemoryStream();
        context.Response.Body = memoryStream;

        await _next(context);

        memoryStream.Seek(0, SeekOrigin.Begin);
        var responseText = await new StreamReader(memoryStream).ReadToEndAsync();

        var signature = "\n\nCopyright by Міша";

        var modifiedResponse = responseText + signature;
        var bytes = Encoding.UTF8.GetBytes(modifiedResponse);

        context.Response.Body = originalBody;
        context.Response.ContentLength = bytes.Length;

        await context.Response.Body.WriteAsync(bytes);
    }
}