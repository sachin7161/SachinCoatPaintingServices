import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { Observable, catchError, concatMap, forkJoin, from, map, of, switchMap, tap, timeout, toArray } from 'rxjs';

import { Project, ProjectMedia, ProjectRequest, ProjectStatus } from '../../../../core/models/project.model';
import { Client } from '../../../../core/models/client.model';
import { Service } from '../../../../core/models/service.model';
import { Location } from '../../../../core/models/location.model';
import { ProjectService } from '../../../../core/services/project.service';
import { environment } from '../../../../../environments/environment';

interface PendingProjectImage {
  file: File;
  previewUrl: string;
  mediaType: 'Gallery' | 'Before' | 'After';
}

@Component({
  selector: 'app-project-list',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './project-list.html',
  styleUrl: './project-list.css',
})
export class ProjectListComponent implements OnInit {
  private readonly changeDetector = inject(ChangeDetectorRef);
  Math = Math;
  projects: Project[] = [];
  projectMedia: ProjectMedia[] = [];
  pendingImages: PendingProjectImage[] = [];
  projectImageErrors = new Set<number>();
  clients: Client[] = [];
  services: Service[] = [];
  locations: Location[] = [];

  searchTerm = '';
  selectedStatus = 'All';

  isDialogOpen = false;
  isViewMode = false;
  isEditMode = false;
  isLoading = true;
  isSavingProject = false;
  isUploadingImages = false;
  isUploadingCoverImage = false;
  loadError = '';
  mediaError = '';
  mediaNotice = '';
  coverImageError = '';
  coverImageUploadError = '';
  coverImageFile: File | null = null;
  coverImagePreviewUrl: string | null = null;
  coverPreviewError = false;

  selectedProject: Project | null = null;

  currentPage = 1;
  pageSize = 5;

  statuses: ProjectStatus[] = [
    'Pending',
    'In Progress',
    'Completed',
    'On Hold',
    'Cancelled',
  ];

  form: ProjectRequest = this.getEmptyForm();

  constructor(private projectService: ProjectService) {}

  ngOnInit(): void {
    this.loadData();
  }

  loadData(): void {
    this.isLoading = true;
    this.loadError = '';
    this.changeDetector.markForCheck();
    const failures: string[] = [];
    forkJoin({
      projects: this.loadList(this.projectService.getProjects(), 'Projects', failures),
      clients: this.loadList(this.projectService.getClients(), 'Customers', failures),
      services: this.loadList(this.projectService.getServices(), 'Services', failures),
      locations: this.loadList(this.projectService.getLocations(), 'Locations', failures)
    }).subscribe({
      next: ({ projects, clients, services, locations }) => {
        this.projects = projects;
        this.clients = clients;
        this.services = services;
        this.locations = locations;
        this.isLoading = false;
        this.loadError = failures.length
          ? `Some project data could not be loaded: ${failures.join(', ')}.`
          : '';
        this.changeDetector.markForCheck();
      },
      error: error => {
        this.loadError = error instanceof Error ? error.message : 'Unable to load project data.';
        this.isLoading = false;
        this.changeDetector.markForCheck();
      }
    });
  }

  private loadList<T>(request: Observable<T[]>, resource: string, failures: string[]): Observable<T[]> {
    return request.pipe(timeout(20000), catchError(error => {
      const status = error instanceof HttpErrorResponse ? error.status : 0;
      failures.push(`${resource} (${status || 'request failed'})`);
      return of([]);
    }));
  }

  get filteredProjects(): Project[] {
    const term = this.searchTerm.trim().toLowerCase();

    return this.projects.filter((project) => {
      const client = this.getClientName(project.clientId);
      const service = this.getServiceName(project.serviceId);
      const location = this.getLocationName(project.locationId);

      const matchesSearch =
        !term ||
        project.projectName.toLowerCase().includes(term) ||
        client.toLowerCase().includes(term) ||
        service.toLowerCase().includes(term) ||
        location.toLowerCase().includes(term);

      const matchesStatus =
        this.selectedStatus === 'All' ||
        project.status === this.selectedStatus;

      return matchesSearch && matchesStatus;
    });
  }

