using Microsoft.EntityFrameworkCore;
using BarberSaaS.Infrastructure.Data;
using BarberSaaS.Domain.User;
using BarberSaaS.Domain.Court;
using BarberSaaS.Domain.scheduling;
using BarberSaaS.Domain.Filiais;
using BarberSaaS.Domain.Produtos;
using BarberSaaS.Domain.Planos;
using BarberSaaS.Domain.Assinaturas;
using BarberSaaS.Domain.Pagamentos;
using BarberSaaS.Domain.Disponibilidade;

namespace BarberSaaS.API.Data;

// Popula o banco com dados candidatos para desenvolvimento/demonstração do marketplace:
// 3 barbearias (Filiais) independentes, cada uma com seu próprio Admin, Barbeiros e
// catálogo de Serviços. Cada etapa só insere se a tabela correspondente estiver vazia
// (ou, no caso de usuários, se o e-mail ainda não existir), então rodar de novo é seguro.
public static class DbSeeder
{
    private const string SenhaPadrao = "Senha123!";

    public static async Task SeedAsync(AppDbContext context)
    {
        // Os 2 planos SaaS (Completo/Básico) são dados de catálogo da própria plataforma,
        // não dados de demonstração de uma filial específica — por isso rodam ANTES do
        // guard abaixo, mesmo num banco que já tem filiais reais cadastradas.
        await SeedPlanosSaasAsync(context);

        // Todo o cascade de demonstração abaixo (Filiais/Admins/Barbeiros/Serviços/
        // Agendamentos) indexa a lista de filiais posicionalmente (filiais[0], [1], [2]).
        // Isso só é seguro rodar contra um banco 100% vazio — uma vez que existe QUALQUER
        // filial (inclusive uma real, cadastrada pelo usuário via /cadastrar-barbearia),
        // o seeder para por completo, pra nunca mexer nos dados reais nem quebrar com
        // índice fora do intervalo.
        if (await context.Filiais.AnyAsync())
        {
            Console.WriteLine("[DbSeeder] Já existem filiais cadastradas — pulando o seed de demonstração.");
            return;
        }

        // Filial.OwnerId é obrigatório agora (um Admin pode ter várias Filiais) — os Admins
        // precisam existir (com Id gerado) antes das Filiais poderem ser inseridas.
        var admins = await SeedAdminsAsync(context);
        var filiais = await SeedFiliaisAsync(context, admins);
        await VincularAdminsAsFiliaisAsync(context, admins, filiais);

        var barbeiros = await SeedBarbeirosAsync(context, filiais);
        var clientes = await SeedClientesAsync(context);
        var servicosPorFilial = await SeedServicosAsync(context, filiais);

        await SeedHorariosTrabalhoAsync(context, barbeiros);
        await SeedFolgasAsync(context, barbeiros);
        await SeedProdutosAsync(context, filiais);

        var planos = await SeedPlanosAsync(context);
        var assinaturas = await SeedAssinaturasAsync(context, clientes, planos);

        await SeedSchedulingsAsync(context, filiais, barbeiros, clientes, servicosPorFilial, assinaturas);

        Console.WriteLine("[DbSeeder] Dados candidatos verificados/populados com sucesso.");
    }

    // Um Admin dono por filial de demonstração. Precisa existir ANTES das Filiais — o
    // OwnerId delas é obrigatório (um Admin pode ter várias, ver Filial.OwnerId). Mantém
    // "admin.teste@sasbarber.com" (login já usado em testes anteriores) como o 1º.
    private static async Task<List<User>> SeedAdminsAsync(AppDbContext context)
    {
        var candidatos = new (string Nome, string Email)[]
        {
            ("Admin Teste", "admin.teste@sasbarber.com"),
            ("Admin Pinheiros", "admin.pinheiros@sasbarber.com"),
            ("Admin Moema", "admin.moema@sasbarber.com"),
        };

        foreach (var (nome, email) in candidatos)
        {
            if (await context.Users.AnyAsync(u => u.Email == email)) continue;

            context.Users.Add(new User
            {
                Name = nome,
                Email = email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(SenhaPadrao),
                Role = "Admin",
                CreatedAt = DateTime.Now,
            });
        }
        await context.SaveChangesAsync();

        var emails = candidatos.Select(c => c.Email).ToList();
        var admins = await context.Users.Where(u => emails.Contains(u.Email)).ToListAsync();
        // Preserva a ordem Centro/Pinheiros/Moema (a mesma ordem de `candidatos`), já que os
        // métodos seguintes indexam essa lista posicionalmente contra as Filiais.
        return emails.Select(e => admins.First(a => a.Email == e)).ToList();
    }

