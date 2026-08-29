import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth.guard';
import { roleGuard } from './core/guards/role.guard';
import { filialInternaGuard } from './core/guards/filial-interna.guard';

export const routes: Routes = [
  {
    path: '',
    pathMatch: 'full',
    redirectTo: 'autenticacao',
  },
  {
    // "Você é barbeiro ou cliente?" continua sendo a home pública. Não existe mais
    // tela de "login" própria — logar/cadastrar agora é um popup (app-auth-modal)
    // tanto aqui quanto no mapa e na página de detalhe da barbearia.
    path: 'autenticacao',
    loadComponent: () => import('./Pages/EscolhaPerfil/escolha-perfil').then((m) => m.EscolhaPerfilComponent),
  },
  {
    path: 'mapa',
    loadComponent: () => import('./Pages/MapaBarbearias/mapa-barbearias').then((m) => m.MapaBarbeariasComponent),
  },
  {
    path: 'barbearia/:id',
    loadComponent: () =>
      import('./Pages/BarbeariaDetalhe/barbearia-detalhe').then((m) => m.BarbeariaDetalheComponent),
  },
  {
    path: 'cadastrar-barbearia',
    loadComponent: () =>
      import('./Pages/CadastrarBarbearia/cadastrar-barbearia').then((m) => m.CadastrarBarbeariaComponent),
  },
  {
    path: '',
    loadComponent: () => import('./layout/main-layout/main-layout').then((m) => m.MainLayoutComponent),
    canActivate: [authGuard],
    children: [
      {
        path: 'dashboard',
        loadComponent: () => import('./Pages/Dashboard/dashboard').then((m) => m.DashboardComponent),
        canActivate: [roleGuard, filialInternaGuard],
        data: { roles: ['Admin', 'Barber'] },
      },
      {
        path: 'agenda',
        loadComponent: () => import('./Pages/Agenda/agenda').then((m) => m.AgendaComponent),
        canActivate: [roleGuard, filialInternaGuard],
        data: { roles: ['Admin', 'Barber'] },
      },
      {
        path: 'servicos',
        loadComponent: () => import('./Pages/Servicos/servicos').then((m) => m.ServicosComponent),
        canActivate: [roleGuard, filialInternaGuard],
        data: { roles: ['Admin', 'Barber'] },
      },
      {
        path: 'profissionais',
        loadComponent: () =>
          import('./Pages/PeopleList/people-list').then((m) => m.PeopleListComponent),
        canActivate: [roleGuard, filialInternaGuard],
        data: {
          roles: ['Admin'],
          config: { role: 'Barber', titulo: 'Profissionais', singular: 'Profissional', icone: 'user-check' },
        },
      },
      {
        path: 'visibilidade',
        loadComponent: () => import('./Pages/Visibilidade/visibilidade').then((m) => m.VisibilidadeComponent),
        canActivate: [roleGuard],
        data: { roles: ['Admin'] },
      },
      {
        path: 'clientes',
        loadComponent: () =>
          import('./Pages/PeopleList/people-list').then((m) => m.PeopleListComponent),
        canActivate: [roleGuard, filialInternaGuard],
        data: {
          roles: ['Admin'],
          config: { role: 'Client', titulo: 'Clientes', singular: 'Cliente', icone: 'users' },
        },
      },
      {
        path: 'meus-agendamentos',
        loadComponent: () =>
          import('./Pages/MeusAgendamentos/meus-agendamentos').then((m) => m.MeusAgendamentosComponent),
        canActivate: [roleGuard],
        data: { roles: ['Client'] },
      },
      {
        path: 'configuracoes',
        loadComponent: () =>
          import('./Pages/Configuracoes/configuracoes').then((m) => m.ConfiguracoesComponent),
      },
      {
        path: 'plano-saas',
        loadComponent: () => import('./Pages/PlanoSaas/plano-saas').then((m) => m.PlanoSaasComponent),
        canActivate: [roleGuard],
        data: { roles: ['Admin'] },
      },
      {
        path: 'minha-barbearia',
        loadComponent: () => import('./Pages/MinhaBarbearia/minha-barbearia').then((m) => m.MinhaBarbeariaComponent),
        canActivate: [roleGuard],
        data: { roles: ['Admin'] },
      },
      {
        path: 'adicionar-barbearia',
        loadComponent: () =>
          import('./Pages/AdicionarBarbearia/adicionar-barbearia').then((m) => m.AdicionarBarbeariaComponent),
        canActivate: [roleGuard],
        data: { roles: ['Admin'] },
      },
    ],
  },
  {
    path: '**',
    redirectTo: 'autenticacao',
  },
];
