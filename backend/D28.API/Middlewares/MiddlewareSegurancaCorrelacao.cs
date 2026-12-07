namespace D28.API.Middlewares;

public sealed class MiddlewareSegurancaCorrelacao(RequestDelegate proximo)
{
    private const string CabecalhoCorrelacao = "X-Correlacao-Id";

    public async Task InvokeAsync(HttpContext contexto)
    {
        var correlacao = contexto.Request.Headers[CabecalhoCorrelacao].FirstOrDefault();
        if (string.IsNullOrWhiteSpace(correlacao))
            correlacao = Guid.NewGuid().ToString("N");

        contexto.TraceIdentifier = correlacao;
        contexto.Response.OnStarting(() =>
        {
            contexto.Response.Headers[CabecalhoCorrelacao] = correlacao;
            contexto.Response.Headers["X-Content-Type-Options"] = "nosniff";
            contexto.Response.Headers["X-Frame-Options"] = "DENY";
            contexto.Response.Headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
            contexto.Response.Headers["Permissions-Policy"] = "camera=(), microphone=(), geolocation=()";
            return Task.CompletedTask;
        });

        await proximo(contexto);
    }
}
