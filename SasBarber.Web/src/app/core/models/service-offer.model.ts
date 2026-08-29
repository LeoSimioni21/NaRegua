export interface ServiceOffer {
  id: number;
  name: string;
  description?: string;
  price: number;
  durationInMinutes: number;
  isActive: boolean;
  filialId: number;
}

export interface ServiceOfferRequest {
  name: string;
  description?: string;
  price: number;
  durationInMinutes: number;
  isActive: boolean;
}
