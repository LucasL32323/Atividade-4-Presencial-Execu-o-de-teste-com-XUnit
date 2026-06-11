namespace Calculadora_IMC_WEB.Services;

public class ImcResult
{
    public double Imc { get; set; }
    public string Classificacao { get; set; } = "";
}

public class ImcCalculatorService
{
    public ImcResult CalcularImc(double peso, double altura)
    {
        double imc = Math.Round(peso / (altura * altura), 2);
        string classificacao = ObterClassificacao(imc);
        return new ImcResult { Imc = imc, Classificacao = classificacao };
    }

    public string ObterClassificacao(double imc)
    {
        return imc switch
        {
            < 18.5 => "Abaixo do peso",
            < 25.0 => "Peso normal",
            < 30.0 => "Sobrepeso",
            < 35.0 => "Obesidade grau I",
            < 40.0 => "Obesidade grau II",
            _      => "Obesidade grau III"
        };
    }
}