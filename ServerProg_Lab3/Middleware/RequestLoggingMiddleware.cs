using System.Text;
using Microsoft.AspNetCore.Diagnostics;

namespace ServerProg_Lab3.Middleware;

public sealed class RequestLoggingMiddleware
{
    private static readonly object _fileLock = new();

    private readonly RequestDelegate _next;
    private readonly string _logFilePath;

    public RequestLoggingMiddleware(RequestDelegate next, IWebHostEnvironment env)
    {
        _next = next;
        _logFilePath = Path.Combine(env.ContentRootPath, "requests.log");
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Guard против двойного логирования при re-execute 404
        const string LoggedKey = "__request_logged__";
        if (context.Items.ContainsKey(LoggedKey))
        {
            await _next(context);
            return;
        }
        context.Items[LoggedKey] = true;

        await _next(context);

        string ip = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";

        // Чтобы получить "сырой" URL для исходного запроса при re-execute
        var reExec = context.Features.Get<IStatusCodeReExecuteFeature>();

        string path = reExec?.OriginalPath ?? context.Request.Path.ToString();
        string query = reExec?.OriginalQueryString ?? context.Request.QueryString.ToString();

        string rawUrl = string.IsNullOrEmpty(query) ? path : path + query;

        int statusCode = context.Response.StatusCode;

        AppendLog(DateTimeOffset.Now, ip, rawUrl, statusCode);
    }

    private void AppendLog(DateTimeOffset timestamp, string ip, string path, int statusCode)
    {
        string line = $"{timestamp:O}\t{ip}\t{path}\t{statusCode}";

        lock (_fileLock)
        {
            File.AppendAllText(_logFilePath, line + Environment.NewLine, Encoding.UTF8);
        }
    }
}