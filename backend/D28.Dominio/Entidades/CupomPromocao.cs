using D28.Dominio.Comum;
using D28.Dominio.Enumeradores;

namespace D28.Dominio.Entidades;

public sealed class Cupom : RaizAgregado
{
    public string Codigo { get; private set; }
    public string Descricao { get; private set; }
    public TipoDesconto TipoDesconto { get; private set; }
    public decimal ValorDesconto { get; private set; }
    public decimal ValorMinimoProdutos { get; private set; }
    public int? LimiteUsosTotal { get; private set; }
    public int UsosAtuais { get; private set; }
    public DateTime ValidoDeUtc { get; private set; }
    public DateTime ValidoAteUtc { get; private set; }
    public bool Ativo { get; private set; }

    private Cupom()
    {
        Codigo = string.Empty;
        Descricao = string.Empty;
    }

    public Cupom(
        string codigo,
        string descricao,
        TipoDesconto tipoDesconto,
        decimal valorDesconto,
        decimal valorMinimoProdutos,
        DateTime validoDeUtc,
        DateTime validoAteUtc,
        int? limiteUsosTotal = null)
    {
        if (string.IsNullOrWhiteSpace(codigo))
            throw new ExcecaoValidacaoDominio("Código do cupom é obrigatório.");
        if (valorDesconto <= 0)
            throw new ExcecaoValidacaoDominio("Valor do desconto deve ser maior que zero.");
        if (tipoDesconto == TipoDesconto.Percentual && valorDesconto > 100m)
            throw new ExcecaoValidacaoDominio("Desconto percentual não pode exceder 100%.");
        if (valorMinimoProdutos < 0)
            throw new ExcecaoValidacaoDominio("Valor mínimo de produtos não pode ser negativo.");
        if (validoAteUtc <= validoDeUtc)
            throw new ExcecaoValidacaoDominio("A data de expiração do cupom deve ser posterior à data de início.");
        if (limiteUsosTotal is <= 0)
            throw new ExcecaoValidacaoDominio("Limite de usos deve ser maior que zero quando informado.");

        Codigo = codigo.Trim().ToUpperInvariant();
        Descricao = descricao?.Trim() ?? string.Empty;
        TipoDesconto = tipoDesconto;
        ValorDesconto = decimal.Round(valorDesconto, 2, MidpointRounding.AwayFromZero);
        ValorMinimoProdutos = decimal.Round(valorMinimoProdutos, 2, MidpointRounding.AwayFromZero);
        ValidoDeUtc = validoDeUtc;
        ValidoAteUtc = validoAteUtc;
        LimiteUsosTotal = limiteUsosTotal;
        Ativo = true;
    }

    public decimal CalcularDesconto(decimal subtotalProdutos, DateTime agoraUtc)
    {
        ValidarAplicacao(subtotalProdutos, agoraUtc);

        var desconto = TipoDesconto == TipoDesconto.Percentual
            ? subtotalProdutos * (ValorDesconto / 100m)
            : ValorDesconto;

        return decimal.Round(Math.Min(desconto, subtotalProdutos), 2, MidpointRounding.AwayFromZero);
    }

    public void ValidarAplicacao(decimal subtotalProdutos, DateTime agoraUtc)
    {
        if (!Ativo)
            throw new ExcecaoRegraNegocio("Este cupom está inativo.", "CUPOM_INATIVO");

        if (agoraUtc < ValidoDeUtc || agoraUtc > ValidoAteUtc)
            throw new ExcecaoRegraNegocio("Este cupom está fora do período de validade.", "CUPOM_EXPIRADO");

        if (LimiteUsosTotal.HasValue && UsosAtuais >= LimiteUsosTotal.Value)
            throw new ExcecaoRegraNegocio("Este cupom atingiu o limite máximo de utilizações.", "CUPOM_ESGOTADO");

        if (subtotalProdutos < ValorMinimoProdutos)
            throw new ExcecaoRegraNegocio(
                $"Este cupom exige no mínimo R$ {ValorMinimoProdutos:N2} em produtos.",
                "CUPOM_VALOR_MINIMO_NAO_ATINGIDO");
    }

    public void RegistrarUso()
    {
        if (LimiteUsosTotal.HasValue && UsosAtuais >= LimiteUsosTotal.Value)
            throw new ExcecaoRegraNegocio("Limite de usos do cupom já foi atingido.", "CUPOM_ESGOTADO");

        UsosAtuais++;
        MarcarComoAtualizado();
    }

    public void Desativar()
    {
        Ativo = false;
        MarcarComoAtualizado();
    }
}

public sealed class Promocao : RaizAgregado
{
    public string Nome { get; private set; }
    public string Descricao { get; private set; }
    public TipoDesconto TipoDesconto { get; private set; }
    public decimal ValorDesconto { get; private set; }
    public Guid? CategoriaId { get; private set; }
    public DateTime ValidaDeUtc { get; private set; }
    public DateTime ValidaAteUtc { get; private set; }
    public bool Ativa { get; private set; }

    private Promocao()
    {
        Nome = string.Empty;
        Descricao = string.Empty;
    }

    public Promocao(
        string nome,
        string descricao,
        TipoDesconto tipoDesconto,
        decimal valorDesconto,
        DateTime validaDeUtc,
        DateTime validaAteUtc,
        Guid? categoriaId = null)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ExcecaoValidacaoDominio("Nome da promoção é obrigatório.");
        if (valorDesconto <= 0)
            throw new ExcecaoValidacaoDominio("Valor do desconto deve ser maior que zero.");
        if (tipoDesconto == TipoDesconto.Percentual && valorDesconto > 100m)
            throw new ExcecaoValidacaoDominio("Percentual da promoção inválido.");
        if (validaAteUtc <= validaDeUtc)
            throw new ExcecaoValidacaoDominio("Data final da promoção deve ser posterior à inicial.");

        Nome = nome.Trim();
        Descricao = descricao?.Trim() ?? string.Empty;
        TipoDesconto = tipoDesconto;
        ValorDesconto = decimal.Round(valorDesconto, 2, MidpointRounding.AwayFromZero);
        ValidaDeUtc = validaDeUtc;
        ValidaAteUtc = validaAteUtc;
        CategoriaId = categoriaId;
        Ativa = true;
    }

    public bool EstaVigente(DateTime agoraUtc) => Ativa && agoraUtc >= ValidaDeUtc && agoraUtc <= ValidaAteUtc;
}
