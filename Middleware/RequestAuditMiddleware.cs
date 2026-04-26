using CampusRouteLab.Services;

namespace CampusRouteLab.Middleware;

public class RequestAuditMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IAppInfoService _appInfo;

    public RequestAuditMiddleware(RequestDelegate next, IAppInfoService appInfo)
    {
        _next = next;
        _appInfo = appInfo;
    }

    public async Task InvokeAsync(
        HttpContext context,
        IRequestContextService requestContext,
        ITransientMarkerService transientMarker)
    {
        var startTime = DateTime.Now;
        Console.WriteLine($"[AUDIT] START {context.Request.Method} {context.Request.Path}");

        // Сохраняем старый Response.Body
        var originalBodyStream = context.Response.Body;
        using var memoryStream = new MemoryStream();
        context.Response.Body = memoryStream;

        try
        {
            await _next(context);

            // Добавляем заголовки ДО того, как отправить ответ
            context.Response.Headers["X-App-Instance"] = _appInfo.AppInstanceId.ToString();
            context.Response.Headers["X-Request-Id"] = requestContext.RequestId.ToString();
            context.Response.Headers["X-Transient-Id"] = transientMarker.MarkerId.ToString();

            // Копируем ответ в исходный поток
            memoryStream.Seek(0, SeekOrigin.Begin);
            await memoryStream.CopyToAsync(originalBodyStream);
        }
        finally
        {
            context.Response.Body = originalBodyStream;
        }

        var duration = (DateTime.Now - startTime).TotalMilliseconds;
        Console.WriteLine($"[AUDIT] END {context.Request.Method} {context.Request.Path} - {duration:F2}ms");
    }
}