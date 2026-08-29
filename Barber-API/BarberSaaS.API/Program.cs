using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.EntityFrameworkCore;
using BarberSaaS.Infrastructure.Data;
using BarberSaaS.Infrastructure.Auth;
using BarberSaaS.Application;
using BarberSaaS.Application.Interfaces.Auth;
using BarberSaaS.Application.Interfaces.User;
using BarberSaaS.Application.Interfaces.ServiceOffer;
using BarberSaaS.Application.Interfaces.Scheduling;
using BarberSaaS.Application.Interfaces.Dashboard;
using BarberSaaS.Application.Interfaces.Filial;
using BarberSaaS.Application.Interfaces.Disponibilidade;
using BarberSaaS.Application.Interfaces.Assinatura;
using BarberSaaS.Application.Interfaces.Pagamento;
using BarberSaaS.Application.Interfaces.Produto;
using BarberSaaS.Application.Interfaces.Plano;
using BarberSaaS.Application.AssinaturasFiliais;
using BarberSaaS.Infrastructure.Repositories;
using BarberSaaS.Infrastructure.Pagamentos;
using BarberSaaS.API.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddApplication();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
builder.Services.AddScoped<IGoogleAuthService, GoogleAuthService>();
builder.Services.AddScoped<IServiceOfferRepository, ServiceOfferRepository>();
builder.Services.AddScoped<ISchedulingRepository, SchedulingRepository>();
builder.Services.AddScoped<IDashboardRepository, DashboardRepository>();
builder.Services.AddScoped<IFilialRepository, FilialRepository>();
builder.Services.AddScoped<IWorkScheduleRepository, WorkScheduleRepository>();
builder.Services.AddScoped<IAssinaturaRepository, AssinaturaRepository>();
builder.Services.AddScoped<IAssinaturaFilialRepository, AssinaturaFilialRepository>();
builder.Services.AddScoped<IFilialEventoRepository, FilialEventoRepository>();
builder.Services.AddScoped<IProdutoRepository, ProdutoRepository>();
builder.Services.AddScoped<IPlanoRepository, PlanoRepository>();
builder.Services.AddHttpClient<IMercadoPagoGateway, MercadoPagoGateway>();
builder.Services.AddScoped<IAssinaturaFilialFactory, AssinaturaFilialFactory>();
builder.Services.AddControllers();

// Unifica o formato de erro de validação: sem isso, o binding automático do [ApiController]
// (campo obrigatório ausente/null no corpo) devolve o ValidationProblemDetails padrão do
// framework ({ type, title, status, errors }), diferente do { mensagem } usado por toda
// BusinessException lançada nos handlers — o frontend teria que tratar 2 formatos de erro.
builder.Services.Configure<Microsoft.AspNetCore.Mvc.ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var mensagem = context.ModelState.Values
            .SelectMany(v => v.Errors)
            .Select(e => e.ErrorMessage)
            .FirstOrDefault(m => !string.IsNullOrWhiteSpace(m))
            ?? "Dados inválidos.";

        return new Microsoft.AspNetCore.Mvc.BadRequestObjectResult(new { mensagem });
    };
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var jwtKey = builder.Configuration["Jwt:Secret"];
if (string.IsNullOrWhiteSpace(jwtKey))
{
    throw new InvalidOperationException(
        "Jwt:Secret não configurado em appsettings. Defina uma chave de pelo menos 32 caracteres.");
}
var key = Encoding.ASCII.GetBytes(jwtKey);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;

    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = false,
        ValidateAudience = false
    };
});

builder.Services.AddAuthorization();

var corsAllowedOrigins = builder.Configuration
    .GetSection("Cors:AllowedOrigins")
    .Get<string[]>() ?? [];

builder.Services.AddCors(options =>
{
    options.AddPolicy("BarberAppCors", policy =>
    {
        if (corsAllowedOrigins.Length > 0)
        {
            policy.WithOrigins(corsAllowedOrigins)
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials();
        }
        else
        {
            // Nenhuma origem configurada em Cors:AllowedOrigins (appsettings) — nada é liberado.
            policy.WithOrigins([])
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        }
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

    using var seedScope = app.Services.CreateScope();
    var dbContext = seedScope.ServiceProvider.GetRequiredService<AppDbContext>();
    await DbSeeder.SeedAsync(dbContext);
}

app.UseCors("BarberAppCors");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();

// Top-level statements não expõem a classe `Program` por padrão — o WebApplicationFactory<Program>
// usado nos testes de integração (BarberSaaS.Tests) precisa dessa declaração parcial pra existir.
public partial class Program { }