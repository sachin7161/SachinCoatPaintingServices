export type ProjectStatus =
  | 'Pending'
  | 'In Progress'
  | 'Completed'
  | 'On Hold'
  | 'Cancelled';

export interface Project {
  projectId: number;
  clientId: number;
  serviceId: number;
  locationId: number;
  projectName: string;
  imageUrl: string | null;
  description: string | null;
  startDate: string | null;
  endDate: string | null;
  status: ProjectStatus;
  estimatedAmount: number | null;
  finalAmount: number | null;
  isActive: boolean;
  isDeleted: boolean;
  createdAt: string;
  updatedAt: string | null;
}

export interface ProjectRequest {
  clientId: number;
  serviceId: number;
  locationId: number;
  projectName: string;
  description: string | null;
  startDate: string | null;
  endDate: string | null;
  status: ProjectStatus;
  estimatedAmount: number | null;
  finalAmount: number | null;
}

export interface ProjectMedia {
  projectMediaId: number;
  projectId: number;
  mediaFileId: number;
  mediaType: string | null;
  caption: string | null;
  displayOrder: number;
  isFeatured: boolean;
  isDeleted: boolean;
  fileUrl: string;
  fileName: string;
}

export interface MediaFile {
  mediaFileId: number;
  fileName: string;
  fileUrl: string;
  fileType: string;
  fileSize: number;
}