  get paginatedProjects(): Project[] {
    const startIndex = (this.currentPage - 1) * this.pageSize;

    return this.filteredProjects.slice(
      startIndex,
      startIndex + this.pageSize,
    );
  }

  get totalPages(): number {
    return Math.max(
      1,
      Math.ceil(this.filteredProjects.length / this.pageSize),
    );
  }

  get totalProjects(): number {
    return this.projects.length;
  }

  get activeProjects(): number {
    return this.projects.filter(
      (project) => project.status === 'In Progress',
    ).length;
  }

  get completedProjects(): number {
    return this.projects.filter(
      (project) => project.status === 'Completed',
    ).length;
  }

  get pendingProjects(): number {
    return this.projects.filter(
      (project) => project.status === 'Pending',
    ).length;
  }

  onSearchChange(): void {
    this.currentPage = 1;
  }

  onStatusChange(): void {
    this.currentPage = 1;
  }

  previousPage(): void {
    if (this.currentPage > 1) {
      this.currentPage--;
    }
  }

  nextPage(): void {
    if (this.currentPage < this.totalPages) {
      this.currentPage++;
    }
  }

  openAddDialog(): void {
    this.clearPendingImages();
    this.resetCoverImageState();
    this.form = this.getEmptyForm();
    this.selectedProject = null;
    this.projectMedia = [];
    this.mediaError = '';
    this.mediaNotice = '';
    this.isEditMode = false;
    this.isViewMode = false;
    this.isDialogOpen = true;
  }

  openEditDialog(project: Project): void {
    this.clearPendingImages();
    this.resetCoverImageState();
    this.selectedProject = project;
    this.coverImagePreviewUrl = project.imageUrl
      ? this.resolveMediaUrl(project.imageUrl)
      : null;

    this.form = {
      clientId: project.clientId,
      serviceId: project.serviceId,
      locationId: project.locationId,
      projectName: project.projectName,
      description: project.description,
      startDate: project.startDate,
      endDate: project.endDate,
      status: project.status,
      estimatedAmount: project.estimatedAmount,
      finalAmount: project.finalAmount,
    };

    this.isEditMode = true;
    this.isViewMode = false;
    this.mediaNotice = '';
    this.loadProjectMedia(project.projectId);
    this.isDialogOpen = true;
  }

  openViewDialog(project: Project): void {
    this.clearPendingImages();
    this.resetCoverImageState();
    this.selectedProject = project;
    this.coverImagePreviewUrl = project.imageUrl
      ? this.resolveMediaUrl(project.imageUrl)
      : null;
    this.isViewMode = true;
    this.isEditMode = false;
    this.mediaNotice = '';
    this.loadProjectMedia(project.projectId);
    this.isDialogOpen = true;
  }

  closeDialog(): void {
    this.clearPendingImages();
    this.resetCoverImageState();
    this.isDialogOpen = false;
    this.selectedProject = null;
    this.projectMedia = [];
    this.mediaError = '';
    this.mediaNotice = '';
  }

  saveProject(): void {
    if (this.isSavingProject || this.coverImageError) return;

    if (
      !this.form.projectName.trim() ||
      !this.form.clientId ||
      !this.form.serviceId ||
      !this.form.locationId
    ) {
      alert('Please fill all required fields.');
      return;
    }

    if (this.form.startDate && this.form.endDate) {
      if (this.form.endDate < this.form.startDate) {
        alert('End date cannot be before start date.');
        return;
      }
    }

    this.isSavingProject = true;
    this.mediaNotice = '';
    this.coverImageUploadError = '';
    if (this.isEditMode && this.selectedProject) {
      this.projectService.updateProject(this.selectedProject.projectId, this.form).subscribe({
        next: updated => this.saveCoverImage(updated, 'Project details saved.'),
        error: (error) => {
          this.isSavingProject = false;
          alert(error.error?.message ?? 'Unable to update project.');
          this.changeDetector.markForCheck();
        }
      });
    } else {
      this.projectService.addProject(this.form).subscribe({
        next: created => this.saveCoverImage(created, 'Project created.'),
        error: (error) => {
          this.isSavingProject = false;
          alert(error.error?.message ?? 'Unable to create project.');
          this.changeDetector.markForCheck();
        }
      });
    }
  }

