using System.Security.Claims;
using D28.Aplicacao.Contratos;
using D28.Dominio.Enumeradores;

namespace D28.API.Servicos;

public sealed class ContextoUsuarioAtualHttp(IHttpContextAccessor acessorHttp) : IContextoUsuarioAtual
{
    private ClaimsPrincipal? Principal => acessorHttp.HttpContext?.User;

    public bool EstaAutenticado => Principal?.Identity?.IsAuthenticated == true;

    public Guid? UsuarioId
    {
        get
        {
            var valor = Principal?.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? Principal?.FindFirstValue("sub");
            return Guid.TryParse(valor, out var id) ? id : null;
        }
    }

    public string? Email => Principal?.FindFirstValue(ClaimTypes.Email) ?? Principal?.FindFirstValue("email");

    public string? TipoUsuario => Principal?.FindFirstValue("tipo_usuario");

    public bool EhClienteAprovado =>
        EstaAutenticado &&
        TipoUsuario == "Cliente" &&
        string.Equals(Principal?.FindFirstValue("status_cliente"), StatusCliente.Aprovado.ToString(), StringComparison.OrdinalIgnoreCase);

    public PerfilAdministrativo? PerfilAdmin
    {
        get
        {
            var valor = Principal?.FindFirstValue("perfil_admin");
            return Enum.TryParse<PerfilAdministrativo>(valor, true, out var perfil) ? perfil : null;
        }
    }

    public string? EnderecoIp => acessorHttp.HttpContext?.Connection.RemoteIpAddress?.ToString();

    public string? CorrelacaoId => acessorHttp.HttpContext?.TraceIdentifier;
}
