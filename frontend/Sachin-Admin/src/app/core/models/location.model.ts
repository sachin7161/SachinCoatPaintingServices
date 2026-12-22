export interface Location {
  locationId: number;
  addressLine: string;
  cityId: number;
  areaId?: number | null;
  pincodeId?: number | null;
  latitude?: number | null;
  longitude?: number | null;
  googleMapsUrl?: string | null;
  locationAccuracy?: number | null;
  createdAt: string;
  updatedAt?: string | null;
}