  private saveCoverImage(project: Project, successMessage: string): void {
    if (!this.coverImageFile) {
      this.finishProjectSave(project, successMessage);
      return;
    }

    this.isUploadingCoverImage = true;
    this.coverImageError = '';
    this.projectService.updateProjectImage(project.projectId, this.coverImageFile).subscribe({
      next: updated => {
        this.coverImageFile = null;
        this.clearCoverImageObjectUrl();
        this.coverImagePreviewUrl = updated.imageUrl
          ? this.resolveMediaUrl(updated.imageUrl)
          : null;
        this.coverPreviewError = false;
        this.projectImageErrors.delete(updated.projectId);
        this.isUploadingCoverImage = false;
        this.coverImageUploadError = '';
        this.finishProjectSave(updated, `${successMessage} Cover image uploaded.`);
      },
      error: error => {
        this.isUploadingCoverImage = false;
        this.finishProjectSave(project, '');
        this.coverImageUploadError =
          `Project details were saved, but the cover image upload failed. ${this.getUploadErrorMessage(error)}`;
        this.changeDetector.markForCheck();
      }
    });
  }

  private getUploadErrorMessage(error: unknown): string {
    console.error('Project cover image upload failed.', error);

    if (error instanceof HttpErrorResponse) {
      const body = error.error;
      const message = typeof body === 'string'
        ? body
        : body?.message ?? body?.detail ?? body?.title;
      const traceId = typeof body === 'object' && body
        ? body.traceId
        : null;

      if (message) {
        return `${message}${traceId ? ` (Trace ID: ${traceId})` : ''}`;
      }

      if (error.status === 0) {
        return `The API could not be reached: ${error.message}`;
      }

      return `The API returned HTTP ${error.status}${error.statusText ? ` ${error.statusText}` : ''}.`;
    }

    return error instanceof Error ? error.message : String(error);
  }

  private finishProjectSave(project: Project, successMessage: string): void {
    this.isSavingProject = false;
    this.loadData();
    this.selectedProject = project;
    this.isEditMode = true;
    this.isViewMode = false;
    this.loadProjectMedia(project.projectId);
    this.mediaNotice = successMessage;
    this.changeDetector.markForCheck();
  }

  onCoverImageSelected(event: Event): void {
    const input = event.currentTarget as HTMLInputElement;
    const file = input.files?.[0];
    input.value = '';
    if (!file) return;

    if (!this.isAllowedCoverImage(file)) {
      this.coverImageError = 'Choose a JPG, JPEG, PNG or WEBP image no larger than 20 MB.';
      return;
    }

    this.clearCoverImageObjectUrl();
    this.coverImageFile = file;
    this.coverImagePreviewUrl = URL.createObjectURL(file);
    this.coverPreviewError = false;
    this.coverImageError = '';
    this.coverImageUploadError = '';
  }

  clearCoverImageSelection(): void {
    this.coverImageFile = null;
    this.clearCoverImageObjectUrl();
    this.coverImagePreviewUrl = this.selectedProject?.imageUrl
      ? this.resolveMediaUrl(this.selectedProject.imageUrl)
      : null;
    this.coverPreviewError = false;
    this.coverImageError = '';
    this.coverImageUploadError = '';
  }

  onCoverPreviewError(): void {
    this.coverPreviewError = true;
    this.changeDetector.markForCheck();
  }

  hasProjectImage(project: Project): boolean {
    return !!project.imageUrl && !this.projectImageErrors.has(project.projectId);
  }

