namespace TiendaWeb.Api.Security
{
    public class ApiKeyAuthMiddleware
    {
        private readonly RequestDelegate _next;
        private const string APIKEYNAME = "X-API-KEY";

        public ApiKeyAuthMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, IConfiguration configuration)
        {
            // Bypass temporal: permitir endpoints públicos sin API key.
            // Nota: [AllowAnonymous] NO afecta middleware; esto se controla aquí.
            if (IsPublicEndpoint(context))
            {
                await _next(context);
                return;
            }

            // Try header first, then query string (case-insensitive)
            string? provided = null;

            if (context.Request.Headers.TryGetValue(APIKEYNAME, out var headerValues) && headerValues.Count > 0)
            {
                provided = headerValues.FirstOrDefault();
            }

            if (string.IsNullOrWhiteSpace(provided))
            {
                // also accept as query parameter
                if (context.Request.Query.TryGetValue(APIKEYNAME, out var queryValues) && queryValues.Count > 0)
                {
                    provided = queryValues.FirstOrDefault();
                }
            }

            if (string.IsNullOrWhiteSpace(provided))
            {
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("Missing X-API-KEY header");
                return;
            }

            // Read api key from configuration (support Security:ApiKey or ApiKey)
            var apiKey = configuration["Security:ApiKey"] ?? configuration["ApiKey"];

            if (string.IsNullOrWhiteSpace(apiKey) ||
                !string.Equals(apiKey, provided, StringComparison.OrdinalIgnoreCase))
            {
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("Invalid API Key");
                return;
            }

            await _next(context);
        }

        private static bool IsPublicEndpoint(HttpContext context)
        {
            var path = context.Request.Path.Value ?? string.Empty;
            var method = context.Request.Method;

            // Swagger UI and static root
            if (path.StartsWith("/swagger", StringComparison.OrdinalIgnoreCase)) return true;
            if (path == "/" || path == string.Empty) return true;

            // Login: permitir obtener JWT sin API key
            if (path.StartsWith("/api/auth/login", StringComparison.OrdinalIgnoreCase))
                return true;

            // Productos públicos: permitir GET lista y GET por id
            if (HttpMethods.IsGet(method) && path.StartsWith("/api/productos", StringComparison.OrdinalIgnoreCase))
                return true;

            return false;
        }
    }
}
