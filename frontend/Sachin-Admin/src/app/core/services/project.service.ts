import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { MediaFile, Project, ProjectMedia, ProjectRequest } from '../models/project.model';
import { Client } from '../models/client.model';
import { Service } from '../models/service.model';
import { Location } from '../models/location.model';

@Injectable({ providedIn: 'root' })
export class ProjectService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = environment.apiUrl.replace(/\/+$/, '');

  getProjects(): Observable<Project[]> {
    return this.http.get<Project[]>(`${this.apiUrl}/Project`);
  }

  getClients(): Observable<Client[]> {
    return this.http.get<Client[]>(`${this.apiUrl}/Client`);
  }

  getServices(): Observable<Service[]> {
    return this.http.get<Service[]>(`${this.apiUrl}/Service`);
  }

  getLocations(): Observable<Location[]> {
    return this.http.get<Location[]>(`${this.apiUrl}/Location`);
  }

  addProject(request: ProjectRequest): Observable<Project> {
    return this.http.post<Project>(`${this.apiUrl}/Project`, request);
  }

  updateProject(projectId: number, request: ProjectRequest): Observable<Project> {
    return this.http.put<Project>(`${this.apiUrl}/Project/${projectId}`, request);
  }

  updateProjectImage(projectId: number, file: File): Observable<Project> {
    const form = new FormData();
    form.append('image', file, file.name);
    return this.http.put<Project>(`${this.apiUrl}/Project/${projectId}/image`, form);
  }

  deleteProject(projectId: number): Observable<unknown> {
    return this.http.delete(`${this.apiUrl}/Project/${projectId}`);
  }

  getProjectMedia(projectId: number): Observable<ProjectMedia[]> {
    return this.http.get<ProjectMedia[]>(`${this.apiUrl}/ProjectMedia/project/${projectId}`);
  }

  uploadMedia(file: File): Observable<MediaFile> {
    const form = new FormData();
    form.append('File', file, file.name);
    return this.http.post<MediaFile>(`${this.apiUrl}/MediaFile`, form);
  }

  replaceMedia(mediaFileId: number, file: File): Observable<unknown> {
    const form = new FormData();
    form.append('File', file, file.name);
    return this.http.put(`${this.apiUrl}/MediaFile/${mediaFileId}`, form);
  }

  attachMedia(projectId: number, mediaFileId: number, mediaType: string): Observable<ProjectMedia> {
    return this.http.post<ProjectMedia>(`${this.apiUrl}/ProjectMedia`, {
      projectId,
      mediaFileId,
      mediaType,
      caption: null,
      displayOrder: 0,
      isFeatured: false
    });
  }

  deleteProjectMedia(projectMediaId: number): Observable<unknown> {
    return this.http.delete(`${this.apiUrl}/ProjectMedia/${projectMediaId}`);
  }
}