  onProjectImageError(project: Project): void {
    this.projectImageErrors.add(project.projectId);
    this.changeDetector.markForCheck();
  }

  loadProjectMedia(projectId: number): void {
    this.mediaError = '';
    this.projectService.getProjectMedia(projectId).pipe(timeout(20000)).subscribe({
      next: media => {
        this.projectMedia = media.filter(item => !item.isDeleted);
        this.changeDetector.markForCheck();
      },
      error: error => {
        this.mediaError = error.error?.message ?? 'Unable to load project images.';
        this.changeDetector.markForCheck();
      }
    });
  }

  onImagesSelected(event: Event): void {
    const input = event.currentTarget as HTMLInputElement;
    const files = Array.from(input.files ?? []);
    this.mediaError = '';
    for (const file of files) {
      if (!this.isAllowedImage(file)) {
        this.mediaError = 'Choose JPG, PNG, GIF or WEBP images no larger than 20 MB each.';
        continue;
      }
      this.pendingImages.push({
        file,
        previewUrl: URL.createObjectURL(file),
        mediaType: 'Gallery'
      });
    }
    input.value = '';
  }

  removePendingImage(index: number): void {
    URL.revokeObjectURL(this.pendingImages[index].previewUrl);
    this.pendingImages.splice(index, 1);
  }

  uploadImages(): void {
    if (!this.selectedProject || !this.pendingImages.length || this.isUploadingImages) return;
    const projectId = this.selectedProject.projectId;
    this.isUploadingImages = true;
    this.mediaError = '';
    const uploads = [...this.pendingImages];

    from(uploads).pipe(
      concatMap(image => this.projectService.uploadMedia(image.file).pipe(
        switchMap(media => this.projectService.attachMedia(projectId, media.mediaFileId, image.mediaType)),
        map(() => image),
        tap(uploaded => this.removePendingFile(uploaded.file))
      )),
      toArray(),
      timeout(60000)
    ).subscribe({
      next: () => {
        this.isUploadingImages = false;
        this.clearPendingImages();
        this.mediaNotice = 'Project images uploaded successfully.';
        this.loadProjectMedia(projectId);
        this.changeDetector.markForCheck();
      },
      error: error => {
        this.isUploadingImages = false;
        this.mediaError = error.error?.message ?? 'Some images could not be uploaded. Successfully saved images remain attached.';
        this.loadProjectMedia(projectId);
        this.changeDetector.markForCheck();
      }
    });
  }

  replaceImage(media: ProjectMedia, event: Event): void {
    const input = event.currentTarget as HTMLInputElement;
    const file = input.files?.[0];
    input.value = '';
    if (!file) return;
    if (!this.isAllowedImage(file)) {
      this.mediaError = 'Choose a JPG, PNG, GIF or WEBP image no larger than 20 MB.';
      return;
    }
    this.projectService.replaceMedia(media.mediaFileId, file).subscribe({
      next: () => {
        this.mediaNotice = 'Project image replaced successfully.';
        this.loadProjectMedia(media.projectId);
        this.changeDetector.markForCheck();
      },
      error: error => {
        this.mediaError = error.error?.message ?? 'Unable to replace project image.';
        this.changeDetector.markForCheck();
      }
    });
  }

  removeProjectImage(media: ProjectMedia): void {
    if (!confirm('Remove this image from the project gallery?')) return;
    this.projectService.deleteProjectMedia(media.projectMediaId).subscribe({
      next: () => {
        this.mediaNotice = 'Image removed from this project.';
        this.loadProjectMedia(media.projectId);
        this.changeDetector.markForCheck();
      },
      error: error => {
        this.mediaError = error.error?.message ?? 'Unable to remove project image.';
        this.changeDetector.markForCheck();
      }
    });
  }

