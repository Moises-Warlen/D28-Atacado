namespace D28.Aplicacao.Contratos;

public interface IServicoDataHora
{
    DateTime AgoraUtc { get; }
}

public interface IServicoSaudeBanco
{
    Task<bool> BancoAcessivelAsync(CancellationToken cancellationToken = default);
    Task<bool> PossuiAdminAtivoAsync(CancellationToken cancellationToken = default);
}
