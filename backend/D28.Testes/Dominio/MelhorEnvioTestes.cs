using D28.Infraestrutura.Integracoes;
using Xunit;

namespace D28.Testes.Dominio;

public sealed class MelhorEnvioTestes
{
    [Fact]
    public void DeveParsearCotacoesCorreiosEJTExpressIgnorandoServicosComErro()
    {
        var json = """
        [
          {
            "id": 1,
            "name": "PAC",
            "price": "24.50",
            "custom_price": "24.50",
            "delivery_time": 7,
            "company": { "id": 1, "name": "Correios" }
          },
          {
            "id": 31,
            "name": "Standard",
            "price": "19.90",
            "custom_price": "19.90",
            "delivery_time": 4,
            "company": { "id": 17, "name": "J&T Express" }
          },
          {
            "id": 2,
            "name": "SEDEX",
            "error": "Serviço indisponível para o trecho.",
            "company": { "id": 1, "name": "Correios" }
          }
        ]
        """;

        var opcoes = AdaptadorMelhorEnvio.ParsearResposta(json);

        Assert.Equal(2, opcoes.Count);
        Assert.Equal("J&T Express", opcoes[0].Transportadora);
        Assert.Equal("melhorenvio:31", opcoes[0].CodigoServicoExterno);
        Assert.Equal(19.90m, opcoes[0].Valor);
        Assert.Equal(4, opcoes[0].PrazoEstimadoDias);

        Assert.Equal("Correios", opcoes[1].Transportadora);
        Assert.Equal("PAC", opcoes[1].NomeServico);
        Assert.Equal("melhorenvio:1", opcoes[1].CodigoServicoExterno);
        Assert.Equal(24.50m, opcoes[1].Valor);
    }
}
