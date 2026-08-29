import { AfterViewInit, Component, ElementRef, OnDestroy, inject, signal, viewChild, computed } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import * as L from 'leaflet';
import { FilialService } from '../../core/services/filial.service';
import { PagamentoService } from '../../core/services/pagamento.service';
import { MercadoPagoService } from '../../core/services/mercado-pago.service';
import { PlanoSaas } from '../../core/models/plano-saas.model';
import { IconComponent } from '../../shared/icon/icon';
import { criarPinIcon } from '../../shared/leaflet/pin-icon';
import { environment } from '../../../environments/environment';

const CENTRO_PADRAO: L.LatLngTuple = [-23.5505, -46.6333];

declare const google: any;

interface ResultadoBusca {
  display_name: string;
  lat: string;
  lon: string;
}

@Component({
  selector: 'app-cadastrar-barbearia',
  standalone: true,
  imports: [FormsModule, RouterLink, IconComponent],
  templateUrl: './cadastrar-barbearia.html',
  styleUrl: './cadastrar-barbearia.scss',
})
export class CadastrarBarbeariaComponent implements AfterViewInit, OnDestroy {
  private filialService = inject(FilialService);
  private pagamentoService = inject(PagamentoService);
  private mercadoPagoService = inject(MercadoPagoService);
  private http = inject(HttpClient);
  private router = inject(Router);

  readonly mapaEl = viewChild.required<ElementRef<HTMLDivElement>>('mapaEl');
  readonly googleBtnEl = viewChild<ElementRef<HTMLDivElement>>('googleBtn');

  filialName = '';
  phone = '';
  adminPassword = '';
  adminConfirmaSenha = '';

  // Sinais (não propriedade solta): esse app roda sem Zone.js (zoneless) — um valor
  // setado dentro de um callback de biblioteca externa (Leaflet, Google Identity
  // Services, geolocalização do navegador) só atualiza a tela se for um signal. Uma
  // propriedade comum só re-renderiza quando mudada a partir de um handler ligado no
  // próprio template (ex: (input)="..."), nunca a partir de um callback de fora.
  readonly address = signal('');
  readonly adminName = signal('');
  readonly adminEmail = signal('');

  // Conta do Admin nasce com senha OU com Google — setado quando o cadastro escolhe
  // "Continuar com o Google" na seção da conta.
  readonly googleIdToken = signal<string | null>(null);
  readonly googleEmailExibido = signal('');

  // Plano do SasBarber escolhido já aqui no cadastro — fica pronto (aguardando
  // pagamento) em Configurações → Meu Plano assim que o Admin logar pela primeira vez.
  readonly planos = signal<PlanoSaas[]>([]);
  readonly planoSaasId = signal<number | null>(null);
  readonly planoSelecionado = computed(() => this.planos().find((p) => p.id === this.planoSaasId()) ?? null);

  // Só usado quando o plano escolhido é do tipo "Externa" (a barbearia já tem sistema
  // próprio de agendamento — por enquanto o cliente só é redirecionado pra essa URL).
  externalBookingUrl = '';

  // Pagamento é cobrado JÁ NO CADASTRO — nunca fica "aguardando pagamento" sem ter
  // pedido o cartão. Só o token de uso único (MP.js) sai daqui, nunca o número do cartão.
  numeroCartao = '';
  nomeCartao = '';
  mesValidadeCartao = '';
  anoValidadeCartao = '';
  cvvCartao = '';
  cpfTitularCartao = '';

  readonly latitude = signal(CENTRO_PADRAO[0]);
  readonly longitude = signal(CENTRO_PADRAO[1]);
  readonly pinDefinido = signal(false);

  readonly buscaEndereco = signal('');
  readonly resultadosBusca = signal<ResultadoBusca[]>([]);
  readonly buscando = signal(false);

  readonly salvando = signal(false);
  readonly erro = signal('');

  private mapa?: L.Map;
  private marcador?: L.Marker;

  constructor() {
    this.pagamentoService.listarPlanos().subscribe({
      next: (planos) => {
        this.planos.set(planos);
        // Pré-seleciona o Plano Completo (o mais caro/full) por padrão — a maioria de
        // quem chega até aqui quer o SasBarber por completo; dá pra trocar antes de salvar.
        if (planos.length > 0) {
          this.planoSaasId.set(planos.reduce((a, b) => (a.price > b.price ? a : b)).id);
        }
      },
    });
  }

