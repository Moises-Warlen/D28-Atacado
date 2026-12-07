using D28.Dominio.Entidades;

namespace D28.Aplicacao.Configuracoes;

public sealed class OpcoesComerciais
{
    public const string Secao = "RegrasComerciais";

    public string NomeLoja { get; set; } = "DZ8 Atacado";
    public string Modalidade { get; set; } = "Atacado";
    public decimal PedidoMinimo { get; set; } = Pedido.ValorMinimoAtacadoPadrao;
    public string Moeda { get; set; } = "BRL";
    public bool ExigirAprovacaoClienteParaPrecos { get; set; } = false;
}

public sealed class OpcoesJwt
{
    public const string Secao = "Jwt";

    public string Emissor { get; set; } = "D28.Atacado.API";
    public string Audiencia { get; set; } = "D28.Atacado.Clientes";
    public string ChaveSecreta { get; set; } = string.Empty;
    public int ExpiracaoMinutos { get; set; } = 60;
}
