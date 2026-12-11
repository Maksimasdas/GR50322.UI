using Serilog;

namespace GR50322.UI.Middleware
{
    public class FileLogger
    {
        private readonly RequestDelegate _next;

        public FileLogger(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext httpContext)
        {
            // Пропускаем запрос дальше по конвейеру
            await _next(httpContext);

            // После того как запрос обработан, смотрим на код ответа
            var code = httpContext.Response.StatusCode;
            var temp = code / 100; // Получаем первую цифру (2, 3, 4, 5)

            // Если код не 2XX (то есть не 200 OK)
            if (temp != 2)
            {
                Log.Information($"---> request {httpContext.Request.Path} returns {code}");
            }
        }
    }
}