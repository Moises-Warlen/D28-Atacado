using D28.Dominio.Contratos;

namespace D28.Infraestrutura.Persistencia;

public sealed class UnidadeDeTrabalho(D28DbContext contexto) : IUnidadeDeTrabalho
{
    public Task<int> SalvarAlteracoesAsync(CancellationToken cancellationToken = default)
    {
        return contexto.SaveChangesAsync(cancellationToken);
    }

    public async Task ExecutarEmTransacaoAsync(Func<CancellationToken, Task> operacao, CancellationToken cancellationToken = default)
    {
        if (contexto.Database.CurrentTransaction is not null)
        {
            await operacao(cancellationToken);
            return;
        }

        await using var transacao = await contexto.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            await operacao(cancellationToken);
            await transacao.CommitAsync(cancellationToken);
        }
        catch
        {
            await transacao.RollbackAsync(cancellationToken);
            throw;
        }
    }
}
