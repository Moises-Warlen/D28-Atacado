using D28.Dominio.Entidades;
using D28.Dominio.Enumeradores;

namespace D28.Aplicacao.Contratos;

public interface IServicoHashSenha
{
    string GerarHash(string senhaPlana);
    bool Verificar(string senhaPlana, string hashArmazenado);
}

public sealed record ResultadoTokenJwt(
    string Token,
    DateTime ExpiraEmUtc);

public interface IServicoTokenJwt
{
    ResultadoTokenJwt GerarTokenCliente(Cliente cliente);
    ResultadoTokenJwt GerarTokenAdmin(UsuarioAdministrativo usuario, IEnumerable<string> permissoes);
}

public interface IContextoUsuarioAtual
{
    bool EstaAutenticado { get; }
    Guid? UsuarioId { get; }
    string? Email { get; }
    string? TipoUsuario { get; }
    bool EhClienteAprovado { get; }
    bool EhAdministrador => TipoUsuario == "Admin";
    PerfilAdministrativo? PerfilAdmin { get; }
    string? EnderecoIp { get; }
    string? CorrelacaoId { get; }
}
