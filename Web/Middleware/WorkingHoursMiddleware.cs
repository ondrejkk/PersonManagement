namespace Web.Middleware
{
    public class WorkingHoursMiddleware
    {
        private readonly RequestDelegate _next;

        public WorkingHoursMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var currentTime = DateTime.Now.TimeOfDay;

            var closingStart = new TimeSpan(2, 0, 0);
            var closingEnd = new TimeSpan(3, 0, 0);

            if (currentTime >= closingStart && currentTime < closingEnd)
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                context.Response.ContentType = "text/html; charset=utf-8";

                await context.Response.WriteAsync(
                    "<h1>Aplikace je momentálně uzavřena.</h1>" +
                    "<p>Údržba probíhá každý den od 02:00 do 03:00.</p>"
                );

                return;
            }

            await _next(context);
        }
    }
}
