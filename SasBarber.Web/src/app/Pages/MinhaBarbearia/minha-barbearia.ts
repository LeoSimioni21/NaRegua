import { AfterViewInit, Component, ElementRef, OnDestroy, inject, signal, viewChild } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { RouterLink } from '@angular/router';
import * as L from 'leaflet';
import { AuthService } from '../../core/services/auth.service';
import { FilialService } from '../../core/services/filial.service';
import { FilialDetail } from '../../core/models/filial.model';
import { IconComponent } from '../../shared/icon/icon';
import { criarPinIcon } from '../../shared/leaflet/pin-icon';

interface ResultadoBusca {
  display_name: string;
  lat: string;
  lon: string;
}

@Component({
  selector: 'app-minha-barbearia',
  standalone: true,
  imports: [FormsModule, RouterLink, IconComponent],
  templateUrl: './minha-barbearia.html',
  styleUrl: './minha-barbearia.scss',
})
export class MinhaBarbeariaComponent implements AfterViewInit, OnDestroy {
  private authService = inject(AuthService);
  private filialService = inject(FilialService);
  private http = inject(HttpClient);

  readonly mapaEl = viewChild.required<ElementRef<HTMLDivElement>>('mapaEl');

  readonly carregando = signal(true);
  readonly erro = signal(false);
  readonly filial = signal<FilialDetail | null>(null);

  name = '';
  // Sinal (não propriedade solta): esse app roda sem Zone.js — um valor setado dentro de
  // um callback de biblioteca externa (Leaflet, reverse-geocode) só atualiza a tela se for
  // um signal, nunca uma propriedade comum (ver o mesmo problema já resolvido em
  // CadastrarBarbearia).
  readonly address = signal('');
  phone = '';

  readonly latitude = signal(0);
  readonly longitude = signal(0);

  readonly buscaEndereco = signal('');
  readonly resultadosBusca = signal<ResultadoBusca[]>([]);
  readonly buscando = signal(false);

  readonly salvando = signal(false);
  readonly salvo = signal(false);
  readonly erroSalvar = signal('');

  private mapa?: L.Map;
  private marcador?: L.Marker;
  private mapaPronto = false;

  constructor() {
    this.carregar();
  }

  private carregar(): void {
    const filialId = this.authService.currentUser()?.filialId;
    if (!filialId) {
      this.erro.set(true);
      this.carregando.set(false);
      return;
    }

    this.filialService.getById(filialId).subscribe({
      next: (f) => {
        this.filial.set(f);
        this.name = f.name;
        this.address.set(f.address);
        this.phone = f.phone ?? '';
        this.latitude.set(f.latitude);
        this.longitude.set(f.longitude);
        this.carregando.set(false);
        this.posicionarMapaSePronto();
      },
      error: () => {
        this.erro.set(true);
        this.carregando.set(false);
      },
    });
  }

  ngAfterViewInit(): void {
    this.mapa = L.map(this.mapaEl().nativeElement).setView([this.latitude(), this.longitude()], 12);

    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
      attribution: '&copy; OpenStreetMap contributors',
      maxZoom: 19,
    }).addTo(this.mapa);

    this.marcador = L.marker([this.latitude(), this.longitude()], { icon: criarPinIcon('#52525b'), draggable: true }).addTo(this.mapa);

    this.marcador.on('dragend', () => {
      const pos = this.marcador!.getLatLng();
      this.definirPosicao(pos.lat, pos.lng);
    });

    this.mapa.on('click', (e: L.LeafletMouseEvent) => {
      this.definirPosicao(e.latlng.lat, e.latlng.lng);
    });

    this.mapaPronto = true;
    this.posicionarMapaSePronto();
  }

  ngOnDestroy(): void {
    this.mapa?.remove();
  }

  // O mapa e os dados da filial carregam em paralelo (um via ngAfterViewInit, outro via
  // HTTP) — só centraliza o pino na posição real quando os dois já estiverem prontos.
  private posicionarMapaSePronto(): void {
    if (!this.mapaPronto || !this.filial()) return;
    this.mapa?.setView([this.latitude(), this.longitude()], 15);
    this.marcador?.setLatLng([this.latitude(), this.longitude()]);
  }

  private definirPosicao(lat: number, lng: number, autoPreencherEndereco = true): void {
    this.latitude.set(lat);
    this.longitude.set(lng);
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

  salvar(): void {
    const filialAtual = this.filial();
    if (!filialAtual) return;

    if (!this.name || !this.address()) {
      this.erroSalvar.set('Preencha nome e endereço.');
      return;
    }

    this.salvando.set(true);
    this.salvo.set(false);
    this.erroSalvar.set('');

    this.filialService
      .atualizar(filialAtual.id, {
        name: this.name,
        address: this.address(),
        phone: this.phone || undefined,
        latitude: this.latitude(),
        longitude: this.longitude(),
        isActive: true,
        // Nunca editável por aqui — só muda pela assinatura de plano (/plano-saas).
        integrationType: filialAtual.integrationType,
        externalBookingUrl: filialAtual.externalBookingUrl,
      })
      .subscribe({
        next: () => {
          this.salvando.set(false);
          this.salvo.set(true);
        },
        error: (err) => {
          this.salvando.set(false);
          this.erroSalvar.set(err.error?.mensagem || 'Erro ao salvar.');
        },
      });
  }
}