    // 3 barbearias espalhadas por São Paulo — espaçadas o suficiente para o mapa e a
    // ordenação por distância (geolocalização) fazerem sentido na demonstração. Cada uma
    // pertence (OwnerId) ao Admin de mesmo índice em `admins`.
    private static async Task<List<Filial>> SeedFiliaisAsync(AppDbContext context, List<User> admins)
    {
        if (!await context.Filiais.AnyAsync())
        {
            context.Filiais.AddRange(
                new Filial
                {
                    Name = "SasBarber Centro",
                    Address = "Praça da Sé, 100 - Sé, São Paulo - SP",
                    Phone = "1132345678",
                    Latitude = -23.5505,
                    Longitude = -46.6333,
                    IsActive = true,
                    OwnerId = admins[0].Id,
                },
                new Filial
                {
                    Name = "SasBarber Pinheiros",
                    Address = "Rua dos Pinheiros, 500 - Pinheiros, São Paulo - SP",
                    Phone = "1132349999",
                    Latitude = -23.5629,
                    Longitude = -46.6822,
                    IsActive = true,
                    OwnerId = admins[1].Id,
                },
                new Filial
                {
                    Name = "SasBarber Moema",
                    Address = "Av. Ibirapuera, 2000 - Moema, São Paulo - SP",
                    Phone = "1132341234",
                    Latitude = -23.6003,
                    Longitude = -46.6660,
                    IsActive = true,
                    OwnerId = admins[2].Id,
                }
            );
            await context.SaveChangesAsync();
        }

        return await context.Filiais.OrderBy(f => f.Id).ToListAsync();
    }

    // Fecha o vínculo nos dois sentidos: cada Admin passa a ter a filial recém-criada como
    // sua filial ATIVA (User.FilialId) — só é preciso fazer isso na primeira vez (se o Admin
    // já tinha FilialId de uma rodada anterior, não sobrescreve).
    private static async Task VincularAdminsAsFiliaisAsync(AppDbContext context, List<User> admins, List<Filial> filiais)
    {
        var precisaSalvar = false;
        for (var i = 0; i < admins.Count && i < filiais.Count; i++)
        {
            if (admins[i].FilialId != null) continue;
            admins[i].FilialId = filiais[i].Id;
            precisaSalvar = true;
        }

        if (precisaSalvar)
        {
            await context.SaveChangesAsync();
        }
    }

    private static async Task<List<User>> SeedBarbeirosAsync(AppDbContext context, List<Filial> filiais)
    {
        var centro = filiais[0];
        var pinheiros = filiais[1];
        var moema = filiais[2];

        var candidatos = new (string Nome, string Email, Filial Filial)[]
        {
            ("Carlos Mendes", "carlos.mendes@sasbarber.com", centro),
            ("Rafael Lima", "rafael.lima@sasbarber.com", centro),
            ("Bruno Santos", "bruno.santos@sasbarber.com", pinheiros),
            ("Diego Ferreira", "diego.ferreira@sasbarber.com", pinheiros),
            ("Thiago Almeida", "thiago.almeida@sasbarber.com", moema),
            ("Gustavo Rocha", "gustavo.rocha@sasbarber.com", moema),
        };

        foreach (var (nome, email, filial) in candidatos)
        {
            if (await context.Users.AnyAsync(u => u.Email == email)) continue;

            context.Users.Add(new User
            {
                Name = nome,
                Email = email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(SenhaPadrao),
                Role = "Barber",
                CreatedAt = DateTime.Now,
                FilialId = filial.Id,
            });
        }
        await context.SaveChangesAsync();

        var emails = candidatos.Select(f => f.Email).ToList();
        return await context.Users.Where(u => emails.Contains(u.Email)).OrderBy(u => u.Id).ToListAsync();
    }

