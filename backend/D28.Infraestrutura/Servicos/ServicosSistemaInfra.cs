using D28.Aplicacao.Contratos;
using D28.Infraestrutura.Persistencia;

namespace D28.Infraestrutura.Servicos;

public sealed class ServicoDataHoraSistema : IServicoDataHora
{
    public DateTime AgoraUtc => DateTime.UtcNow;
}

public sealed class ServicoSaudeBancoPostgres(D28DbContext contexto) : IServicoSaudeBanco
{
    public async Task<bool> BancoAcessivelAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await contexto.Database.CanConnectAsync(cancellationToken);
        }
        catch
        {
            return false;
        }
    }
}
