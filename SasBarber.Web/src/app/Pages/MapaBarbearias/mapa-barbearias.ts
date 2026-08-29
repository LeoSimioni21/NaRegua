import { AfterViewInit, Component, OnDestroy, computed, inject, signal, viewChild, ElementRef } from '@angular/core';
import { DecimalPipe } from '@angular/common';
import { Router, RouterLink } from '@angular/router';
import * as L from 'leaflet';
import { FilialService } from '../../core/services/filial.service';
import { FilialMapa } from '../../core/models/filial.model';
import { calcularDistanciaKm } from '../../core/utils/distancia';
import { criarPinIcon } from '../../shared/leaflet/pin-icon';
import { IconComponent } from '../../shared/icon/icon';
import { AuthService } from '../../core/services/auth.service';
import { AuthModalComponent } from '../../shared/auth-modal/auth-modal';
import { homeRouteForRole } from '../../core/utils/home-route';

const CENTRO_PADRAO: L.LatLngTuple = [-23.5505, -46.6333]; // São Paulo, usado se a geolocalização falhar
const ZOOM_PADRAO = 12;

interface FilialComDistancia extends FilialMapa {
  distanciaKm: number | null;
}

@Component({
  selector: 'app-mapa-barbearias',
  standalone: true,
  imports: [RouterLink, IconComponent, DecimalPipe, AuthModalComponent],
  templateUrl: './mapa-barbearias.html',
  styleUrl: './mapa-barbearias.scss',
})
export class MapaBarbeariasComponent implements AfterViewInit, OnDestroy {
  private filialService = inject(FilialService);
  private router = inject(Router);
  readonly authService = inject(AuthService);

  readonly mostrarAuthModal = signal(false);

  readonly mapaEl = viewChild.required<ElementRef<HTMLDivElement>>('mapaEl');

  readonly carregando = signal(true);
  readonly erro = signal(false);
  readonly filiais = signal<FilialMapa[]>([]);
  readonly posicaoUsuario = signal<{ lat: number; lng: number } | null>(null);
  readonly geolocalizacaoNegada = signal(false);

  readonly filiaisOrdenadas = computed<FilialComDistancia[]>(() => {
    const pos = this.posicaoUsuario();
    const lista = this.filiais().map((f) => ({
      ...f,
      distanciaKm: pos ? calcularDistanciaKm(pos.lat, pos.lng, f.latitude, f.longitude) : null,
    }));

    if (pos) {
      lista.sort((a, b) => (a.distanciaKm ?? 0) - (b.distanciaKm ?? 0));
    } else {
      lista.sort((a, b) => a.name.localeCompare(b.name));
    }

    return lista;
  });

  private mapa?: L.Map;
  private marcadores = new Map<number, L.Marker>();
  private marcadorUsuario?: L.Marker;

  ngAfterViewInit(): void {
    this.mapa = L.map(this.mapaEl().nativeElement).setView(CENTRO_PADRAO, ZOOM_PADRAO);

    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
      attribution: '&copy; OpenStreetMap contributors',
      maxZoom: 19,
    }).addTo(this.mapa);

    this.carregarFiliais();
    this.buscarLocalizacao();
  }

  ngOnDestroy(): void {
    this.mapa?.remove();
  }

  private carregarFiliais(): void {
    this.carregando.set(true);
    this.erro.set(false);
    this.filialService.listMapa().subscribe({
      next: (lista) => {
        this.filiais.set(lista);
        this.carregando.set(false);
        this.desenharMarcadores(lista);
      },
      error: () => {
        this.erro.set(true);
        this.carregando.set(false);
      },
    });
  }

  private desenharMarcadores(filiais: FilialMapa[]): void {
    if (!this.mapa) return;

    const icone = criarPinIcon('#52525b');

    for (const filial of filiais) {
      const marker = L.marker([filial.latitude, filial.longitude], { icon: icone })
        .addTo(this.mapa)
        .bindPopup(
          `<strong>${escapeHtml(filial.name)}</strong><br>${escapeHtml(filial.address)}<br>` +
            `<a href="/barbearia/${filial.id}" data-filial-id="${filial.id}">Ver barbearia →</a>`,
        );

      marker.on('click', () => this.centralizarEm(filial));
      this.marcadores.set(filial.id, marker);
    }
  }

  readonly buscandoLocalizacao = signal(false);

  private buscarLocalizacao(): void {
    if (!navigator.geolocation) {
      this.geolocalizacaoNegada.set(true);
      return;
    }

    this.buscandoLocalizacao.set(true);
    navigator.geolocation.getCurrentPosition(
      (pos) => {
        const lat = pos.coords.latitude;
        const lng = pos.coords.longitude;
        this.posicaoUsuario.set({ lat, lng });
        this.geolocalizacaoNegada.set(false);
        this.buscandoLocalizacao.set(false);
        this.centralizarNaMinhaLocalizacao(lat, lng, ZOOM_PADRAO);
      },
      () => {
        this.geolocalizacaoNegada.set(true);
        this.buscandoLocalizacao.set(false);
      },
    );
  }

  private centralizarNaMinhaLocalizacao(lat: number, lng: number, zoom: number): void {
    if (!this.mapa) return;

    this.mapa.setView([lat, lng], zoom);

    if (this.marcadorUsuario) {
      this.marcadorUsuario.setLatLng([lat, lng]);
    } else {
      const iconeUsuario = criarPinIcon('#3f51b5');
      this.marcadorUsuario = L.marker([lat, lng], { icon: iconeUsuario })
        .addTo(this.mapa)
        .bindPopup('Você está aqui');
    }
  }

  // Botão flutuante "voltar pra minha localização" — reaproveita a posição já obtida
  // (pan+zoom instantâneo); se a geolocalização nunca funcionou (negada/indisponível),
  // tenta pedir de novo.
  voltarParaMinhaLocalizacao(): void {
    const pos = this.posicaoUsuario();
    if (pos) {
      this.centralizarNaMinhaLocalizacao(pos.lat, pos.lng, 15);
    } else {
      this.buscarLocalizacao();
    }
  }

  centralizarEm(filial: FilialMapa): void {
    this.mapa?.setView([filial.latitude, filial.longitude], 15);
    this.marcadores.get(filial.id)?.openPopup();
  }

  abrirBarbearia(filial: FilialMapa): void {
    this.router.navigate(['/barbearia', filial.id]);
  }

  abrirLogin(): void {
    this.mostrarAuthModal.set(true);
  }

  irParaPainel(): void {
    const usuario = this.authService.currentUser();
    this.router.navigate([homeRouteForRole(usuario?.role, usuario?.filialIntegrationType)]);
  }

  aoAutenticar(): void {
    this.mostrarAuthModal.set(false);
    this.irParaPainel();
  }
}

function escapeHtml(valor: string): string {
  const div = document.createElement('div');
  div.textContent = valor;
  return div.innerHTML;
}
