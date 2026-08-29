import { TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { filialInternaGuard } from './filial-interna.guard';
import { AuthService } from '../services/auth.service';

describe('filialInternaGuard', () => {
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

  it('bloqueia Admin do Plano Básico (Externa) e manda pra /visibilidade', () => {
    const { navigate } = configurar({ role: 'Admin', filialIntegrationType: 'Externa' });

    const resultado = TestBed.runInInjectionContext(() => filialInternaGuard({} as any, {} as any));

    expect(resultado).toBe(false);
    expect(navigate).toHaveBeenCalledWith(['/visibilidade']);
  });

  it('libera Admin do Plano Completo (Interna)', () => {
    const { navigate } = configurar({ role: 'Admin', filialIntegrationType: 'Interna' });

    const resultado = TestBed.runInInjectionContext(() => filialInternaGuard({} as any, {} as any));

    expect(resultado).toBe(true);
    expect(navigate).not.toHaveBeenCalled();
  });

  it('libera Barber e Client sem checar filialIntegrationType', () => {
    configurar({ role: 'Barber', filialIntegrationType: 'Externa' });
    expect(TestBed.runInInjectionContext(() => filialInternaGuard({} as any, {} as any))).toBe(true);
  });

  it('libera quando não há usuário logado (outro guard cuida disso)', () => {
    configurar(null);
    expect(TestBed.runInInjectionContext(() => filialInternaGuard({} as any, {} as any))).toBe(true);
  });
});
