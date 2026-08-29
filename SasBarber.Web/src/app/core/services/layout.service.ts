import { Injectable, signal } from '@angular/core';

const DESKTOP_BREAKPOINT = 1024;

@Injectable({ providedIn: 'root' })
export class LayoutService {
  private readonly sidebarOpenSignal = signal(this.getDefaultOpenState());
  readonly sidebarOpen = this.sidebarOpenSignal.asReadonly();

  toggleSidebar(): void {
    this.sidebarOpenSignal.update((v) => !v);
  }

  openSidebar(): void {
    this.sidebarOpenSignal.set(true);
  }

  closeSidebar(): void {
    this.sidebarOpenSignal.set(false);
  }

  isDesktopViewport(): boolean {
    return typeof window !== 'undefined' && window.innerWidth >= DESKTOP_BREAKPOINT;
  }

  private getDefaultOpenState(): boolean {
    return typeof window === 'undefined' || window.innerWidth >= DESKTOP_BREAKPOINT;
  }
}
