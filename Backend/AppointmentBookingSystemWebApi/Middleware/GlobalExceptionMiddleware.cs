using AppointmentBookingSystemCore.Helper;

namespace AppointmentBookingSystemWeb.Middleware;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private readonly string _logFilePath;

    public GlobalExceptionMiddleware(RequestDelegate next, IServiceScopeFactory serviceScopeFactory)
    {
        _next = next;
        _serviceScopeFactory = serviceScopeFactory;
        _logFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs", "exceptions.txt");
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            ExceptionDTO exceptionDto = new ExceptionDTO
            {
                Path = context.Request.Path,
                Method = context.Request.Method,
                Message = ex.Message,
                StackTrace = ex.StackTrace
            };

            WriteExceptionToFile(exceptionDto);

            if (context.Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                context.Response.StatusCode = 500;
                context.Response.ContentType = "application/json";
                var errorResponse = new { success = false, message = "An error occurred while processing your request." };
                await context.Response.WriteAsJsonAsync(errorResponse);
                return;
            }
            context.Response.Redirect("/Login/Error");
        }
    }

    private void WriteExceptionToFile(ExceptionDTO dto)
    {
        try
        {
            var logDirectory = Path.GetDirectoryName(_logFilePath);
            if (!Directory.Exists(logDirectory))
            {
                Directory.CreateDirectory(logDirectory);
            }
            
            var date = DateTime.Now.ToString("yyyy-MM-dd");
            var dailyLogFilePath = Path.Combine(logDirectory, $"{date}_exception.txt");

            var log = $"[{dto.Time}] {dto.Method} {dto.Path}\nMessage: {dto.Message}\nStackTrace: {dto.StackTrace}\n\n";
            File.AppendAllText(dailyLogFilePath, log);
        }
        catch
        {
            // Silent catch — avoid logging failure causing another crash
        }
    }

}
