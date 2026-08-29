import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { PagamentoService } from './pagamento.service';
import { environment } from '../../../environments/environment';

describe('PagamentoService', () => {
  let service: PagamentoService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    service = TestBed.inject(PagamentoService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('listarPlanos faz GET em /assinatura-saas/planos', () => {
    service.listarPlanos().subscribe();

    const req = httpMock.expectOne(`${environment.apiUrl}/assinatura-saas/planos`);
    expect(req.request.method).toBe('GET');
    req.flush([]);
  });

  it('getMinhaAssinatura faz GET em /assinatura-saas/minha', () => {
    service.getMinhaAssinatura().subscribe();

    const req = httpMock.expectOne(`${environment.apiUrl}/assinatura-saas/minha`);
    expect(req.request.method).toBe('GET');
    req.flush({});
  });

  it('assinar faz POST em /assinatura-saas com o corpo certo (nunca envia número do cartão, só o token)', () => {
    service.assinar({ planoSaasId: 1, cardToken: 'tok-123', bandeira: 'visa', ultimosDigitos: '1234' }).subscribe();

    const req = httpMock.expectOne(`${environment.apiUrl}/assinatura-saas`);
    expect(req.request.method).toBe('POST');
    expect(req.request.body).toEqual({ planoSaasId: 1, cardToken: 'tok-123', bandeira: 'visa', ultimosDigitos: '1234' });
    req.flush({});
  });

  it('cancelar faz DELETE em /assinatura-saas', () => {
    service.cancelar().subscribe();

    const req = httpMock.expectOne(`${environment.apiUrl}/assinatura-saas`);
    expect(req.request.method).toBe('DELETE');
    req.flush({ mensagem: 'ok' });
  });
});
