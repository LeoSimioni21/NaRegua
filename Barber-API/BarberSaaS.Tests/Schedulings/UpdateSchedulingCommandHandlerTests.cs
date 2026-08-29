using System;
using System.Threading;
using System.Threading.Tasks;
using Moq;
using BarberSaaS.Application;
using BarberSaaS.Application.Interfaces.Disponibilidade;
using BarberSaaS.Application.Interfaces.Scheduling;
using BarberSaaS.Application.Interfaces.ServiceOffer;
using BarberSaaS.Application.Interfaces.User;
using BarberSaaS.Application.Schedulings.Commands;
using BarberSaaS.Application.Schedulings.DTOs;
using BarberSaaS.Domain.Court;
using BarberSaaS.Domain.Disponibilidade;
using BarberSaaS.Domain.User;
using Xunit;

namespace BarberSaaS.Tests.Schedulings;

public class UpdateSchedulingCommandHandlerTests
{
    private static User NovoUsuario(int id, string role, int? filialId = 1) => new()
    {
        Id = id,
        Name = role == "Barber" ? "Barbeiro Teste" : "Cliente Teste",
        Email = $"{role.ToLower()}{id}@teste.com",
        Role = role,
        FilialId = role == "Client" ? null : filialId,
    };

    private static ServiceOffer NovoServico(decimal price = 50m, int duracao = 30, int filialId = 1) => new()
    {
        Id = 1,
        Name = "Corte",
        Price = price,
        DurationInMinutes = duracao,
        IsActive = true,
        FilialId = filialId,
    };

    private static BarberSaaS.Domain.scheduling.scheduling NovoAgendamento(int? assinaturaId = null) => new()
    {
        Id = 10,
        ClientId = 2,
        BarberId = 1,
        ServiceOfferId = 1,
        FilialId = 1,
        StartTime = DateTime.Now.AddDays(2).Date.AddHours(10),
        EndTime = DateTime.Now.AddDays(2).Date.AddHours(10).AddMinutes(30),
        PriceCharged = assinaturaId.HasValue ? 0m : 50m,
        AssinaturaId = assinaturaId,
        Status = "Pending",
    };

    // Terça 09:00-18:00 — cobre qualquer StartTime marcado numa terça nesses testes.
    private static HorarioTrabalho HorarioComercialTerca() => new()
    {
        DiaDaSemana = DayOfWeek.Tuesday,
        HoraInicio = new TimeSpan(9, 0, 0),
        HoraFim = new TimeSpan(18, 0, 0),
    };

    private static (
        Mock<ISchedulingRepository> Scheduling,
        Mock<IUserRepository> User,
        Mock<IServiceOfferRepository> ServiceOffer,
        Mock<IWorkScheduleRepository> WorkSchedule) NovosMocks(
        BarberSaaS.Domain.scheduling.scheduling agendamento, ServiceOffer servico, bool temFolga = false, HorarioTrabalho? horario = null)
    {
        var schedulingRepo = new Mock<ISchedulingRepository>();
        schedulingRepo.Setup(r => r.GetByIdAsync(agendamento.Id)).ReturnsAsync(agendamento);
        schedulingRepo.Setup(r => r.HasBarberConflictAsync(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<int?>())).ReturnsAsync(false);
        schedulingRepo.Setup(r => r.HasClientConflictAsync(It.IsAny<int>(), It.IsAny<DateTime>(), It.IsAny<DateTime>(), It.IsAny<int?>())).ReturnsAsync(false);

        var userRepo = new Mock<IUserRepository>();
        userRepo.Setup(r => r.GetByIdAsync(2)).ReturnsAsync(NovoUsuario(2, "Client"));
        userRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(NovoUsuario(1, "Barber"));

        var serviceRepo = new Mock<IServiceOfferRepository>();
        serviceRepo.Setup(r => r.GetByIdAsync(servico.Id)).ReturnsAsync(servico);

        var workScheduleRepo = new Mock<IWorkScheduleRepository>();
        workScheduleRepo.Setup(r => r.TemFolgaAsync(It.IsAny<int>(), It.IsAny<DateTime>())).ReturnsAsync(temFolga);
        workScheduleRepo.Setup(r => r.GetHorarioAsync(It.IsAny<int>(), It.IsAny<DayOfWeek>())).ReturnsAsync(horario ?? HorarioComercialTerca());

        return (schedulingRepo, userRepo, serviceRepo, workScheduleRepo);
    }

