using System.Text.Json;
using D28.Dominio.Comum;
using Microsoft.AspNetCore.Mvc;

namespace D28.API.Middlewares;

public sealed class MiddlewareTratamentoExcecoes(
    RequestDelegate proximo,
    ILogger<MiddlewareTratamentoExcecoes> registrador,
    IHostEnvironment ambiente)
{
    private static readonly JsonSerializerOptions OpcoesJson = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public async Task InvokeAsync(HttpContext contexto)
    {
        try
        {
            await proximo(contexto);
        }
        catch (Exception excecao)
        {
            await TratarExcecaoAsync(contexto, excecao);
        }
    }

    private async Task TratarExcecaoAsync(HttpContext contexto, Exception excecao)
    {
        var (statusHttp, titulo, codigoErro, detalhe, errosValidacao) = excecao switch
        {
            ExcecaoValidacaoDominio validacao => (
                StatusCodes.Status400BadRequest,
                "Dados inválidos",
                validacao.CodigoErro,
                validacao.Message,
                validacao.Erros),
            ExcecaoRegraNegocio regra => (
                StatusCodes.Status422UnprocessableEntity,
                "Regra de negócio não atendida",
                regra.CodigoErro,
                regra.Message,
                null),
            ExcecaoNaoEncontrado naoEncontrado => (
                StatusCodes.Status404NotFound,
                "Recurso não encontrado",
                naoEncontrado.CodigoErro,
                naoEncontrado.Message,
                null),
            ExcecaoConflito conflito => (
                StatusCodes.Status409Conflict,
                "Conflito de recurso",
                conflito.CodigoErro,
                conflito.Message,
                null),
            ExcecaoNaoAutorizado naoAutorizado => (
                StatusCodes.Status401Unauthorized,
                "Não autenticado",
                naoAutorizado.CodigoErro,
                naoAutorizado.Message,
                null),
            ExcecaoProibido proibido => (
                StatusCodes.Status403Forbidden,
                "Acesso negado",
                proibido.CodigoErro,
                proibido.Message,
                null),
            ExcecaoDominio dominio => (
                StatusCodes.Status400BadRequest,
                "Erro de domínio",
                dominio.CodigoErro,
                dominio.Message,
                null),
            _ => (
                StatusCodes.Status500InternalServerError,
                "Erro interno no servidor",
                "ERRO_INTERNO",
                ambiente.IsDevelopment()
                    ? excecao.Message
                    : "Ocorreu um erro inesperado ao processar a solicitação.",
                null)
        };

        if (statusHttp >= 500)
        {
            registrador.LogError(excecao, "Erro não tratado na requisição {Metodo} {Caminho} [Correlacao={Correlacao}]",
                contexto.Request.Method, contexto.Request.Path, contexto.TraceIdentifier);
        }
        else
        {
            registrador.LogWarning("Erro de aplicação ({Status}) [{Codigo}]: {Mensagem}",
                statusHttp, codigoErro, detalhe);
        }

        var problema = new ProblemDetails
        {
            Status = statusHttp,
            Title = titulo,
            Detail = detalhe,
            Instance = contexto.Request.Path
        };

        problema.Extensions["codigoErro"] = codigoErro;
        problema.Extensions["correlacaoId"] = contexto.TraceIdentifier;

        if (errosValidacao is { Count: > 0 })
            problema.Extensions["erros"] = errosValidacao;

        contexto.Response.StatusCode = statusHttp;
        contexto.Response.ContentType = "application/problem+json; charset=utf-8";

        await contexto.Response.WriteAsync(JsonSerializer.Serialize(problema, OpcoesJson));
    }
}
