// Distância em linha reta entre dois pontos (fórmula de haversine), em km.
// Usado só para ordenar/exibir a lista de barbearias por proximidade — não é
// distância de rota real.
export function calcularDistanciaKm(lat1: number, lon1: number, lat2: number, lon2: number): number {
  const raioTerraKm = 6371;
  const dLat = toRad(lat2 - lat1);
  const dLon = toRad(lon2 - lon1);

  const a =
    Math.sin(dLat / 2) ** 2 + Math.cos(toRad(lat1)) * Math.cos(toRad(lat2)) * Math.sin(dLon / 2) ** 2;
  const c = 2 * Math.atan2(Math.sqrt(a), Math.sqrt(1 - a));

  return raioTerraKm * c;
}

function toRad(graus: number): number {
  return (graus * Math.PI) / 180;
}