    // Clientes não pertencem a filial nenhuma — podem agendar em qualquer barbearia do
    // marketplace, de propósito.
    private static async Task<List<User>> SeedClientesAsync(AppDbContext context)
    {
        var candidatos = new (string Nome, string Email, string? Cpf, string? Endereco, string? Numero, string? Bairro, string? Cidade, string? Estado, string? Cep)[]
        {
            ("João Pedro Alves", "joao.alves@example.com", "11122233344", "Rua das Flores", "45", "Jardim Primavera", "São Paulo", "SP", "01234000"),
            ("Mariana Costa", "mariana.costa@example.com", "22233344455", "Av. Brasil", "900", "Vila Nova", "São Paulo", "SP", "02345000"),
            ("Fernanda Oliveira", "fernanda.oliveira@example.com", null, null, null, null, null, null, null),
            ("Lucas Ferreira", "lucas.ferreira@example.com", null, null, null, null, null, null, null),
            ("Camila Rodrigues", "camila.rodrigues@example.com", "55566677788", "Rua Sete de Setembro", "212", "Centro", "São Paulo", "SP", "03456000"),
        };

        foreach (var c in candidatos)
        {
            if (await context.Users.AnyAsync(u => u.Email == c.Email)) continue;

            context.Users.Add(new User
            {
                Name = c.Nome,
                Email = c.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(SenhaPadrao),
                Role = "Client",
                CreatedAt = DateTime.Now,
                Cpf = c.Cpf,
                Endereco = c.Endereco,
                EnderecoNumero = c.Numero,
                Bairro = c.Bairro,
                Cidade = c.Cidade,
                Estado = c.Estado,
                Cep = c.Cep,
            });
        }
        await context.SaveChangesAsync();

        var emails = candidatos.Select(f => f.Email).ToList();
        return await context.Users.Where(u => emails.Contains(u.Email)).OrderBy(u => u.Id).ToListAsync();
    }

    // Cada filial tem seu próprio catálogo de serviços (mesmos nomes/preços, linhas
    // separadas) — reflete que uma barbearia pode ajustar preço/ativo independente da outra.
    private static async Task<Dictionary<int, List<ServiceOffer>>> SeedServicosAsync(AppDbContext context, List<Filial> filiais)
    {
        if (!await context.ServiceOffers.AnyAsync())
        {
            var catalogo = new (string Name, decimal Price, int DurationInMinutes)[]
            {
                ("Corte de Cabelo", 70m, 30),
                ("Barba", 50m, 20),
                ("Corte de Cabelo e Barba", 110m, 50),
                ("Hidratação no Cabelo", 30m, 20),
                ("Depilação com Cera Nariz", 30m, 10),
                ("Sobrancelha na Cera", 30m, 10),
                ("Depilação na Cera Ouvido", 30m, 10),
            };

            foreach (var filial in filiais)
            {
                foreach (var (name, price, duration) in catalogo)
                {
                    context.ServiceOffers.Add(new ServiceOffer
                    {
                        Name = name,
                        Price = price,
                        DurationInMinutes = duration,
                        IsActive = true,
                        FilialId = filial.Id,
                    });
                }
            }
            await context.SaveChangesAsync();
        }

        var todos = await context.ServiceOffers.OrderBy(s => s.Id).ToListAsync();
        return todos.GroupBy(s => s.FilialId).ToDictionary(g => g.Key, g => g.ToList());
    }

    private static async Task SeedHorariosTrabalhoAsync(AppDbContext context, List<User> barbeiros)
    {
        if (await context.HorariosTrabalho.AnyAsync()) return;

        var diasUteis = new[]
        {
            DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday,
            DayOfWeek.Thursday, DayOfWeek.Friday, DayOfWeek.Saturday,
        };

        foreach (var barbeiro in barbeiros)
        {
            foreach (var dia in diasUteis)
            {
                context.HorariosTrabalho.Add(new HorarioTrabalho
                {
                    BarberId = barbeiro.Id,
                    DiaDaSemana = dia,
                    HoraInicio = new TimeSpan(9, 0, 0),
                    HoraFim = new TimeSpan(18, 0, 0),
                });
            }
        }
        await context.SaveChangesAsync();
    }

    private static async Task SeedFolgasAsync(AppDbContext context, List<User> barbeiros)
    {
        if (await context.Folgas.AnyAsync()) return;

        var hoje = DateTime.Today;
        context.Folgas.AddRange(
            new Folga { BarberId = barbeiros[0].Id, Data = hoje.AddDays(4), Motivo = "Folga semanal" },
            new Folga { BarberId = barbeiros[2].Id, Data = hoje.AddDays(2), Motivo = "Consulta médica" }
        );
        await context.SaveChangesAsync();
    }

    private static async Task SeedProdutosAsync(AppDbContext context, List<Filial> filiais)
    {
        if (await context.Produtos.AnyAsync()) return;

        var centro = filiais[0];
        var pinheiros = filiais[1];
        var moema = filiais[2];

        context.Produtos.AddRange(
            new Produto { Name = "Pomada Modeladora Matte", Price = 45m, IsActive = true, FilialId = centro.Id },
            new Produto { Name = "Óleo para Barba Premium", Price = 38m, IsActive = true, FilialId = centro.Id },
            new Produto { Name = "Shampoo Anticaspa", Price = 32m, IsActive = true, FilialId = pinheiros.Id },
            new Produto { Name = "Balm Pós-Barba", Price = 29m, IsActive = true, FilialId = pinheiros.Id },
            new Produto { Name = "Cera Modeladora", Price = 35m, IsActive = true, FilialId = moema.Id },
            new Produto { Name = "Kit Barba Completo", Price = 89m, IsActive = true, FilialId = moema.Id }
        );
        await context.SaveChangesAsync();
    }

