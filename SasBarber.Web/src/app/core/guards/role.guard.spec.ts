import { ActivatedRouteSnapshot } from '@angular/router';
import { TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { roleGuard } from './role.guard';
import { AuthService } from '../services/auth.service';

describe('roleGuard', () => {
  function configurar(usuario: unknown) {
    const navigate = vi.fn();
    TestBed.configureTestingModule({
      providers: [
        { provide: AuthService, useValue: { currentUser: () => usuario } },
        { provide: Router, useValue: { navigate } },
      ],
    });
    return { navigate };
  }

  function rotaComRoles(roles: string[] | undefined): ActivatedRouteSnapshot {
    return { data: { roles } } as unknown as ActivatedRouteSnapshot;
  }

  it('sem restrição de roles na rota, sempre libera', () => {
    configurar(null);
    const resultado = TestBed.runInInjectionContext(() => roleGuard(rotaComRoles(undefined), {} as any));
    expect(resultado).toBe(true);
  });

  it('libera quando a role do usuário está na lista permitida', () => {
    configurar({ role: 'Admin' });
    const resultado = TestBed.runInInjectionContext(() => roleGuard(rotaComRoles(['Admin', 'Barber']), {} as any));
    expect(resultado).toBe(true);
  });

  it('bloqueia e redireciona pra home do papel quando a role não está na lista', () => {
    const { navigate } = configurar({ role: 'Client', filialIntegrationType: null });
    const resultado = TestBed.runInInjectionContext(() => roleGuard(rotaComRoles(['Admin']), {} as any));

    expect(resultado).toBe(false);
    expect(navigate).toHaveBeenCalledWith(['/meus-agendamentos']);
  });

  it('leva em conta o filialIntegrationType no fallback (Admin Externa cai em /visibilidade, não em /dashboard)', () => {
    const { navigate } = configurar({ role: 'Admin', filialIntegrationType: 'Externa' });
    const resultado = TestBed.runInInjectionContext(() => roleGuard(rotaComRoles(['Client']), {} as any));

    expect(resultado).toBe(false);
    expect(navigate).toHaveBeenCalledWith(['/visibilidade']);
  });

  it('role irreconhecível quebra o ciclo indo pra /autenticacao (evita loop de redirecionamento)', () => {
    const { navigate } = configurar({ role: 'GraviaInvalida' });
    const resultado = TestBed.runInInjectionContext(() => roleGuard(rotaComRoles(['Admin']), {} as any));

    expect(resultado).toBe(false);
    expect(navigate).toHaveBeenCalledWith(['/autenticacao']);
  });
});
