using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using BarberSaaS.Domain.Filiais;
using BarberSaaS.Domain.User;
using BarberSaaS.Infrastructure.Data;
using Xunit;

namespace BarberSaaS.Tests.Integration;

// Teste de ponta a ponta pela pilha HTTP de verdade (auth JWT + controller + handler + EF
// Core contra SQLite) — confirma que a correção de isolamento multi-tenant (Parte 1) também
// funciona integrada, não só nos handlers isolados com mock.
//
// Cada teste cria sua PRÓPRIA factory (e portanto seu próprio SQLite em memória) — não usa
// IClassFixture — pra não vazar dados semeados de um teste pro outro (o SQLite em memória
// vive enquanto a conexão da factory ficar aberta).
public class UserControllerIsolationTests
{
    private static async Task<(int AdminAId, int AdminBId)> SemearDuasFiliaisComAdminAsync(CustomWebApplicationFactory factory)
    {
        using var scope = factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        // Filial.OwnerId é obrigatório — o Admin precisa existir (Id gerado) antes da
        // Filial poder ser inserida, mesma ordem usada em FilialRepository.RegistrarComAdminAsync.
        var senhaHash = BCrypt.Net.BCrypt.HashPassword("Senha123!");
        var adminA = new User { Name = "Admin A", Email = "admin.a@teste.com", PasswordHash = senhaHash, Role = "Admin", CreatedAt = System.DateTime.Now };
        var adminB = new User { Name = "Admin B", Email = "admin.b@teste.com", PasswordHash = senhaHash, Role = "Admin", CreatedAt = System.DateTime.Now };
        context.Users.AddRange(adminA, adminB);
        await context.SaveChangesAsync();

        var filialA = new Filial { Name = "Barbearia A", Address = "Rua A", Latitude = 0, Longitude = 0, OwnerId = adminA.Id };
        var filialB = new Filial { Name = "Barbearia B", Address = "Rua B", Latitude = 0, Longitude = 0, OwnerId = adminB.Id };
        context.Filiais.AddRange(filialA, filialB);
        await context.SaveChangesAsync();

        adminA.FilialId = filialA.Id;
        adminB.FilialId = filialB.Id;
        await context.SaveChangesAsync();

        return (adminA.Id, adminB.Id);
    }

    private static async Task<string> LogarEObterTokenAsync(HttpClient client, string email)
    {
        var response = await client.PostAsJsonAsync("/api/auth/login", new { email, password = "Senha123!" });
        response.EnsureSuccessStatusCode();

        var corpo = await response.Content.ReadFromJsonAsync<JsonElement>();
        return corpo.GetProperty("token").GetString()!;
    }

    [Fact]
    public async Task Admin_Nao_Consegue_Ler_Admin_De_Outra_Filial_Via_Http()
    {
        using var factory = new CustomWebApplicationFactory();
        var (_, adminBId) = await SemearDuasFiliaisComAdminAsync(factory);

        var client = factory.CreateClient();
        var tokenAdminA = await LogarEObterTokenAsync(client, "admin.a@teste.com");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokenAdminA);

        var response = await client.GetAsync($"/api/user/{adminBId}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Admin_Consegue_Ler_O_Proprio_Perfil_Via_Http()
    {
        using var factory = new CustomWebApplicationFactory();
        var (adminAId, _) = await SemearDuasFiliaisComAdminAsync(factory);

        var client = factory.CreateClient();
        var tokenAdminA = await LogarEObterTokenAsync(client, "admin.a@teste.com");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokenAdminA);

        var response = await client.GetAsync($"/api/user/{adminAId}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
