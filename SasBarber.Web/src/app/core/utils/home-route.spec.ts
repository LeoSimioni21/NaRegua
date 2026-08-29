import { homeRouteForRole } from './home-route';

describe('homeRouteForRole', () => {
  it('manda Client pra Meus Agendamentos', () => {
    expect(homeRouteForRole('Client')).toBe('/meus-agendamentos');
  });

  it('manda Admin do Plano Completo (Interna) pro dashboard', () => {
    expect(homeRouteForRole('Admin', 'Interna')).toBe('/dashboard');
  });

  it('manda Admin do Plano Básico (Externa) pro painel de visibilidade', () => {
    expect(homeRouteForRole('Admin', 'Externa')).toBe('/visibilidade');
  });

  it('manda Barber pro dashboard', () => {
    expect(homeRouteForRole('Barber')).toBe('/dashboard');
  });

  it('é case-insensitive (contas antigas com a Role gravada em outra grafia)', () => {
    expect(homeRouteForRole('client')).toBe('/meus-agendamentos');
    expect(homeRouteForRole('admin', 'externa' as any)).toBe('/dashboard'); // integrationType também é comparado exato, "externa" minúsculo não bate
  });

  it('sem role reconhecida cai no fallback (dashboard)', () => {
    expect(homeRouteForRole(undefined)).toBe('/dashboard');
    expect(homeRouteForRole(null)).toBe('/dashboard');
  });
});