  resolveMediaUrl(fileUrl: string): string {
    if (/^https?:\/\//i.test(fileUrl)) return fileUrl;
    const origin = environment.apiUrl.replace(/\/api\/?$/i, '');
    return `${origin}/${fileUrl.replace(/^\/+/, '')}`;
  }

  private isAllowedImage(file: File): boolean {
    const extension = file.name.split('.').pop()?.toLowerCase();
    return file.size > 0 &&
      file.size <= 20 * 1024 * 1024 &&
      ['jpg', 'jpeg', 'png', 'gif', 'webp'].includes(extension ?? '');
  }

  private isAllowedCoverImage(file: File): boolean {
    const extension = file.name.split('.').pop()?.toLowerCase();
    const allowedMimeTypes = ['image/jpeg', 'image/jpg', 'image/png', 'image/webp'];
    return file.size > 0 &&
      file.size <= 20 * 1024 * 1024 &&
      ['jpg', 'jpeg', 'png', 'webp'].includes(extension ?? '') &&
      (!file.type || allowedMimeTypes.includes(file.type.toLowerCase()));
  }

  private clearPendingImages(): void {
    this.pendingImages.forEach(image => URL.revokeObjectURL(image.previewUrl));
    this.pendingImages = [];
  }

  private resetCoverImageState(): void {
    this.clearCoverImageObjectUrl();
    this.coverImageFile = null;
    this.coverImagePreviewUrl = null;
    this.coverPreviewError = false;
    this.coverImageError = '';
    this.coverImageUploadError = '';
  }

  private clearCoverImageObjectUrl(): void {
    if (this.coverImagePreviewUrl?.startsWith('blob:')) {
      URL.revokeObjectURL(this.coverImagePreviewUrl);
    }
  }

  private removePendingFile(file: File): void {
    const index = this.pendingImages.findIndex(image => image.file === file);
    if (index >= 0) this.removePendingImage(index);
  }

  deleteProject(project: Project): void {
    const confirmed = confirm(
      `Are you sure you want to delete "${project.projectName}"?`,
    );

    if (!confirmed) {
      return;
    }

    this.projectService.deleteProject(project.projectId).subscribe({
      next: () => {
        this.loadData();
        if (this.currentPage > this.totalPages) {
          this.currentPage = this.totalPages;
        }
        this.changeDetector.markForCheck();
      },
      error: (error) => {
        alert(error.error?.message ?? 'Unable to delete project.');
        this.changeDetector.markForCheck();
      }
    });
  }

  getClientName(clientId: number): string {
    return (
      this.clients.find((client) => client.clientId === clientId)
        ?.fullName ?? 'Unknown Client'
    );
  }

  getClientPhone(clientId: number): string {
    return (
      this.clients.find((client) => client.clientId === clientId)
        ?.phone ?? '-'
    );
  }

  getServiceName(serviceId: number): string {
    return (
      this.services.find((service) => service.serviceId === serviceId)
        ?.serviceName ?? 'Unknown Service'
    );
  }

  getLocationName(locationId: number): string {
    return (
      this.locations.find(
        (location) => location.locationId === locationId,
      )?.addressLine ?? 'Unknown Location'
    );
  }

  getStatusClass(status: ProjectStatus): string {
    switch (status) {
      case 'Pending':
        return 'status-pending';
      case 'In Progress':
        return 'status-progress';
      case 'Completed':
        return 'status-completed';
      case 'On Hold':
        return 'status-hold';
      case 'Cancelled':
        return 'status-cancelled';
      default:
        return '';
    }
  }

  formatCurrency(amount: number | null): string {
    if (amount === null || amount === undefined) {
      return '—';
    }

    return new Intl.NumberFormat('en-IN', {
      style: 'currency',
      currency: 'INR',
      maximumFractionDigits: 0,
    }).format(amount);
  }

  private getEmptyForm(): ProjectRequest {
    return {
      clientId: 0,
      serviceId: 0,
      locationId: 0,
      projectName: '',
      description: '',
      startDate: null,
      endDate: null,
      status: 'Pending',
      estimatedAmount: null,
      finalAmount: null,
    };
  }
}