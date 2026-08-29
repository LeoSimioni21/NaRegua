using System;

namespace BarberSaaS.Application.Assinaturas;

// Calcula os limites do ciclo de cobrança ATUAL de uma assinatura — usado tanto pra
// mostrar "quanto já foi usado esse mês" quanto pra validar se ainda sobra cota antes
// de cobrir um agendamento pelo plano.
public static class CicloAssinatura
{
    // Núcleo da lógica, em cima de primitivos — reaproveitado tanto pela assinatura de
    // corte do Cliente (`Assinatura`) quanto pela assinatura da Filial com o SasBarber
    // (`AssinaturaFilial`), que têm o mesmo formato de ciclo mas são tipos independentes.
    public static (DateTime Inicio, DateTime Fim) CalcularLimites(string billingCycle, DateTime startDate, DateTime? nextBillingDate)
    {
        if (nextBillingDate.HasValue)
        {
            var fim = nextBillingDate.Value;
            var inicio = billingCycle == "Yearly" ? fim.AddYears(-1) : fim.AddMonths(-1);
            return (inicio, fim);
        }

        // Sem próxima cobrança definida (ex: assinatura anual sem renovação agendada
        // ainda) — considera o ciclo desde o início da assinatura, sem limite superior.
        return (startDate, DateTime.MaxValue);
    }

    public static (DateTime Inicio, DateTime Fim) CalcularLimites(BarberSaaS.Domain.Assinaturas.Assinatura assinatura) =>
        CalcularLimites(assinatura.Plano.BillingCycle, assinatura.StartDate, assinatura.NextBillingDate);

    public static (DateTime Inicio, DateTime Fim) CalcularLimites(BarberSaaS.Domain.Assinaturas.AssinaturaFilial assinatura) =>
        CalcularLimites(assinatura.PlanoSaas.BillingCycle, assinatura.StartDate, assinatura.NextBillingDate);
}
