using D28.Dominio.Comum;
using D28.Dominio.Enumeradores;
using D28.Dominio.ObjetosDeValor;

namespace D28.Dominio.Entidades;

public sealed class PerfilAcesso : RaizAgregado
{
    private readonly List<PermissaoPerfil> _permissoes = [];

    public string Nome { get; private set; }
    public PerfilAdministrativo Codigo { get; private set; }
    public string Descricao { get; private set; }
    public IReadOnlyCollection<PermissaoPerfil> Permissoes => _permissoes.AsReadOnly();

    private PerfilAcesso()
    {
        Nome = string.Empty;
        Descricao = string.Empty;
    }

    public PerfilAcesso(string nome, PerfilAdministrativo codigo, string descricao, IEnumerable<string>? permissoes = null)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ExcecaoValidacaoDominio("Nome do perfil de acesso é obrigatório.");

        Nome = nome.Trim();
        Codigo = codigo;
        Descricao = descricao?.Trim() ?? string.Empty;

        if (permissoes is not null)
        {
            foreach (var chave in permissoes.Distinct(StringComparer.OrdinalIgnoreCase))
                AdicionarPermissao(chave);
        }
    }

    public void AdicionarPermissao(string chavePermissao)
    {
        if (string.IsNullOrWhiteSpace(chavePermissao))
            throw new ExcecaoValidacaoDominio("Chave de permissão inválida.");

        var normalizada = chavePermissao.Trim().ToLowerInvariant();
        if (_permissoes.Any(p => p.ChavePermissao == normalizada))
            return;

        _permissoes.Add(new PermissaoPerfil(Id, normalizada));
        MarcarComoAtualizado();
    }

    public bool PossuiPermissao(string chavePermissao) =>
        _permissoes.Any(p => p.ChavePermissao.Equals(chavePermissao, StringComparison.OrdinalIgnoreCase));
}

public sealed class PermissaoPerfil : EntidadeBase
{
    public Guid PerfilAcessoId { get; private set; }
    public string ChavePermissao { get; private set; }

    private PermissaoPerfil() => ChavePermissao = string.Empty;

    public PermissaoPerfil(Guid perfilAcessoId, string chavePermissao)
    {
        PerfilAcessoId = perfilAcessoId;
        ChavePermissao = chavePermissao.Trim().ToLowerInvariant();
    }
}

public sealed class UsuarioAdministrativo : RaizAgregado
{
    public string NomeCompleto { get; private set; }
    public string Email { get; private set; }
    public string SenhaHash { get; private set; }
    public Guid PerfilAcessoId { get; private set; }
    public PerfilAdministrativo Perfil { get; private set; }
    public bool Ativo { get; private set; }
    public DateTime? UltimoAcessoEmUtc { get; private set; }

    private UsuarioAdministrativo()
    {
        NomeCompleto = string.Empty;
        Email = string.Empty;
        SenhaHash = string.Empty;
    }

    public UsuarioAdministrativo(
        string nomeCompleto,
        string email,
        string senhaHash,
        Guid perfilAcessoId,
        PerfilAdministrativo perfil)
    {
        if (string.IsNullOrWhiteSpace(nomeCompleto))
            throw new ExcecaoValidacaoDominio("Nome completo do usuário administrativo é obrigatório.");
        if (string.IsNullOrWhiteSpace(senhaHash))
            throw new ExcecaoValidacaoDominio("Senha hash obrigatória.");
        if (perfilAcessoId == Guid.Empty)
            throw new ExcecaoValidacaoDominio("Perfil de acesso inválido.");

        NomeCompleto = nomeCompleto.Trim();
        Email = new Email(email).Endereco;
        SenhaHash = senhaHash;
        PerfilAcessoId = perfilAcessoId;
        Perfil = perfil;
        Ativo = true;
    }

    public void RegistrarAcesso()
    {
        UltimoAcessoEmUtc = DateTime.UtcNow;
        MarcarComoAtualizado();
    }

    public void AtualizarSenhaHash(string novaSenhaHash)
    {
        if (string.IsNullOrWhiteSpace(novaSenhaHash))
            throw new ExcecaoValidacaoDominio("Senha hash obrigatória.");

        SenhaHash = novaSenhaHash;
        Ativo = true;
        MarcarComoAtualizado();
    }

    public void AlterarPerfil(Guid perfilAcessoId, PerfilAdministrativo novoPerfil)
    {
        if (perfilAcessoId == Guid.Empty)
            throw new ExcecaoValidacaoDominio("Perfil de acesso inválido.");

        PerfilAcessoId = perfilAcessoId;
        Perfil = novoPerfil;
        MarcarComoAtualizado();
    }

    public void Ativar()
    {
        Ativo = true;
        MarcarComoAtualizado();
    }

    public void Desativar()
    {
        Ativo = false;
        MarcarComoAtualizado();
    }
}
