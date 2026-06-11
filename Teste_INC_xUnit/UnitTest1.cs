using Xunit;
using Calculadora_IMC_WEB.Services;

namespace Teste_INC_xUnit;

public class UnitTest1
{
    [Fact]
    public void CalcularIMC()
    {
        var servico = new ImcCalculatorService();
        double peso = 70.0;
        double altura = 1.75;

        var resultado = servico.CalcularImc(peso, altura);

        Assert.Equal(22.86, resultado.Imc);
    }

    [Fact]
    public void ObterClassificacao()
    {
        var servico = new ImcCalculatorService();
        double imcTeste = 27.5;

        string classificacao = servico.ObterClassificacao(imcTeste);

        Assert.Equal("Sobrepeso", classificacao);
    }
}