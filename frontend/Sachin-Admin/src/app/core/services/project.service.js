import { __decorate } from "tslib";
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';
let ProjectService = class ProjectService {
    http = inject(HttpClient);
    apiUrl = environment.apiUrl.replace(/\/+$/, '');
    getProjects() {
        return this.http.get(`${this.apiUrl}/Project`);
    }
    getClients() {
        return this.http.get(`${this.apiUrl}/Client`);
    }
    getServices() {
        return this.http.get(`${this.apiUrl}/Service`);
    }
    getLocations() {
        return this.http.get(`${this.apiUrl}/Location`);
    }
    addProject(request) {
        return this.http.post(`${this.apiUrl}/Project`, request);
    }
    updateProject(projectId, request) {
        return this.http.put(`${this.apiUrl}/Project/${projectId}`, request);
    }
    deleteProject(projectId) {
        return this.http.delete(`${this.apiUrl}/Project/${projectId}`);
    }
    getProjectMedia(projectId) {
        return this.http.get(`${this.apiUrl}/ProjectMedia/project/${projectId}`);
    }
    uploadMedia(file) {
        const form = new FormData();
        form.append('File', file, file.name);
        return this.http.post(`${this.apiUrl}/MediaFile`, form);
    }
    replaceMedia(mediaFileId, file) {
        const form = new FormData();
        form.append('File', file, file.name);
        return this.http.put(`${this.apiUrl}/MediaFile/${mediaFileId}`, form);
    }
    attachMedia(projectId, mediaFileId, mediaType) {
        return this.http.post(`${this.apiUrl}/ProjectMedia`, {
            projectId,
            mediaFileId,
            mediaType,
            caption: null,
            displayOrder: 0,
            isFeatured: false
        });
    }
    deleteProjectMedia(projectMediaId) {
        return this.http.delete(`${this.apiUrl}/ProjectMedia/${projectMediaId}`);
    }
};
ProjectService = __decorate([
    Injectable({ providedIn: 'root' })
], ProjectService);
export { ProjectService };