    private static SchedulingRequest NovoRequest(DateTime startTime) =>
        new(startTime, ClientId: 2, BarberId: 1, ServiceOfferId: 1, FilialId: 1, Notes: null);

    // Próxima terça-feira às 10h — dentro do expediente configurado nos mocks acima.
    private static DateTime ProximaTercaAs10h()
    {
        var data = DateTime.Today.AddDays(1);
        while (data.DayOfWeek != DayOfWeek.Tuesday) data = data.AddDays(1);
        return data.AddHours(10);
    }

    [Fact]
    public async Task Agendamento_Coberto_Por_Assinatura_Mantem_PriceCharged_Zero_Apos_Editar()
    {
        var agendamento = NovoAgendamento(assinaturaId: 99);
        var servico = NovoServico(price: 80m);
        var (schedulingRepo, userRepo, serviceRepo, workRepo) = NovosMocks(agendamento, servico);

        var handler = new UpdateSchedulingCommandHandler(schedulingRepo.Object, userRepo.Object, serviceRepo.Object, workRepo.Object);
        var novoHorario = ProximaTercaAs10h();

        var result = await handler.Handle(new UpdateSchedulingCommand(agendamento.Id, NovoRequest(novoHorario)), CancellationToken.None);

        Assert.Equal(0m, result.PriceCharged); // nunca sobrescreve com o preço cheio do serviço
    }

    [Fact]
    public async Task Agendamento_Avulso_Atualiza_PriceCharged_Para_O_Preco_Do_Servico()
    {
        var agendamento = NovoAgendamento(assinaturaId: null);
        var servico = NovoServico(price: 80m);
        var (schedulingRepo, userRepo, serviceRepo, workRepo) = NovosMocks(agendamento, servico);

        var handler = new UpdateSchedulingCommandHandler(schedulingRepo.Object, userRepo.Object, serviceRepo.Object, workRepo.Object);
        var novoHorario = ProximaTercaAs10h();

        var result = await handler.Handle(new UpdateSchedulingCommand(agendamento.Id, NovoRequest(novoHorario)), CancellationToken.None);

        Assert.Equal(80m, result.PriceCharged);
    }

    [Fact]
    public async Task Rejeita_Editar_Para_Um_Horario_No_Passado()
    {
        var agendamento = NovoAgendamento();
        var servico = NovoServico();
        var (schedulingRepo, userRepo, serviceRepo, workRepo) = NovosMocks(agendamento, servico);

        var handler = new UpdateSchedulingCommandHandler(schedulingRepo.Object, userRepo.Object, serviceRepo.Object, workRepo.Object);

        await Assert.ThrowsAsync<BusinessException>(() =>
            handler.Handle(new UpdateSchedulingCommand(agendamento.Id, NovoRequest(DateTime.Now.AddDays(-1))), CancellationToken.None));
    }

    [Fact]
    public async Task Rejeita_Quando_Barbeiro_Esta_De_Folga_Nesse_Dia()
    {
        var agendamento = NovoAgendamento();
        var servico = NovoServico();
        var (schedulingRepo, userRepo, serviceRepo, workRepo) = NovosMocks(agendamento, servico, temFolga: true);

        var handler = new UpdateSchedulingCommandHandler(schedulingRepo.Object, userRepo.Object, serviceRepo.Object, workRepo.Object);

        await Assert.ThrowsAsync<BusinessException>(() =>
            handler.Handle(new UpdateSchedulingCommand(agendamento.Id, NovoRequest(ProximaTercaAs10h())), CancellationToken.None));
    }

    [Fact]
    public async Task Rejeita_Horario_Fora_Do_Expediente()
    {
        var agendamento = NovoAgendamento();
        var servico = NovoServico();
        var (schedulingRepo, userRepo, serviceRepo, workRepo) = NovosMocks(agendamento, servico);

        var handler = new UpdateSchedulingCommandHandler(schedulingRepo.Object, userRepo.Object, serviceRepo.Object, workRepo.Object);
        var madrugada = ProximaTercaAs10h().Date.AddHours(3); // expediente mockado é 09:00-18:00

        await Assert.ThrowsAsync<BusinessException>(() =>
            handler.Handle(new UpdateSchedulingCommand(agendamento.Id, NovoRequest(madrugada)), CancellationToken.None));
    }
}
