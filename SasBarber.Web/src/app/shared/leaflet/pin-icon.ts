import * as L from 'leaflet';

// Os PNGs padrão de marker do Leaflet quebram sob bundlers esbuild (o pacote resolve
// o caminho via import.meta.url, que o Angular não reescreve). Em vez de lutar com o
// asset path, geramos um pin em SVG inline com uma tesourinha dentro — fica claro que
// é uma barbearia no mapa, não um marcador genérico.
export function criarPinIcon(cor: string): L.DivIcon {
  const svg = `
    <svg width="40" height="52" viewBox="0 0 24 32" xmlns="http://www.w3.org/2000/svg">
      <path
        d="M12 31s9-10.5 9-18a9 9 0 1 0-18 0c0 7.5 9 18 9 18Z"
        fill="${cor}"
        stroke="#ffffff"
        stroke-width="1.5"
      />
      <circle cx="12" cy="13" r="7.5" fill="#ffffff" />
      <g transform="translate(12 13)" stroke="${cor}" stroke-width="1.3" fill="none" stroke-linecap="round" stroke-linejoin="round">
        <circle cx="-4.3" cy="-3" r="1.7" />
        <circle cx="-4.3" cy="3" r="1.7" />
        <path d="M-2.9 -1.9 5 0 M-2.9 1.9 5 0" />
      </g>
    </svg>
  `;

  return L.divIcon({
    html: svg,
    className: 'pin-icon-sasbarber',
    iconSize: [40, 52],
    iconAnchor: [20, 52],
    popupAnchor: [0, -48],
  });
}
