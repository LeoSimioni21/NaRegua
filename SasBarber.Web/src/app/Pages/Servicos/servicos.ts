import { Component, inject, signal } from '@angular/core';
import { CurrencyPipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { ServiceOfferService } from '../../core/services/service-offer.service';
import { ServiceOffer, ServiceOfferRequest } from '../../core/models/service-offer.model';
import { IconComponent } from '../../shared/icon/icon';

const FORM_VAZIO: ServiceOfferRequest = {
  name: '',
  description: '',
  price: 0,
  durationInMinutes: 30,
  isActive: true,
};

@Component({
  selector: 'app-servicos',
  standalone: true,
  imports: [FormsModule, RouterLink, CurrencyPipe, IconComponent],
  templateUrl: './servicos.html',
  styleUrl: './servicos.scss',
})
export class ServicosComponent {
  private serviceOfferService = inject(ServiceOfferService);

  readonly carregando = signal(true);
  readonly erro = signal(false);
  readonly servicos = signal<ServiceOffer[]>([]);

  readonly modalAberto = signal(false);
  readonly editandoId = signal<number | null>(null);
  readonly salvando = signal(false);
  readonly erroModal = signal('');

  form: ServiceOfferRequest = { ...FORM_VAZIO };

  constructor() {
    this.carregar();
  }

  carregar(): void {
    this.carregando.set(true);
    this.erro.set(false);
    this.serviceOfferService.list().subscribe({
      next: (res) => {
        this.servicos.set(res);
        this.carregando.set(false);
      },
      error: () => {
        this.erro.set(true);
        this.carregando.set(false);
      },
    });
  }

  abrirNovo(): void {
    this.editandoId.set(null);
    this.form = { ...FORM_VAZIO };
    this.erroModal.set('');
    this.modalAberto.set(true);
  }

  abrirEdicao(item: ServiceOffer): void {
    this.editandoId.set(item.id);
    this.form = {
      name: item.name,
      description: item.description ?? '',
      price: item.price,
      durationInMinutes: item.durationInMinutes,
      isActive: item.isActive,
    };
    this.erroModal.set('');
    this.modalAberto.set(true);
  }

  fecharModal(): void {
    this.modalAberto.set(false);
  }

  salvar(): void {
    if (!this.form.name || this.form.price <= 0 || this.form.durationInMinutes <= 0) {
      this.erroModal.set('Preencha nome, preço e duração corretamente.');
      return;
    }

    this.salvando.set(true);
    this.erroModal.set('');
    const id = this.editandoId();
    const request$ = id
      ? this.serviceOfferService.update(id, this.form)
      : this.serviceOfferService.create(this.form);

    request$.subscribe({
      next: () => {
        this.salvando.set(false);
        this.modalAberto.set(false);
        this.carregar();
      },
      error: (err) => {
        this.salvando.set(false);
        this.erroModal.set(err.error?.mensagem || 'Erro ao salvar serviço.');
      },
    });
  }

  excluir(item: ServiceOffer): void {
    if (!confirm(`Remover o serviço "${item.name}"?`)) return;
    this.serviceOfferService.delete(item.id).subscribe({ next: () => this.carregar() });
  }
}
