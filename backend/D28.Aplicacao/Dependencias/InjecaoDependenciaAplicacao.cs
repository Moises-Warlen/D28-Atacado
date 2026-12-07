using D28.Aplicacao.CasosDeUso;
using D28.Aplicacao.CasosDeUso.Catalogo;
using D28.Aplicacao.CasosDeUso.Clientes;
using D28.Aplicacao.CasosDeUso.Sistema;
using Microsoft.Extensions.DependencyInjection;

namespace D28.Aplicacao.Dependencias;

public static class InjecaoDependenciaAplicacao
{
    public static IServiceCollection AdicionarAplicacao(this IServiceCollection servicos)
    {
        servicos.AddScoped<ObterRegrasComerciaisCasoDeUso>();
        servicos.AddScoped<VerificarSaudeSistemaCasoDeUso>();
        servicos.AddScoped<CriarPedido>();
        servicos.AddScoped<ServicoClientesAutenticacao>();
        servicos.AddScoped<ServicoCatalogoPublico>();

        return servicos;
    }
}
