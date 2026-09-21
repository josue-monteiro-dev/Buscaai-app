using System.Net;
using BuscaAi.Api.Authorization;
using FluentValidation;

namespace BuscaAi.Api.Middleware;

public class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (ValidationException ex)
        {
            await WriteProblemAsync(context, HttpStatusCode.BadRequest, "Erro de validação", ex.Errors.Select(e => e.ErrorMessage));
        }
        catch (KeyNotFoundException ex)
        {
            await WriteProblemAsync(context, HttpStatusCode.NotFound, "Recurso não encontrado", [ex.Message]);
        }
        catch (ForbiddenException ex)
        {
            await WriteProblemAsync(context, HttpStatusCode.Forbidden, "Acesso negado", [ex.Message]);
        }
        catch (UnauthorizedAccessException ex)
        {
            await WriteProblemAsync(context, HttpStatusCode.Unauthorized, "Não autorizado", [ex.Message]);
        }
        catch (InvalidOperationException ex)
        {
            await WriteProblemAsync(context, HttpStatusCode.BadRequest, "Operação inválida", [ex.Message]);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erro não tratado ao processar a requisição");
            await WriteProblemAsync(context, HttpStatusCode.InternalServerError, "Erro interno", ["Ocorreu um erro inesperado."]);
        }
    }

    private static async Task WriteProblemAsync(HttpContext context, HttpStatusCode statusCode, string title, IEnumerable<string> errors)
    {
        context.Response.ContentType = "application/problem+json";
        context.Response.StatusCode = (int)statusCode;

        var problemDetails = new
        {
            title,
            status = (int)statusCode,
            errors
        };

        await context.Response.WriteAsJsonAsync(problemDetails);
    }
}
