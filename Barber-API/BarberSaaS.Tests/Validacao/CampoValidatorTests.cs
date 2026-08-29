using BarberSaaS.Application;
using BarberSaaS.Application.Validacao;
using Xunit;

namespace BarberSaaS.Tests.Validacao;

public class CampoValidatorTests
{
    [Theory]
    [InlineData("fulano@teste.com")]
    [InlineData("a.b@dominio.com.br")]
    public void ValidarEmail_Aceita_Formatos_Validos(string email)
    {
        var ex = Record.Exception(() => CampoValidator.ValidarEmail(email));
        Assert.Null(ex);
    }

    [Theory]
    [InlineData("not-an-email")]
    [InlineData("")]
    [InlineData(null)]
    [InlineData("sem-arroba.com")]
    public void ValidarEmail_Rejeita_Formatos_Invalidos(string? email)
    {
        Assert.Throws<BusinessException>(() => CampoValidator.ValidarEmail(email));
    }

    [Fact]
    public void ValidarSenha_Rejeita_Menos_De_8_Caracteres()
    {
        Assert.Throws<BusinessException>(() => CampoValidator.ValidarSenha("1234567"));
    }

    [Fact]
    public void ValidarSenha_Aceita_8_Caracteres_Ou_Mais()
    {
        var ex = Record.Exception(() => CampoValidator.ValidarSenha("12345678"));
        Assert.Null(ex);
    }

    [Theory]
    [InlineData(-91)]
    [InlineData(91)]
    public void ValidarLatitude_Rejeita_Fora_Do_Intervalo(double latitude)
    {
        Assert.Throws<BusinessException>(() => CampoValidator.ValidarLatitude(latitude));
    }

    [Theory]
    [InlineData(-181)]
    [InlineData(181)]
    public void ValidarLongitude_Rejeita_Fora_Do_Intervalo(double longitude)
    {
        Assert.Throws<BusinessException>(() => CampoValidator.ValidarLongitude(longitude));
    }

    [Fact]
    public void ValidarPositivo_Rejeita_Zero_E_Negativo()
    {
        Assert.Throws<BusinessException>(() => CampoValidator.ValidarPositivo(0m, "Preço"));
        Assert.Throws<BusinessException>(() => CampoValidator.ValidarPositivo(-10m, "Preço"));
    }

    [Theory]
    [InlineData("Interna")]
    [InlineData("Externa")]
    public void ValidarIntegrationType_Aceita_Os_Dois_Valores_Conhecidos(string tipo)
    {
        var ex = Record.Exception(() => CampoValidator.ValidarIntegrationType(tipo));
        Assert.Null(ex);
    }

    [Theory]
    [InlineData("interna")] // case sensível de propósito — nunca coage silenciosamente
    [InlineData("QualquerCoisa")]
    [InlineData(null)]
    public void ValidarIntegrationType_Rejeita_Qualquer_Outro_Valor(string? tipo)
    {
        Assert.Throws<BusinessException>(() => CampoValidator.ValidarIntegrationType(tipo));
    }
}
