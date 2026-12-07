using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using D28.Aplicacao.Configuracoes;
using D28.Aplicacao.Contratos;
using D28.Dominio.Entidades;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace D28.Infraestrutura.Seguranca;

public sealed class ServicoTokenJwt(IOptions<OpcoesJwt> opcoes) : IServicoTokenJwt
{
    public ResultadoTokenJwt GerarTokenCliente(Cliente cliente)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, cliente.Id.ToString()),
            new(ClaimTypes.NameIdentifier, cliente.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, cliente.Email),
            new(ClaimTypes.Name, cliente.NomeCompleto),
            new("tipo_usuario", "Cliente"),
            new("status_cliente", cliente.Status.ToString()),
            new(ClaimTypes.Role, "Cliente")
        };

        return AssinarToken(claims);
    }

    public ResultadoTokenJwt GerarTokenAdmin(UsuarioAdministrativo usuario, IEnumerable<string> permissoes)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, usuario.Id.ToString()),
            new(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, usuario.Email),
            new(ClaimTypes.Name, usuario.NomeCompleto),
            new("tipo_usuario", "Admin"),
            new("perfil_admin", usuario.Perfil.ToString()),
            new(ClaimTypes.Role, usuario.Perfil.ToString())
        };

        foreach (var permissao in permissoes.Distinct(StringComparer.OrdinalIgnoreCase))
            claims.Add(new Claim("permissao", permissao));

        return AssinarToken(claims);
    }

    private ResultadoTokenJwt AssinarToken(IEnumerable<Claim> claims)
    {
        var cfg = opcoes.Value;
        var segredo = ObterChaveSegura(cfg.ChaveSecreta);
        var chave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(segredo));
        var credenciais = new SigningCredentials(chave, SecurityAlgorithms.HmacSha256);
        var expiraEmUtc = DateTime.UtcNow.AddMinutes(Math.Max(15, cfg.ExpiracaoMinutos));

        var token = new JwtSecurityToken(
            issuer: cfg.Emissor,
            audience: cfg.Audiencia,
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: expiraEmUtc,
            signingCredentials: credenciais);

        var textoToken = new JwtSecurityTokenHandler().WriteToken(token);
        return new ResultadoTokenJwt(textoToken, expiraEmUtc);
    }

    public static string ObterChaveSegura(string? chaveConfigurada)
    {
        if (!string.IsNullOrWhiteSpace(chaveConfigurada) && chaveConfigurada.Length >= 32)
            return chaveConfigurada;

        throw new InvalidOperationException(
            "Configure Jwt:ChaveSecreta (ou variável Jwt__ChaveSecreta) com pelo menos 32 caracteres.");
    }
}
