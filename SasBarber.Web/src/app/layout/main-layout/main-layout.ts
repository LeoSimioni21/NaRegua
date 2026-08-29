import { Component, HostListener, inject } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { SidebarComponent } from '../sidebar/sidebar';
import { TopbarComponent } from '../topbar/topbar';
import { LayoutService } from '../../core/services/layout.service';

// Distância (em px) a partir da borda esquerda da tela que ainda conta como
// "puxar a partir da beirada" — evita brigar com o scroll horizontal de tabelas.
const EDGE_ZONE_PX = 32;
const SWIPE_THRESHOLD_PX = 60;

@Component({
  selector: 'app-main-layout',
  standalone: true,
  imports: [RouterOutlet, SidebarComponent, TopbarComponent],
  templateUrl: './main-layout.html',
  styleUrl: './main-layout.scss',
})
export class MainLayoutComponent {
  protected readonly layoutService = inject(LayoutService);

  private touchStartX = 0;
  private touchStartY = 0;
  private trackingEdgeSwipe = false;

  @HostListener('touchstart', ['$event'])
  onTouchStart(event: TouchEvent): void {
    const touch = event.touches[0];
    this.touchStartX = touch.clientX;
    this.touchStartY = touch.clientY;

    // Só acompanha o gesto se: (a) a sidebar já está aberta (arrastar pra
    // fechar em qualquer lugar do drawer/backdrop), ou (b) o toque começou
    // bem na beirada esquerda da tela (arrastar pra abrir).
    this.trackingEdgeSwipe = this.layoutService.sidebarOpen() || touch.clientX <= EDGE_ZONE_PX;
  }

  @HostListener('touchend', ['$event'])
  onTouchEnd(event: TouchEvent): void {
    if (!this.trackingEdgeSwipe || this.layoutService.isDesktopViewport()) {
      this.trackingEdgeSwipe = false;
      return;
    }

    const touch = event.changedTouches[0];
    const deltaX = touch.clientX - this.touchStartX;
    const deltaY = touch.clientY - this.touchStartY;

    // Ignora gestos majoritariamente verticais (usuário só rolando a página).
    if (Math.abs(deltaX) > Math.abs(deltaY)) {
      if (deltaX > SWIPE_THRESHOLD_PX && !this.layoutService.sidebarOpen()) {
        this.layoutService.openSidebar();
      } else if (deltaX < -SWIPE_THRESHOLD_PX && this.layoutService.sidebarOpen()) {
        this.layoutService.closeSidebar();
      }
    }

    this.trackingEdgeSwipe = false;
  }

  closeSidebar(): void {
    this.layoutService.closeSidebar();
  }
}
