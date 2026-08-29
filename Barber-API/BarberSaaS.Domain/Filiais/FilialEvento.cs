using System;

namespace BarberSaaS.Domain.Filiais;

// Rastro de interação do público com a barbearia no marketplace — base pro painel de
// visibilidade oferecido a quem está no Plano Básico (Externa), que não tem agenda
// nossa pra medir demanda de outro jeito.
public class FilialEvento
{
    public int Id { get; set; }

    public int FilialId { get; set; }
    public virtual Filial Filial { get; set; } = null!;

    // "Visualizacao" (abriu o detalhe da barbearia) | "CliqueAgendarExterno" (clicou
    // pra agendar no site externo dela).
    public string TipoEvento { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
