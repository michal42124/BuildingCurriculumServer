using BCBL;

namespace BuildingCurriculum
{
    public class StartupMiddleware
    {
        
        private readonly RequestDelegate _next;


        public StartupMiddleware(RequestDelegate next)
        {
            //_taskSchedulingService = taskSchedulingService;
            _next = next;
           
        }

        public async Task InvokeAsync(HttpContext context,TaskSchedulingService _taskSchedulingService)
        {
            // _taskSchedulingService.startRun();
            await  _next(context);
        }

       
    }
    public static class RequestLoggingMiddlewareExtensions
    {
        public static IApplicationBuilder UseRequestLoggingMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<StartupMiddleware>();
        }
    }
}
