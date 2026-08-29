using System;
using BarberSaaS.Application.Assinaturas;
using Xunit;

namespace BarberSaaS.Tests.Assinaturas;

public class CicloAssinaturaTests
{
    [Fact]
    public void Ciclo_Mensal_Com_Proxima_Cobranca_Volta_Um_Mes()
    {
        var proximaCobranca = new DateTime(2026, 9, 15);
        var inicioAssinatura = new DateTime(2026, 1, 15);

        var (inicio, fim) = CicloAssinatura.CalcularLimites("Monthly", inicioAssinatura, proximaCobranca);

        Assert.Equal(new DateTime(2026, 8, 15), inicio);
        Assert.Equal(proximaCobranca, fim);
    }

    [Fact]
    public void Ciclo_Anual_Com_Proxima_Cobranca_Volta_Um_Ano()
    {
        var proximaCobranca = new DateTime(2027, 3, 1);
        var inicioAssinatura = new DateTime(2026, 3, 1);

        var (inicio, fim) = CicloAssinatura.CalcularLimites("Yearly", inicioAssinatura, proximaCobranca);

        Assert.Equal(new DateTime(2026, 3, 1), inicio);
        Assert.Equal(proximaCobranca, fim);
    }

    [Fact]
    public void Sem_Proxima_Cobranca_Usa_Inicio_Da_Assinatura_Sem_Limite_Superior()
    {
        var inicioAssinatura = new DateTime(2026, 1, 1);

        var (inicio, fim) = CicloAssinatura.CalcularLimites("Yearly", inicioAssinatura, nextBillingDate: null);

        Assert.Equal(inicioAssinatura, inicio);
        Assert.Equal(DateTime.MaxValue, fim);
    }
}
