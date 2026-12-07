using D28.Aplicacao.Configuracoes;
using D28.Aplicacao.Contratos;
using D28.Aplicacao.DTOs.Sistema;
using Microsoft.Extensions.Options;

namespace D28.Aplicacao.CasosDeUso.Sistema;

public sealed class ObterRegrasComerciaisCasoDeUso(IOptions<OpcoesComerciais> opcoes)
{
    public RegrasComerciaisDto Executar()
    {
        var cfg = opcoes.Value;
        return new RegrasComerciaisDto(
            NomeLoja: cfg.NomeLoja,
            Modalidade: cfg.Modalidade,
            PedidoMinimo: cfg.PedidoMinimo,
            Moeda: cfg.Moeda,
            FreteContaParaMinimo: false,
            ExigirAprovacaoClienteParaPrecos: cfg.ExigirAprovacaoClienteParaPrecos);
    }
}

public sealed class VerificarSaudeSistemaCasoDeUso(
    IServicoSaudeBanco saudeBanco,
    IServicoDataHora dataHora)
{
    public async Task<StatusSistemaDto> ExecutarAsync(string ambiente, CancellationToken cancellationToken = default)
    {
        var bancoOk = await saudeBanco.BancoAcessivelAsync(cancellationToken);

        return new StatusSistemaDto(
            Sistema: "D28 Atacado",
            Situacao: bancoOk ? "operacional" : "degradado",
            BancoDeDados: bancoOk ? "conectado" : "indisponivel",
            Ambiente: ambiente,
            VerificadoEmUtc: dataHora.AgoraUtc);
    }
}