    // Os 2 planos SaaS oferecidos pelo SasBarber às barbearias — preço inicial, ajustável
    // depois direto no banco/painel administrativo (não é uma trava de código).
    private static async Task SeedPlanosSaasAsync(AppDbContext context)
    {
        if (await context.PlanosSaas.AnyAsync())
        {
            return;
        }

        context.PlanosSaas.AddRange(
            new BarberSaaS.Domain.Planos.PlanoSaas
            {
                Nome = "Plano Completo",
                Descricao = "Mapa + painel completo de agendamento, agenda, serviços e profissionais.",
                Price = 149.90m,
                BillingCycle = "Monthly",
                IntegrationType = "Interna",
                IsActive = true,
            },
            new BarberSaaS.Domain.Planos.PlanoSaas
            {
                Nome = "Plano Básico",
                Descricao = "Presença no mapa + painel de visibilidade. O agendamento acontece no seu próprio sistema.",
                Price = 19.90m,
                BillingCycle = "Monthly",
                IntegrationType = "Externa",
                IsActive = true,
            }
        );

        await context.SaveChangesAsync();
    }

    private static async Task<List<Plano>> SeedPlanosAsync(AppDbContext context)
    {
        if (!await context.Planos.AnyAsync())
        {
            context.Planos.AddRange(
                new Plano { Name = "Plano Básico", Description = "2 serviços por mês", Price = 79.90m, BillingCycle = "Monthly", ServicesIncludedPerCycle = 2, IsActive = true },
                new Plano { Name = "Plano Premium", Description = "4 serviços por mês", Price = 129.90m, BillingCycle = "Monthly", ServicesIncludedPerCycle = 4, IsActive = true },
                new Plano { Name = "Plano Anual", Description = "Serviços ilimitados durante 1 ano", Price = 799.90m, BillingCycle = "Yearly", ServicesIncludedPerCycle = null, IsActive = true }
            );
            await context.SaveChangesAsync();
        }

        return await context.Planos.OrderBy(p => p.Id).ToListAsync();
    }

    private static async Task<Dictionary<string, Assinatura>> SeedAssinaturasAsync(AppDbContext context, List<User> clientes, List<Plano> planos)
    {
        if (await context.Assinaturas.AnyAsync())
        {
            return await context.Assinaturas
                .Include(a => a.Client)
                .ToDictionaryAsync(a => a.Client.Email, a => a);
        }

        var joao = clientes.First(c => c.Email == "joao.alves@example.com");
        var mariana = clientes.First(c => c.Email == "mariana.costa@example.com");
        var planoPremium = planos.First(p => p.Name == "Plano Premium");
        var planoBasico = planos.First(p => p.Name == "Plano Básico");

        // Referências fictícias de cartão tokenizado (Mercado Pago) — nunca o número real do cartão.
        var cartaoJoao = new CartaoCredito
        {
            UserId = joao.Id,
            MercadoPagoCardId = "mp_card_test_00001",
            Bandeira = "Visa",
            UltimosDigitos = "4242",
            IsDefault = true,
            CreatedAt = DateTime.Now,
        };
        var cartaoMariana = new CartaoCredito
        {
            UserId = mariana.Id,
            MercadoPagoCardId = "mp_card_test_00002",
            Bandeira = "Mastercard",
            UltimosDigitos = "1234",
            IsDefault = true,
            CreatedAt = DateTime.Now,
        };
        context.CartoesCredito.AddRange(cartaoJoao, cartaoMariana);
        await context.SaveChangesAsync();

        var assinaturaJoao = new Assinatura
        {
            ClientId = joao.Id,
            PlanoId = planoPremium.Id,
            CartaoCreditoId = cartaoJoao.Id,
            Status = "Active",
            StartDate = DateTime.Now.AddDays(-20),
            NextBillingDate = DateTime.Now.AddDays(10),
            MercadoPagoSubscriptionId = "mp_sub_test_00001",
        };
        var assinaturaMariana = new Assinatura
        {
            ClientId = mariana.Id,
            PlanoId = planoBasico.Id,
            CartaoCreditoId = cartaoMariana.Id,
            Status = "Active",
            StartDate = DateTime.Now.AddDays(-10),
            NextBillingDate = DateTime.Now.AddDays(20),
            MercadoPagoSubscriptionId = "mp_sub_test_00002",
        };
        context.Assinaturas.AddRange(assinaturaJoao, assinaturaMariana);
        await context.SaveChangesAsync();

        return new Dictionary<string, Assinatura>
        {
            [joao.Email] = assinaturaJoao,
            [mariana.Email] = assinaturaMariana,
        };
    }

