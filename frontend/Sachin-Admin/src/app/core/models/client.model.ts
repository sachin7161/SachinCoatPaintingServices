export interface Client {
  clientId: number;
  fullName: string;
  phone: string;
  email?: string | null;
  locationId?: number | null;
  notes?: string | null;
  isActive: boolean;
  isDeleted: boolean;
  createdAt: string;
  updatedAt?: string | null;
}