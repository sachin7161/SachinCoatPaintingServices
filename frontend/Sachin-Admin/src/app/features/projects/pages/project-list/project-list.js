import { __decorate } from "tslib";
import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { catchError, concatMap, forkJoin, from, map, of, switchMap, tap, toArray } from 'rxjs';
import { environment } from '../../../../../environments/environment';
let ProjectListComponent = class ProjectListComponent {
    projectService;
    changeDetector = inject(ChangeDetectorRef);
    Math = Math;
    projects = [];
    projectMedia = [];
    pendingImages = [];
    clients = [];
    services = [];
    locations = [];
    searchTerm = '';
    selectedStatus = 'All';
    isDialogOpen = false;
    isViewMode = false;
    isEditMode = false;
    isLoading = true;
    isUploadingImages = false;
    loadError = '';
    mediaError = '';
    mediaNotice = '';
    selectedProject = null;
    currentPage = 1;
    pageSize = 5;
    statuses = [
        'Pending',
        'In Progress',
        'Completed',
        'On Hold',
        'Cancelled',
    ];
    form = this.getEmptyForm();
    constructor(projectService) {
        this.projectService = projectService;
    }
    ngOnInit() {
        this.loadData();
    }
    loadData() {
        this.isLoading = true;
        this.loadError = '';
        this.changeDetector.markForCheck();
        const failures = [];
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
    loadList(request, resource, failures) {
        return request.pipe(catchError(error => {
            const status = error instanceof HttpErrorResponse ? error.status : 0;
            failures.push(`${resource} (${status || 'request failed'})`);
            return of([]);
        }));
    }
    get filteredProjects() {
        const term = this.searchTerm.trim().toLowerCase();
        return this.projects.filter((project) => {
            const client = this.getClientName(project.clientId);
            const service = this.getServiceName(project.serviceId);
            const location = this.getLocationName(project.locationId);
            const matchesSearch = !term ||
                project.projectName.toLowerCase().includes(term) ||
                client.toLowerCase().includes(term) ||
                service.toLowerCase().includes(term) ||
                location.toLowerCase().includes(term);
            const matchesStatus = this.selectedStatus === 'All' ||
                project.status === this.selectedStatus;
            return matchesSearch && matchesStatus;
        });
    }
    get paginatedProjects() {
        const startIndex = (this.currentPage - 1) * this.pageSize;
        return this.filteredProjects.slice(startIndex, startIndex + this.pageSize);
    }
    get totalPages() {
        return Math.max(1, Math.ceil(this.filteredProjects.length / this.pageSize));
    }
    get totalProjects() {
        return this.projects.length;
    }
    get activeProjects() {
        return this.projects.filter((project) => project.status === 'In Progress').length;
    }
    get completedProjects() {
        return this.projects.filter((project) => project.status === 'Completed').length;
    }
    get pendingProjects() {
        return this.projects.filter((project) => project.status === 'Pending').length;
    }
    onSearchChange() {
        this.currentPage = 1;
    }
    onStatusChange() {
        this.currentPage = 1;
    }
    previousPage() {
        if (this.currentPage > 1) {
            this.currentPage--;
        }
    }
    nextPage() {
        if (this.currentPage < this.totalPages) {
            this.currentPage++;
        }
    }
    openAddDialog() {
        this.clearPendingImages();
        this.form = this.getEmptyForm();
        this.selectedProject = null;
        this.projectMedia = [];
        this.mediaError = '';
        this.mediaNotice = '';
        this.isEditMode = false;
        this.isViewMode = false;
        this.isDialogOpen = true;
    }
    openEditDialog(project) {
        this.clearPendingImages();
        this.selectedProject = project;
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
    openViewDialog(project) {
        this.clearPendingImages();
        this.selectedProject = project;
        this.isViewMode = true;
        this.isEditMode = false;
        this.mediaNotice = '';
        this.loadProjectMedia(project.projectId);
        this.isDialogOpen = true;
    }
    closeDialog() {
        this.clearPendingImages();
        this.isDialogOpen = false;
        this.selectedProject = null;
        this.projectMedia = [];
        this.mediaError = '';
        this.mediaNotice = '';
    }
    saveProject() {
        if (!this.form.projectName.trim() ||
            !this.form.clientId ||
            !this.form.serviceId ||
            !this.form.locationId) {
            alert('Please fill all required fields.');
            return;
        }
        if (this.form.startDate && this.form.endDate) {
            if (this.form.endDate < this.form.startDate) {
                alert('End date cannot be before start date.');
                return;
            }
        }
        if (this.isEditMode && this.selectedProject) {
            this.projectService.updateProject(this.selectedProject.projectId, this.form).subscribe({
                next: updated => {
                    this.loadData();
                    this.selectedProject = updated;
                    this.loadProjectMedia(updated.projectId);
                    this.mediaNotice = 'Project details saved.';
                    this.changeDetector.markForCheck();
                },
                error: (error) => {
                    alert(error.error?.message ?? 'Unable to update project.');
                    this.changeDetector.markForCheck();
                }
            });
        }
        else {
            this.projectService.addProject(this.form).subscribe({
                next: created => {
                    this.loadData();
                    this.selectedProject = created;
                    this.isEditMode = true;
                    this.isViewMode = false;
                    this.loadProjectMedia(created.projectId);
                    this.mediaNotice = 'Project created. Add project images below if needed.';
                    this.changeDetector.markForCheck();
                },
                error: (error) => {
                    alert(error.error?.message ?? 'Unable to create project.');
                    this.changeDetector.markForCheck();
                }
            });
        }
    }
    loadProjectMedia(projectId) {
        this.mediaError = '';
        this.projectService.getProjectMedia(projectId).subscribe({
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
    onImagesSelected(event) {
        const input = event.currentTarget;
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
    removePendingImage(index) {
        URL.revokeObjectURL(this.pendingImages[index].previewUrl);
        this.pendingImages.splice(index, 1);
    }
    uploadImages() {
        if (!this.selectedProject || !this.pendingImages.length || this.isUploadingImages)
            return;
        const projectId = this.selectedProject.projectId;
        this.isUploadingImages = true;
        this.mediaError = '';
        const uploads = [...this.pendingImages];
        from(uploads).pipe(concatMap(image => this.projectService.uploadMedia(image.file).pipe(switchMap(media => this.projectService.attachMedia(projectId, media.mediaFileId, image.mediaType)), map(() => image), tap(uploaded => this.removePendingFile(uploaded.file)))), toArray()).subscribe({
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
    replaceImage(media, event) {
        const input = event.currentTarget;
        const file = input.files?.[0];
        input.value = '';
        if (!file)
            return;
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
    removeProjectImage(media) {
        if (!confirm('Remove this image from the project gallery?'))
            return;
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
    resolveMediaUrl(fileUrl) {
        if (/^https?:\/\//i.test(fileUrl))
            return fileUrl;
        const origin = environment.apiUrl.replace(/\/api\/?$/i, '');
        return `${origin}/${fileUrl.replace(/^\/+/, '')}`;
    }
    isAllowedImage(file) {
        const extension = file.name.split('.').pop()?.toLowerCase();
        return file.size > 0 &&
            file.size <= 20 * 1024 * 1024 &&
            ['jpg', 'jpeg', 'png', 'gif', 'webp'].includes(extension ?? '');
    }
    clearPendingImages() {
        this.pendingImages.forEach(image => URL.revokeObjectURL(image.previewUrl));
        this.pendingImages = [];
    }
    removePendingFile(file) {
        const index = this.pendingImages.findIndex(image => image.file === file);
        if (index >= 0)
            this.removePendingImage(index);
    }
    deleteProject(project) {
        const confirmed = confirm(`Are you sure you want to delete "${project.projectName}"?`);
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
    getClientName(clientId) {
        return (this.clients.find((client) => client.clientId === clientId)
            ?.fullName ?? 'Unknown Client');
    }
    getClientPhone(clientId) {
        return (this.clients.find((client) => client.clientId === clientId)
            ?.phone ?? '-');
    }
    getServiceName(serviceId) {
        return (this.services.find((service) => service.serviceId === serviceId)
            ?.serviceName ?? 'Unknown Service');
    }
    getLocationName(locationId) {
        return (this.locations.find((location) => location.locationId === locationId)?.addressLine ?? 'Unknown Location');
    }
    getStatusClass(status) {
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
    formatCurrency(amount) {
        if (amount === null || amount === undefined) {
            return '—';
        }
        return new Intl.NumberFormat('en-IN', {
            style: 'currency',
            currency: 'INR',
            maximumFractionDigits: 0,
        }).format(amount);
    }
    getEmptyForm() {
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
};
ProjectListComponent = __decorate([
    Component({
        selector: 'app-project-list',
        standalone: true,
        imports: [CommonModule, FormsModule],
        templateUrl: './project-list.html',
        styleUrl: './project-list.css',
    })
], ProjectListComponent);
export { ProjectListComponent };
