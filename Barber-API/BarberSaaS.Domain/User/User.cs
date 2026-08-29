using BarberSaaS.Domain.scheduling;
using System;
using System.Collections.Generic;
using System.Text;

namespace BarberSaaS.Domain.User
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        // Null para contas criadas via login social (Google) — nunca definiram senha própria.
        public string? PasswordHash { get; set; }
        public string Role { get; set; }
        public DateTime CreatedAt { get; set; }

        // Dados cadastrais exigidos para contratar um plano
        public string? Cpf { get; set; }
        public string? Celular { get; set; }
        public string? Endereco { get; set; }
        public string? EnderecoNumero { get; set; }
        public string? EnderecoComplemento { get; set; }
        public string? Bairro { get; set; }
        public string? Cidade { get; set; }
        public string? Estado { get; set; }
        public string? Cep { get; set; }

        // Filial que o usuário administra (Admin, dono da barbearia) ou onde atende (Barber).
        // Não se aplica a Client — Client é intencionalmente agnóstico de filial, podendo
        // agendar em qualquer barbearia cadastrada no marketplace.
        public int? FilialId { get; set; }
        public virtual BarberSaaS.Domain.Filiais.Filial? Filial { get; set; }

        public virtual ICollection<BarberSaaS.Domain.scheduling.scheduling> ClientSchedulings { get; set; } = new List<BarberSaaS.Domain.scheduling.scheduling>();
        public virtual ICollection<BarberSaaS.Domain.scheduling.scheduling> BarberSchedulings { get; set; } = new List<BarberSaaS.Domain.scheduling.scheduling>();

        public virtual ICollection<BarberSaaS.Domain.Disponibilidade.HorarioTrabalho> HorariosTrabalho { get; set; } = new List<BarberSaaS.Domain.Disponibilidade.HorarioTrabalho>();
        public virtual ICollection<BarberSaaS.Domain.Disponibilidade.Folga> Folgas { get; set; } = new List<BarberSaaS.Domain.Disponibilidade.Folga>();
        public virtual ICollection<BarberSaaS.Domain.Assinaturas.Assinatura> Assinaturas { get; set; } = new List<BarberSaaS.Domain.Assinaturas.Assinatura>();
        public virtual ICollection<BarberSaaS.Domain.Pagamentos.CartaoCredito> CartoesCredito { get; set; } = new List<BarberSaaS.Domain.Pagamentos.CartaoCredito>();
    }
}