    private static async Task SeedSchedulingsAsync(
        AppDbContext context,
        List<Filial> filiais,
        List<User> barbeiros,
        List<User> clientes,
        Dictionary<int, List<ServiceOffer>> servicosPorFilial,
        Dictionary<string, Assinatura> assinaturas)
    {
        if (await context.Schedulings.AnyAsync()) return;

        var centro = filiais[0];
        var pinheiros = filiais[1];
        var moema = filiais[2];

        var carlos = barbeiros.First(b => b.Email == "carlos.mendes@sasbarber.com");
        var rafael = barbeiros.First(b => b.Email == "rafael.lima@sasbarber.com");
        var bruno = barbeiros.First(b => b.Email == "bruno.santos@sasbarber.com");
        var diego = barbeiros.First(b => b.Email == "diego.ferreira@sasbarber.com");
        var thiago = barbeiros.First(b => b.Email == "thiago.almeida@sasbarber.com");

        var joao = clientes.First(c => c.Email == "joao.alves@example.com");
        var mariana = clientes.First(c => c.Email == "mariana.costa@example.com");
        var fernanda = clientes.First(c => c.Email == "fernanda.oliveira@example.com");
        var lucas = clientes.First(c => c.Email == "lucas.ferreira@example.com");
        var camila = clientes.First(c => c.Email == "camila.rodrigues@example.com");

        ServiceOffer ServicoDe(Filial filial, string nome) =>
            servicosPorFilial[filial.Id].First(s => s.Name == nome);

        var hoje = DateTime.Today;

        scheduling Novo(User cliente, User barbeiro, ServiceOffer servico, Filial filial, DateTime inicio, string status, Assinatura? assinatura = null) =>
            new()
            {
                ClientId = cliente.Id,
                BarberId = barbeiro.Id,
                ServiceOfferId = servico.Id,
                FilialId = filial.Id,
                StartTime = inicio,
                EndTime = inicio.AddMinutes(servico.DurationInMinutes),
                PriceCharged = servico.Price,
                Status = status,
                CreatedAt = DateTime.Now,
                AssinaturaId = assinatura?.Id,
            };

        var assinaturaJoao = assinaturas.GetValueOrDefault(joao.Email);
        var assinaturaMariana = assinaturas.GetValueOrDefault(mariana.Email);

        context.Schedulings.AddRange(
            // Passado
            Novo(camila, rafael, ServicoDe(centro, "Depilação com Cera Nariz"), centro, hoje.AddDays(-3).AddHours(11), "Completed"),
            Novo(lucas, diego, ServicoDe(pinheiros, "Corte de Cabelo"), pinheiros, hoje.AddDays(-2).AddHours(14), "Cancelled"),
            Novo(joao, carlos, ServicoDe(centro, "Corte de Cabelo e Barba"), centro, hoje.AddDays(-1).AddHours(14), "Completed", assinaturaJoao),

            // Hoje
            Novo(mariana, bruno, ServicoDe(pinheiros, "Barba"), pinheiros, hoje.AddHours(9), "Confirmed", assinaturaMariana),
            Novo(fernanda, carlos, ServicoDe(centro, "Corte de Cabelo"), centro, hoje.AddHours(11), "Pending"),
            Novo(lucas, rafael, ServicoDe(centro, "Hidratação no Cabelo"), centro, hoje.AddHours(15).AddMinutes(30), "Confirmed"),
            Novo(camila, thiago, ServicoDe(moema, "Sobrancelha na Cera"), moema, hoje.AddHours(13), "Confirmed"),

            // Futuro
            Novo(joao, carlos, ServicoDe(centro, "Barba"), centro, hoje.AddDays(1).AddHours(16), "Confirmed", assinaturaJoao),
            Novo(camila, diego, ServicoDe(pinheiros, "Sobrancelha na Cera"), pinheiros, hoje.AddDays(1).AddHours(10), "Pending"),
            Novo(mariana, bruno, ServicoDe(pinheiros, "Corte de Cabelo e Barba"), pinheiros, hoje.AddDays(2).AddHours(9).AddMinutes(30), "Pending", assinaturaMariana),
            Novo(fernanda, thiago, ServicoDe(moema, "Corte de Cabelo"), moema, hoje.AddDays(2).AddHours(11), "Pending")
        );

        await context.SaveChangesAsync();
    }
}
