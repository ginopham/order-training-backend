
public class ExceptionMiddleware
{
    public readonly RequestDelegate _next;

    public ExceptionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            context.Response.StatusCode = 500;
            context.Response.ContentType = "application/json";

            var reponse = new
            {
                success = false,
                error = ex.Message
            };
            await context.Response.WriteAsJsonAsync(reponse);
        }
    }
}