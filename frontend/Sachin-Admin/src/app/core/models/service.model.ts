export interface Service {
  serviceId: number;
  serviceName: string;
  description?: string | null;
  isActive: boolean;
  isDeleted: boolean;
  createdAt: string;
  updatedAt?: string | null;
}