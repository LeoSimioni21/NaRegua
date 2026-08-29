using System.Collections.Generic;

namespace BarberSaaS.Domain.Filiais;

public class Filial
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public bool IsActive { get; set; } = true;

    // "Interna": a barbearia usa o SasBarber por completo (agenda/painel/serviços
    // daqui). "Externa": a barbearia já tem sistema próprio de agendamento — por
    // enquanto o cliente é só redirecionado pra ExternalBookingUrl; futuramente uma
    // integração via API fará o agendamento cair direto no sistema dela.
    public string IntegrationType { get; set; } = "Interna";
    public string? ExternalBookingUrl { get; set; }

    // Dono da filial — um Admin pode ter várias Filiais (uma rede de barbearias), cada uma
    // com sua própria agenda/equipe/assinatura. Fonte de verdade de posse; User.FilialId do
    // Admin só reflete a filial "ativa" no momento (a claim do JWT), não necessariamente a
    // única que ele tem — ver GetOwnedByAdminAsync/TrocarFilialAtivaCommandHandler.
    public int OwnerId { get; set; }
    public virtual BarberSaaS.Domain.User.User Owner { get; set; } = null!;

    // Continua incluindo tanto o Admin cuja filial ATIVA é esta (User.FilialId, não
    // necessariamente o dono — ver OwnerId acima) quanto os Barbeiros que atendem nela.
    // Quem precisar só dos barbeiros deve filtrar por Role == "Barber", como já era.
    public virtual ICollection<BarberSaaS.Domain.User.User> Barbers { get; set; } = new List<BarberSaaS.Domain.User.User>();
    public virtual ICollection<BarberSaaS.Domain.scheduling.scheduling> Schedulings { get; set; } = new List<BarberSaaS.Domain.scheduling.scheduling>();
    public virtual ICollection<BarberSaaS.Domain.Produtos.Produto> Produtos { get; set; } = new List<BarberSaaS.Domain.Produtos.Produto>();
    public virtual ICollection<BarberSaaS.Domain.Court.ServiceOffer> ServiceOffers { get; set; } = new List<BarberSaaS.Domain.Court.ServiceOffer>();
}
