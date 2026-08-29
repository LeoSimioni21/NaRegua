import { AfterViewInit, Component, ElementRef, OnDestroy, computed, inject, signal, viewChild } from '@angular/core';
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

const CENTRO_PADRAO: L.LatLngTuple = [-23.5505, -46.6333];

interface ResultadoBusca {
  display_name: string;
  lat: string;
  lon: string;
}

// Mesma tela de localização + escolha de plano + pagamento de CadastrarBarbeariaComponent,
// só que pra um Admin JÁ LOGADO adicionando mais uma barbearia à própria conta (rede de
// barbearias) — sem a etapa de conta (nome/e-mail/senha/Google), que não faz sentido aqui.
@Component({
  selector: 'app-adicionar-barbearia',
  standalone: true,
  imports: [FormsModule, RouterLink, IconComponent],
  templateUrl: './adicionar-barbearia.html',
  styleUrl: './adicionar-barbearia.scss',
})
export class AdicionarBarbeariaComponent implements AfterViewInit, OnDestroy {
  private filialService = inject(FilialService);
  private pagamentoService = inject(PagamentoService);
  private mercadoPagoService = inject(MercadoPagoService);
  private http = inject(HttpClient);
  private router = inject(Router);

  readonly mapaEl = viewChild.required<ElementRef<HTMLDivElement>>('mapaEl');

  filialName = '';
  phone = '';
  externalBookingUrl = '';

  // Sinal (não propriedade solta): esse app roda sem Zone.js — um valor setado dentro de um
  // callback de biblioteca externa (Leaflet, reverse-geocode) só atualiza a tela se for um
  // signal (ver o mesmo problema já resolvido em CadastrarBarbearia/MinhaBarbearia).
  readonly address = signal('');

  readonly planos = signal<PlanoSaas[]>([]);
  readonly planoSaasId = signal<number | null>(null);
  readonly planoSelecionado = computed(() => this.planos().find((p) => p.id === this.planoSaasId()) ?? null);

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
  }

  ngOnDestroy(): void {
    this.mapa?.remove();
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
        error: () => {},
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
    if (!this.filialName || !this.address()) {
      this.erro.set('Preencha todos os campos obrigatórios.');
      return;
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
      const token = await this.mercadoPagoService.criarToken({
        numero: this.numeroCartao,
        nomeTitular: this.nomeCartao,
        mesValidade: this.mesValidadeCartao,
        anoValidade: this.anoValidadeCartao,
        cvv: this.cvvCartao,
        cpfTitular: this.cpfTitularCartao,
      });

      this.filialService
        .adicionar({
          filialName: this.filialName,
          address: this.address(),
          phone: this.phone || undefined,
          latitude: this.latitude(),
          longitude: this.longitude(),
          planoSaasId: plano.id,
          cardToken: token.cardToken,
          bandeira: token.bandeira,
          ultimosDigitos: token.ultimosDigitos,
          externalBookingUrl: plano.integrationType === 'Externa' ? this.externalBookingUrl.trim() : undefined,
        })
        .subscribe({
          next: () => {
            this.salvando.set(false);
            // Volta pro dashboard — o Admin ainda está na filial ativa de antes; se quiser
            // já gerenciar a nova, troca pelo seletor no topo (ela já aparece lá).
            this.router.navigate(['/dashboard']);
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
