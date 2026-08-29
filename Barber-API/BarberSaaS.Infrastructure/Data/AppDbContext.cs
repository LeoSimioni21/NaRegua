using Microsoft.EntityFrameworkCore;

namespace BarberSaaS.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // Tabelas mapeadas usando os tipos absolutos do seu Domínio
    public DbSet<BarberSaaS.Domain.User.User> Users { get; set; }
    public DbSet<BarberSaaS.Domain.Court.ServiceOffer> ServiceOffers { get; set; }
    public DbSet<BarberSaaS.Domain.scheduling.scheduling> Schedulings { get; set; }
    public DbSet<BarberSaaS.Domain.Filiais.Filial> Filiais { get; set; }
    public DbSet<BarberSaaS.Domain.Produtos.Produto> Produtos { get; set; }
    public DbSet<BarberSaaS.Domain.Planos.Plano> Planos { get; set; }
    public DbSet<BarberSaaS.Domain.Assinaturas.Assinatura> Assinaturas { get; set; }
    public DbSet<BarberSaaS.Domain.Pagamentos.CartaoCredito> CartoesCredito { get; set; }
    public DbSet<BarberSaaS.Domain.Disponibilidade.HorarioTrabalho> HorariosTrabalho { get; set; }
    public DbSet<BarberSaaS.Domain.Disponibilidade.Folga> Folgas { get; set; }
    public DbSet<BarberSaaS.Domain.Filiais.FilialEvento> FilialEventos { get; set; }
    public DbSet<BarberSaaS.Domain.Planos.PlanoSaas> PlanosSaas { get; set; }
    public DbSet<BarberSaaS.Domain.Assinaturas.AssinaturaFilial> AssinaturasFiliais { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ==========================================
        // 1. CONFIGURAÇÃO DA TABELA DE USUÁRIOS
        // ==========================================
        modelBuilder.Entity<BarberSaaS.Domain.User.User>(entity =>
        {
            entity.HasKey(u => u.Id);

            entity.Property(u => u.Name)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(u => u.Email)
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(u => u.PasswordHash)
                .HasMaxLength(255);

            entity.Property(u => u.Role)
                .HasMaxLength(30)
                .HasDefaultValue("Client")
                .IsRequired();

            entity.HasIndex(u => u.Email)
                .IsUnique();

            entity.Property(u => u.Cpf)
                .HasMaxLength(11);

            // Índice único filtrado: permite múltiplos usuários sem CPF (NULL),
            // mas nunca dois usuários com o mesmo CPF preenchido.
            entity.HasIndex(u => u.Cpf)
                .IsUnique()
                .HasFilter("[Cpf] IS NOT NULL");

            entity.Property(u => u.Celular)
                .HasMaxLength(11);

            entity.Property(u => u.Endereco).HasMaxLength(150);
            entity.Property(u => u.EnderecoNumero).HasMaxLength(20);
            entity.Property(u => u.EnderecoComplemento).HasMaxLength(100);
            entity.Property(u => u.Bairro).HasMaxLength(100);
            entity.Property(u => u.Cidade).HasMaxLength(100);
            entity.Property(u => u.Estado).HasMaxLength(2);
            entity.Property(u => u.Cep).HasMaxLength(8);

            // Relacionamento: Barbeiro -> Filial onde atende
            entity.HasOne(u => u.Filial)
                .WithMany(f => f.Barbers)
                .HasForeignKey(u => u.FilialId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ==========================================
        // 2. CONFIGURAÇÃO DA TABELA DE SERVIÇOS (COURT)
        // ==========================================
        modelBuilder.Entity<BarberSaaS.Domain.Court.ServiceOffer>(entity =>
        {
            entity.HasKey(s => s.Id);

            entity.Property(s => s.Name)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(s => s.Description)
                .HasMaxLength(255);

            entity.Property(s => s.Price)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            entity.Property(s => s.DurationInMinutes)
                .IsRequired();

            // Relacionamento: Serviço -> Filial (cada barbearia tem seu próprio catálogo)
            entity.HasOne(s => s.Filial)
                .WithMany(f => f.ServiceOffers)
                .HasForeignKey(s => s.FilialId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ==========================================
        // 3. CONFIGURAÇÃO DA TABELA DE AGENDAMENTOS (SCHEDULING)
        // ==========================================
        modelBuilder.Entity<BarberSaaS.Domain.scheduling.scheduling>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.PriceCharged)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            entity.Property(e => e.Status)
                .HasMaxLength(30)
                .HasDefaultValue("Pending")
                .IsRequired();

            entity.Property(e => e.PaymentStatus)
                .HasMaxLength(20)
                .HasDefaultValue("Unpaid")
                .IsRequired();

            entity.Property(e => e.PaymentMethod)
                .HasMaxLength(20);

            // Relacionamento: Agendamento -> Cliente (User)
            entity.HasOne(d => d.Client)
                .WithMany(p => p.ClientSchedulings)
                .HasForeignKey(d => d.ClientId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relacionamento: Agendamento -> Barbeiro (User)
            entity.HasOne(d => d.Barber)
                .WithMany(p => p.BarberSchedulings)
                .HasForeignKey(d => d.BarberId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relacionamento: Agendamento -> Serviço/Corte (ServiceOffer)
            entity.HasOne(d => d.ServiceOffer)
                .WithMany(p => p.Schedulings)
                .HasForeignKey(d => d.ServiceOfferId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relacionamento: Agendamento -> Filial
            entity.HasOne(d => d.Filial)
                .WithMany(f => f.Schedulings)
                .HasForeignKey(d => d.FilialId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relacionamento: Agendamento -> Assinatura (quando coberto por plano)
            entity.HasOne(d => d.Assinatura)
                .WithMany(a => a.Schedulings)
                .HasForeignKey(d => d.AssinaturaId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ==========================================
        // 4. CONFIGURAÇÃO DA TABELA DE FILIAIS
        // ==========================================
        modelBuilder.Entity<BarberSaaS.Domain.Filiais.Filial>(entity =>
        {
            entity.HasKey(f => f.Id);

            entity.Property(f => f.Name)
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(f => f.Address)
                .HasMaxLength(255)
                .IsRequired();

            entity.Property(f => f.Phone)
                .HasMaxLength(20);

            entity.Property(f => f.Latitude)
                .IsRequired();

            entity.Property(f => f.Longitude)
                .IsRequired();

            entity.Property(f => f.IntegrationType)
                .HasMaxLength(20)
                .HasDefaultValue("Interna")
                .IsRequired();

            entity.Property(f => f.ExternalBookingUrl)
                .HasMaxLength(500);

            // Um Admin pode ser dono de várias Filiais (rede de barbearias) — sem
            // OnDelete(Cascade) de propósito, mesmo padrão do resto do projeto: nunca
            // apaga em cascata dados de tenant por engano.
            entity.HasOne(f => f.Owner)
                .WithMany()
                .HasForeignKey(f => f.OwnerId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ==========================================
        // 5. CONFIGURAÇÃO DA TABELA DE PRODUTOS
        // ==========================================
        modelBuilder.Entity<BarberSaaS.Domain.Produtos.Produto>(entity =>
        {
            entity.HasKey(p => p.Id);

            entity.Property(p => p.Name)
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(p => p.Description)
                .HasMaxLength(500);

            entity.Property(p => p.Price)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            entity.Property(p => p.ImageUrl)
                .HasMaxLength(500);

            entity.HasOne(p => p.Filial)
                .WithMany(f => f.Produtos)
                .HasForeignKey(p => p.FilialId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ==========================================
        // 6. CONFIGURAÇÃO DA TABELA DE PLANOS
        // ==========================================
        modelBuilder.Entity<BarberSaaS.Domain.Planos.Plano>(entity =>
        {
            entity.HasKey(p => p.Id);

            entity.Property(p => p.Name)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(p => p.Description)
                .HasMaxLength(500);

            entity.Property(p => p.Price)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            entity.Property(p => p.BillingCycle)
                .HasMaxLength(20)
                .HasDefaultValue("Monthly")
                .IsRequired();
        });

        // ==========================================
        // 7. CONFIGURAÇÃO DA TABELA DE CARTÕES (TOKENIZADOS)
        // ==========================================
        modelBuilder.Entity<BarberSaaS.Domain.Pagamentos.CartaoCredito>(entity =>
        {
            entity.HasKey(c => c.Id);

            entity.Property(c => c.MercadoPagoCardId)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(c => c.Bandeira)
                .HasMaxLength(30)
                .IsRequired();

            entity.Property(c => c.UltimosDigitos)
                .HasMaxLength(4)
                .IsRequired();

            entity.HasOne(c => c.User)
                .WithMany(u => u.CartoesCredito)
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ==========================================
        // 8. CONFIGURAÇÃO DA TABELA DE ASSINATURAS
        // ==========================================
        modelBuilder.Entity<BarberSaaS.Domain.Assinaturas.Assinatura>(entity =>
        {
            entity.HasKey(a => a.Id);

            entity.Property(a => a.Status)
                .HasMaxLength(30)
                .HasDefaultValue("PendingPayment")
                .IsRequired();

            entity.Property(a => a.MercadoPagoSubscriptionId)
                .HasMaxLength(100);

            entity.HasOne(a => a.Client)
                .WithMany(u => u.Assinaturas)
                .HasForeignKey(a => a.ClientId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(a => a.Plano)
                .WithMany(p => p.Assinaturas)
                .HasForeignKey(a => a.PlanoId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(a => a.CartaoCredito)
                .WithMany(c => c.Assinaturas)
                .HasForeignKey(a => a.CartaoCreditoId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ==========================================
        // 9. CONFIGURAÇÃO DA TABELA DE HORÁRIOS DE TRABALHO
        // ==========================================
        modelBuilder.Entity<BarberSaaS.Domain.Disponibilidade.HorarioTrabalho>(entity =>
        {
            entity.HasKey(h => h.Id);

            entity.Property(h => h.DiaDaSemana)
                .IsRequired();

            entity.Property(h => h.HoraInicio)
                .IsRequired();

            entity.Property(h => h.HoraFim)
                .IsRequired();

            entity.HasOne(h => h.Barber)
                .WithMany(u => u.HorariosTrabalho)
                .HasForeignKey(h => h.BarberId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ==========================================
        // 10. CONFIGURAÇÃO DA TABELA DE FOLGAS
        // ==========================================
        modelBuilder.Entity<BarberSaaS.Domain.Disponibilidade.Folga>(entity =>
        {
            entity.HasKey(f => f.Id);

            entity.Property(f => f.Data)
                .IsRequired();

            entity.Property(f => f.Motivo)
                .HasMaxLength(255);

            entity.HasOne(f => f.Barber)
                .WithMany(u => u.Folgas)
                .HasForeignKey(f => f.BarberId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ==========================================
        // 11. CONFIGURAÇÃO DA TABELA DE EVENTOS DE FILIAL (PAINEL DE VISIBILIDADE)
        // ==========================================
        modelBuilder.Entity<BarberSaaS.Domain.Filiais.FilialEvento>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.TipoEvento)
                .HasMaxLength(30)
                .IsRequired();

            entity.HasIndex(e => new { e.FilialId, e.TipoEvento, e.CreatedAt });

            entity.HasOne(e => e.Filial)
                .WithMany()
                .HasForeignKey(e => e.FilialId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ==========================================
        // 12. CONFIGURAÇÃO DA TABELA DE PLANOS SAAS (BARBEARIA → SASBARBER)
        // ==========================================
        modelBuilder.Entity<BarberSaaS.Domain.Planos.PlanoSaas>(entity =>
        {
            entity.HasKey(p => p.Id);

            entity.Property(p => p.Nome)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(p => p.Descricao)
                .HasMaxLength(500);

            entity.Property(p => p.Price)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            entity.Property(p => p.BillingCycle)
                .HasMaxLength(20)
                .HasDefaultValue("Monthly")
                .IsRequired();

            entity.Property(p => p.IntegrationType)
                .HasMaxLength(20)
                .IsRequired();
        });

        // ==========================================
        // 13. CONFIGURAÇÃO DA TABELA DE ASSINATURAS DE FILIAL (BARBEARIA → SASBARBER)
        // ==========================================
        modelBuilder.Entity<BarberSaaS.Domain.Assinaturas.AssinaturaFilial>(entity =>
        {
            entity.HasKey(a => a.Id);

            // Uma Filial nunca tem mais de uma assinatura SaaS ao mesmo tempo.
            entity.HasIndex(a => a.FilialId).IsUnique();

            entity.Property(a => a.Status)
                .HasMaxLength(30)
                .HasDefaultValue("PendingPayment")
                .IsRequired();

            entity.Property(a => a.MercadoPagoPreapprovalId)
                .HasMaxLength(100);

            entity.HasOne(a => a.Filial)
                .WithMany()
                .HasForeignKey(a => a.FilialId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(a => a.PlanoSaas)
                .WithMany(p => p.Assinaturas)
                .HasForeignKey(a => a.PlanoSaasId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(a => a.CartaoCredito)
                .WithMany()
                .HasForeignKey(a => a.CartaoCreditoId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}