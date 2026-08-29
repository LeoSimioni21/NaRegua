import { Component, input } from '@angular/core';

export type IconName =
  | 'dashboard'
  | 'calendar'
  | 'scissors'
  | 'user-check'
  | 'users'
  | 'settings'
  | 'chevron-down'
  | 'chevron-left'
  | 'chevron-right'
  | 'log-out'
  | 'plus'
  | 'edit'
  | 'trash'
  | 'wallet'
  | 'trending-up'
  | 'cloud-off'
  | 'inbox'
  | 'search-x'
  | 'menu'
  | 'x'
  | 'map-pin'
  | 'store'
  | 'user'
  | 'clock'
  | 'dollar-sign'
  | 'check-circle'
  | 'circle'
  | 'user-plus'
  | 'x-circle'
  | 'refresh-cw';

@Component({
  selector: 'app-icon',
  standalone: true,
  template: `
    <svg
      [attr.width]="size()"
      [attr.height]="size()"
      viewBox="0 0 24 24"
      fill="none"
      stroke="currentColor"
      stroke-width="1.75"
      stroke-linecap="round"
      stroke-linejoin="round"
      aria-hidden="true"
    >
      @switch (name()) {
        @case ('dashboard') {
          <rect x="4" y="12" width="4" height="8" rx="1" />
          <rect x="10" y="7" width="4" height="13" rx="1" />
          <rect x="16" y="3" width="4" height="17" rx="1" />
        }
        @case ('calendar') {
          <rect x="3" y="4.5" width="18" height="16" rx="2" />
          <path d="M3 9.5h18" />
          <path d="M8 2.5v4M16 2.5v4" />
        }
        @case ('scissors') {
          <circle cx="6" cy="6" r="2.5" />
          <circle cx="6" cy="18" r="2.5" />
          <path d="M8.5 8 20 20M20 4 8.5 16" />
        }
        @case ('user-check') {
          <circle cx="9" cy="8" r="3.5" />
          <path d="M3 20c0-3.5 2.7-6 6-6s6 2.5 6 6" />
          <path d="M16 11l1.7 1.7L21 9" />
        }
        @case ('users') {
          <circle cx="8.5" cy="8" r="3.3" />
          <path d="M2.5 19.5c0-3.3 2.6-5.8 6-5.8s6 2.5 6 5.8" />
          <path d="M15.5 5a3.3 3.3 0 0 1 0 6.4" />
          <path d="M17.5 14.2c2.6.4 4 2.4 4 5.3" />
        }
        @case ('settings') {
          <circle cx="12" cy="12" r="3" />
          <path
            d="M19.4 13.5a1.7 1.7 0 0 0 .34 1.87l.06.06a2 2 0 1 1-2.83 2.83l-.06-.06a1.7 1.7 0 0 0-1.87-.34 1.7 1.7 0 0 0-1.04 1.56V19.6a2 2 0 1 1-4 0v-.09A1.7 1.7 0 0 0 8.94 18a1.7 1.7 0 0 0-1.87.34l-.06.06a2 2 0 1 1-2.83-2.83l.06-.06A1.7 1.7 0 0 0 4.5 13.5a1.7 1.7 0 0 0-1.56-1.04H2.85a2 2 0 1 1 0-4h.09A1.7 1.7 0 0 0 4.5 7.4a1.7 1.7 0 0 0-.34-1.87l-.06-.06A2 2 0 1 1 6.93 2.6l.06.06A1.7 1.7 0 0 0 8.86 3a1.7 1.7 0 0 0 1.04-1.56V1.35a2 2 0 1 1 4 0v.09A1.7 1.7 0 0 0 15 3a1.7 1.7 0 0 0 1.87-.34l.06-.06a2 2 0 1 1 2.83 2.83l-.06.06A1.7 1.7 0 0 0 19.5 7.4c.15.63.71 1.07 1.35 1.06h.09a2 2 0 1 1 0 4h-.09a1.7 1.7 0 0 0-1.45 1.04Z"
          />
        }
        @case ('chevron-down') {
          <path d="M6 9l6 6 6-6" />
        }
        @case ('chevron-left') {
          <path d="M15 6l-6 6 6 6" />
        }
        @case ('chevron-right') {
          <path d="M9 6l6 6-6 6" />
        }
        @case ('log-out') {
          <path d="M9 21H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h4" />
          <path d="M16 17l5-5-5-5" />
          <path d="M21 12H9" />
        }
        @case ('plus') {
          <path d="M12 5v14M5 12h14" />
        }
        @case ('edit') {
          <path d="M12 20h9" />
          <path d="M16.5 3.5a2.1 2.1 0 0 1 3 3L7 19l-4 1 1-4Z" />
        }
        @case ('trash') {
          <path d="M4 7h16" />
          <path d="M10 11v6M14 11v6" />
          <path d="M6 7l1 13a2 2 0 0 0 2 2h6a2 2 0 0 0 2-2l1-13" />
          <path d="M9 7V4.5A1.5 1.5 0 0 1 10.5 3h3A1.5 1.5 0 0 1 15 4.5V7" />
        }
        @case ('wallet') {
          <path d="M3 7.5A2.5 2.5 0 0 1 5.5 5h11A2.5 2.5 0 0 1 19 7.5V8H5.5A2.5 2.5 0 0 1 3 5.5" />
          <rect x="3" y="8" width="18" height="11" rx="2" />
          <circle cx="16" cy="13.5" r="1.4" />
        }
        @case ('trending-up') {
          <path d="M3 17l6-6 4 4 7-8" />
          <path d="M15 6h5v5" />
        }
        @case ('cloud-off') {
          <path
            d="M6.5 18a4 4 0 0 1-1-7.87 5.5 5.5 0 0 1 9.9-4.02M18.4 8.68A4.5 4.5 0 0 1 18 18H8.5"
          />
          <path d="M3 3l18 18" />
        }
        @case ('inbox') {
          <path d="M3 12h4.5l1.5 3h6l1.5-3H21" />
          <path d="M5.4 5.2A2 2 0 0 1 7.3 4h9.4a2 2 0 0 1 1.9 1.2L21 12v6a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2v-6Z" />
        }
        @case ('search-x') {
          <circle cx="10.5" cy="10.5" r="6.5" />
          <path d="M8.5 8.5l4 4M12.5 8.5l-4 4" />
          <path d="M20 20l-3.9-3.9" />
        }
        @case ('menu') {
          <path d="M3 6h18M3 12h18M3 18h18" />
        }
        @case ('x') {
          <path d="M18 6 6 18M6 6l12 12" />
        }
        @case ('map-pin') {
          <path d="M12 21s7-6.5 7-12a7 7 0 1 0-14 0c0 5.5 7 12 7 12Z" />
          <circle cx="12" cy="9" r="2.5" />
        }
        @case ('store') {
          <path d="M3 9.5 4.5 4h15L21 9.5" />
          <path d="M3 9.5a2.5 2.5 0 0 0 5 0 2.5 2.5 0 0 0 5 0 2.5 2.5 0 0 0 5 0 2.5 2.5 0 0 0 5 0" />
          <path d="M5 9.5V20h14V9.5" />
          <path d="M10 20v-6h4v6" />
        }
        @case ('user') {
          <circle cx="12" cy="8" r="4" />
          <path d="M4 20c0-4 3.6-7 8-7s8 3 8 7" />
        }
        @case ('clock') {
          <circle cx="12" cy="12" r="9" />
          <path d="M12 7v5l3.5 2" />
        }
        @case ('dollar-sign') {
          <path d="M12 2v20" />
          <path d="M16.5 6.5a3.5 3.5 0 0 0-3.5-2h-1a3.25 3.25 0 0 0 0 6.5h1a3.25 3.25 0 0 1 0 6.5h-1a3.5 3.5 0 0 1-3.5-2" />
        }
        @case ('check-circle') {
          <circle cx="12" cy="12" r="9" />
          <path d="M8 12.5l2.5 2.5L16 9.5" />
        }
        @case ('circle') {
          <circle cx="12" cy="12" r="5" fill="currentColor" stroke="none" />
        }
        @case ('user-plus') {
          <circle cx="9" cy="8" r="3.5" />
          <path d="M2.5 20c0-3.5 2.9-6 6.5-6s6.5 2.5 6.5 6" />
          <path d="M18.5 8v6M21.5 11h-6" />
        }
        @case ('x-circle') {
          <circle cx="12" cy="12" r="9" />
          <path d="M9 9l6 6M15 9l-6 6" />
        }
        @case ('refresh-cw') {
          <path d="M3 12a9 9 0 0 1 15.3-6.4L21 8" />
          <path d="M21 3v5h-5" />
          <path d="M21 12a9 9 0 0 1-15.3 6.4L3 16" />
          <path d="M3 21v-5h5" />
        }
      }
    </svg>
  `,
})
export class IconComponent {
  readonly name = input.required<IconName>();
  readonly size = input(20);
}
