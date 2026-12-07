namespace D28.Dominio.Enumeradores;

public enum TipoPessoa
{
    PessoaFisica = 1,
    PessoaJuridica = 2
}

public enum StatusCliente
{
    AguardandoAprovacao = 1,
    Aprovado = 2,
    Reprovado = 3,
    Bloqueado = 4
}

public enum PerfilAdministrativo
{
    Operador = 1,
    Gerente = 2,
    Administrador = 3
}

public enum StatusPedido
{
    AguardandoPagamento = 1,
    PagamentoAprovado = 2,
    EmPreparacao = 3,
    Enviado = 4,
    EmTransporte = 5,
    Entregue = 6,
    Cancelado = 7
}

public enum StatusPagamento
{
    Pendente = 1,
    Autorizado = 2,
    Aprovado = 3,
    Recusado = 4,
    Cancelado = 5,
    Estornado = 6,
    Expirado = 7
}

public enum MetodoPagamento
{
    Pix = 1,
    CartaoCredito = 2,
    CartaoDebito = 3
}

public enum TipoDesconto
{
    Percentual = 1,
    ValorFixo = 2
}

public enum TipoDocumentoExigido
{
    CpfOuCnpj = 1,
    ApenasCpf = 2,
    ApenasCnpj = 3,
    Opcional = 4
}

public enum TipoCalculoFrete
{
    ValorFixoPorRegiao = 1,
    GratisAcimaDeValor = 2,
    IntegracaoExterna = 3,
    RetiradaNaLoja = 4
}

public enum StatusEntrega
{
    AguardandoPostagem = 1,
    Postado = 2,
    EmTransito = 3,
    SaiuParaEntrega = 4,
    Entregue = 5,
    ProblemaEntrega = 6,
    Devolvido = 7
}