  ngAfterViewInit(): void {
    this.mapa = L.map(this.mapaEl().nativeElement).setView(CENTRO_PADRAO, 12);

    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
      attribution: '&copy; OpenStreetMap contributors',
      maxZoom: 19,
    }).addTo(this.mapa);

    this.marcador = L.marker(CENTRO_PADRAO, { icon: criarPinIcon('#52525b'), draggable: true }).addTo(this.mapa);

    this.marcador.on('dragend', () => {
      const pos = this.marcador!.getLatLng();
      this.definirPosicao(pos.lat, pos.lng);
    });

    this.mapa.on('click', (e: L.LeafletMouseEvent) => {
      this.definirPosicao(e.latlng.lat, e.latlng.lng);
    });

    this.inicializarGoogle();
  }

  ngOnDestroy(): void {
    this.mapa?.remove();
  }

  private inicializarGoogle(): void {
    const clientId = environment.googleClientId;
    const el = this.googleBtnEl()?.nativeElement;

    if (!clientId || !el || typeof google === 'undefined') {
      return;
    }

    google.accounts.id.initialize({
      client_id: clientId,
      callback: (resposta: { credential: string }) => this.aoReceberCredencialGoogle(resposta.credential),
    });

    google.accounts.id.renderButton(el, {
      theme: 'outline',
      size: 'large',
      width: 300,
      text: 'continue_with',
    });
  }

  private aoReceberCredencialGoogle(idToken: string): void {
    const payload = this.decodificarPayloadJwt(idToken);

    this.googleIdToken.set(idToken);
    this.googleEmailExibido.set(payload?.email ?? '');
    // Só pra exibir/pré-preencher — o backend nunca confia nisso, revalida o token de novo.
    if (payload?.name) this.adminName.set(payload.name);
    if (payload?.email) this.adminEmail.set(payload.email);
    this.adminPassword = '';
    this.adminConfirmaSenha = '';
  }

  private decodificarPayloadJwt(token: string): { name?: string; email?: string } | null {
    try {
      const base64 = token.split('.')[1].replace(/-/g, '+').replace(/_/g, '/');
      const json = decodeURIComponent(
        atob(base64)
          .split('')
          .map((c) => '%' + c.charCodeAt(0).toString(16).padStart(2, '0'))
          .join(''),
      );
      return JSON.parse(json);
    } catch {
      return null;
    }
  }

  usarOutroMetodo(): void {
    this.googleIdToken.set(null);
    this.googleEmailExibido.set('');
    this.adminName.set('');
    this.adminEmail.set('');
  }

  onPhoneInput(event: Event): void {
    const input = event.target as HTMLInputElement;
    // Só dígitos, no máximo DDD (2) + 9 dígitos do número — nunca mais que isso.
    const digitos = input.value.replace(/\D+/g, '').slice(0, 11);
    this.phone = digitos;
    input.value = digitos;
  }

  private definirPosicao(lat: number, lng: number, autoPreencherEndereco = true): void {
    this.latitude.set(lat);
    this.longitude.set(lng);
    this.pinDefinido.set(true);
    this.marcador?.setLatLng([lat, lng]);

    if (autoPreencherEndereco) {
      this.buscarEnderecoReverso(lat, lng);
    }
  }

  // Clicar/arrastar o pino ou usar "minha localização" já preenche o campo Endereço
  // sozinho — quem escolhe um resultado da busca já tem o endereço certo (não precisa
  // de outra chamada, ver escolherResultado).
  private buscarEnderecoReverso(lat: number, lng: number): void {
    this.http
      .get<{ display_name?: string }>('https://nominatim.openstreetmap.org/reverse', {
        params: { format: 'json', lat: String(lat), lon: String(lng) },
      })
      .subscribe({
        next: (resultado) => {
          if (resultado?.display_name) {
            this.address.set(resultado.display_name);
          }
        },
        error: () => {
          // Silencioso — o endereço sempre pode ser digitado/ajustado manualmente.
        },
      });
  }

  usarMinhaLocalizacao(): void {
    if (!navigator.geolocation) return;

    navigator.geolocation.getCurrentPosition((pos) => {
      const { latitude, longitude } = pos.coords;
      this.definirPosicao(latitude, longitude);
      this.mapa?.setView([latitude, longitude], 15);
    });
  }

  buscarEndereco(): void {
    const consulta = this.buscaEndereco().trim();
    if (!consulta) return;

    this.buscando.set(true);
    this.http
      .get<ResultadoBusca[]>('https://nominatim.openstreetmap.org/search', {
        params: { format: 'json', q: consulta, limit: '5' },
      })
      .subscribe({
        next: (resultados) => {
          this.resultadosBusca.set(resultados);
          this.buscando.set(false);
        },
        error: () => this.buscando.set(false),
      });
  }

  escolherResultado(resultado: ResultadoBusca): void {
    const lat = parseFloat(resultado.lat);
    const lng = parseFloat(resultado.lon);
    this.definirPosicao(lat, lng, false);
    this.mapa?.setView([lat, lng], 16);
    this.resultadosBusca.set([]);
    this.buscaEndereco.set(resultado.display_name);
    this.address.set(resultado.display_name);
  }

  async salvar(): Promise<void> {
    const usandoGoogle = !!this.googleIdToken();

    if (!this.filialName || !this.address() || !this.adminName() || !this.adminEmail()) {
      this.erro.set('Preencha todos os campos obrigatórios.');
      return;
    }

    if (!usandoGoogle) {
      if (!this.adminPassword) {
        this.erro.set('Preencha todos os campos obrigatórios.');
        return;
      }

      if (this.adminPassword !== this.adminConfirmaSenha) {
        this.erro.set('As senhas não coincidem.');
        return;
      }
    }

    if (!this.pinDefinido()) {
      this.erro.set('Marque no mapa onde fica a sua barbearia.');
      return;
    }

    const plano = this.planoSelecionado();
    if (!plano) {
      this.erro.set('Escolha um plano.');
      return;
    }

    if (plano.integrationType === 'Externa' && !this.externalBookingUrl.trim()) {
      this.erro.set('Informe o link onde o cliente agenda no seu sistema.');
      return;
    }

    if (!this.numeroCartao || !this.nomeCartao || !this.mesValidadeCartao || !this.anoValidadeCartao || !this.cvvCartao || !this.cpfTitularCartao) {
      this.erro.set('Preencha os dados do cartão — o pagamento do plano é cobrado já no cadastro.');
      return;
    }

    this.salvando.set(true);
    this.erro.set('');

    try {
      // Tokeniza no navegador antes de mandar qualquer coisa pro backend — o número do
      // cartão nunca sai daqui.
      const token = await this.mercadoPagoService.criarToken({
        numero: this.numeroCartao,
        nomeTitular: this.nomeCartao,
        mesValidade: this.mesValidadeCartao,
        anoValidade: this.anoValidadeCartao,
        cvv: this.cvvCartao,
        cpfTitular: this.cpfTitularCartao,
      });

      this.filialService
        .registrar({
          filialName: this.filialName,
          address: this.address(),
          phone: this.phone || undefined,
          latitude: this.latitude(),
          longitude: this.longitude(),
          adminName: this.adminName(),
          adminEmail: this.adminEmail(),
          adminPassword: usandoGoogle ? undefined : this.adminPassword,
          googleIdToken: usandoGoogle ? this.googleIdToken()! : undefined,
          planoSaasId: plano.id,
          cardToken: token.cardToken,
          bandeira: token.bandeira,
          ultimosDigitos: token.ultimosDigitos,
          externalBookingUrl: plano.integrationType === 'Externa' ? this.externalBookingUrl.trim() : undefined,
        })
        .subscribe({
          next: () => {
            this.salvando.set(false);
            // Não existe mais tela de login própria — volta pra escolha de perfil, de
            // onde dá pra abrir o popup de "Entrar" com a conta de Admin recém-criada.
            this.router.navigate(['/autenticacao']);
          },
          error: (err) => {
            this.salvando.set(false);
            this.erro.set(err.error?.mensagem || 'Erro ao cadastrar a barbearia.');
          },
        });
    } catch (err) {
      this.salvando.set(false);
      this.erro.set(err instanceof Error ? err.message : 'Não foi possível processar o cartão.');
    }
  }
}
