import { __decorate } from "tslib";
import { ChangeDetectorRef, Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { RouterLink } from '@angular/router';
import { catchError, forkJoin, of, timeout, finalize } from 'rxjs';
import { environment } from '../../../../../environments/environment';
let DashboardComponent = class DashboardComponent {
    http = inject(HttpClient);
    changeDetector = inject(ChangeDetectorRef);
    api = environment.apiUrl.replace(/\/+$/, '');
    currentDate = new Date();
    stats = [];
    activityStats = [];
    bookingActivityStats = [];
    projects = [];
    upcomingJobs = [];
    enquiries = [];
    bookings = [];
    isLoading = true;
    loadError = '';
    resourceErrors = [];
    projectCounts = {
        total: 0,
        completed: 0,
        progress: 0,
        pending: 0
    };
    constructor() {
        this.loadDashboard();
    }
    loadDashboard() {
        this.isLoading = true;
        this.loadError = '';
        this.resourceErrors = [];
        forkJoin({
            projects: this.loadResource('Projects', `${this.api}/Project`),
            clients: this.loadResource('Customers', `${this.api}/Client`),
            enquiries: this.loadResource('Enquiries', `${this.api}/Enquiry`),
            workers: this.loadResource('Workers', `${this.api}/Worker`),
            services: this.loadResource('Services', `${this.api}/Service`),
            locations: this.loadResource('Locations', `${this.api}/Location`)
        })
            .pipe(finalize(() => {
            this.isLoading = false;
            this.changeDetector.markForCheck();
        }))
            .subscribe({
            next: response => {
                try {
                    const projects = this.toArray(response.projects);
                    const clients = this.toArray(response.clients);
                    const enquiries = this.toArray(response.enquiries);
                    const workers = this.toArray(response.workers);
                    const services = this.toArray(response.services);
                    const locations = this.toArray(response.locations);
                    this.buildDashboard(projects, clients, enquiries, workers, services, locations);
                    if (this.resourceErrors.length) {
                        this.loadError =
                            'Some data could not be loaded: ' +
                                this.resourceErrors.join(', ');
                    }
                }
                catch (error) {
                    console.error('Dashboard mapping error:', error);
                    this.loadError =
                        'Unable to process dashboard data. Check API response structure.';
                }
            },
            error: error => {
                console.error('Dashboard loading error:', error);
                this.loadError = 'Unable to load dashboard data.';
                this.changeDetector.markForCheck();
            }
        });
    }
    loadResource(name, url) {
        return this.http.get(url).pipe(timeout(20000), catchError((error) => {
            console.error(`${name} API failed:`, error);
            let message = 'Request failed';
            if (error instanceof HttpErrorResponse) {
                message = `HTTP ${error.status}`;
            }
            else if (error instanceof Error) {
                message = error.message;
            }
            this.resourceErrors.push(`${name} (${message})`);
            return of([]);
        }));
    }
    toArray(response) {
        if (Array.isArray(response)) {
            return response;
        }
        if (Array.isArray(response?.data)) {
            return response.data;
        }
        if (Array.isArray(response?.data?.items)) {
            return response.data.items;
        }
        if (Array.isArray(response?.items)) {
            return response.items;
        }
        if (Array.isArray(response?.result)) {
            return response.result;
        }
        if (Array.isArray(response?.$values)) {
            return response.$values;
        }
        throw new Error('Unsupported API response structure.');
    }
    buildDashboard(projects, clients, enquiries, workers, services, locations) {
        const clientById = new Map(clients.map(x => [String(x.clientId), x]));
        const serviceById = new Map(services.map(x => [String(x.serviceId), x]));
        const locationById = new Map(locations.map(x => [String(x.locationId), x]));
        const sortedProjects = [...projects].sort((a, b) => this.getTimestamp(b.createdAt) -
            this.getTimestamp(a.createdAt));
        const getStatus = (value) => String(value ?? '').trim().toLowerCase();
        this.projectCounts = {
            total: projects.length,
            completed: projects.filter(p => getStatus(p.status) === 'completed').length,
            progress: projects.filter(p => ['in progress', 'inprogress'].includes(getStatus(p.status))).length,
            pending: projects.filter(p => getStatus(p.status) === 'pending').length
        };
        this.activityStats = this.getMonthlyActivity(projects);
        const bookingEnquiries = enquiries.filter(enquiry => String(enquiry.message ?? '').toLowerCase().includes('[booking]'));
        const pendingQuotations = enquiries.filter(enquiry => {
            const message = String(enquiry.message ?? '').toLowerCase();
            const status = getStatus(enquiry.status);
            return message.includes('[quotation]') && ['new', 'pending'].includes(status);
        });
        this.bookingActivityStats = this.getMonthlyActivity(bookingEnquiries);
        this.stats = [
            {
                title: 'Total Projects',
                value: String(projects.length),
                change: 'Live',
                description: 'All registered projects',
                icon: '▣',
                color: 'blue'
            },
            {
                title: 'Total Clients',
                value: String(clients.length),
                change: 'Live',
                description: 'Registered customers',
                icon: '♙',
                color: 'purple'
            },
            {
                title: 'Total Enquiries',
                value: String(enquiries.length),
                change: 'Live',
                description: 'Customer enquiries',
                icon: '✉',
                color: 'orange'
            },
            {
                title: 'Total Workers',
                value: String(workers.length),
                change: 'Live',
                description: 'Available painters',
                icon: '♧',
                color: 'green'
            },
            {
                title: 'Total Bookings',
                value: String(bookingEnquiries.length),
                change: 'Live',
                description: 'Website booking requests',
                icon: '◷',
                color: 'blue'
            },
            {
                title: 'Pending Quotations',
                value: String(pendingQuotations.length),
                change: 'Live',
                description: 'Awaiting customer follow-up',
                icon: '✉',
                color: 'orange'
            }
        ];
        this.projects = sortedProjects.slice(0, 5).map(p => ({
            name: p.projectName ?? 'Unnamed Project',
            client: clientById.get(String(p.clientId))?.fullName ?? '—',
            location: locationById.get(String(p.locationId))?.addressLine ?? '—',
            service: serviceById.get(String(p.serviceId))?.serviceName ?? '—',
            amount: Number(p.finalAmount ?? p.estimatedAmount ?? 0),
            status: p.status ?? 'Pending',
            statusClass: getStatus(p.status).replace(/\s+/g, '-')
        }));
        const today = new Date();
        today.setHours(0, 0, 0, 0);
        this.upcomingJobs = [...projects]
            .filter(project => {
            const startDate = this.getTimestamp(project.startDate);
            const status = getStatus(project.status);
            return startDate >= today.getTime() &&
                !['completed', 'cancelled'].includes(status);
        })
            .sort((a, b) => this.getTimestamp(a.startDate) - this.getTimestamp(b.startDate))
            .slice(0, 5)
            .map(project => ({
            name: project.projectName ?? 'Unnamed Project',
            client: clientById.get(String(project.clientId))?.fullName ?? '—',
            service: serviceById.get(String(project.serviceId))?.serviceName ?? '—',
            startDate: this.formatDate(project.startDate),
            status: project.status ?? 'Pending'
        }));
        const latestEnquiries = [...enquiries].sort((a, b) => this.getTimestamp(b.createdAt) -
            this.getTimestamp(a.createdAt));
        this.enquiries = latestEnquiries.slice(0, 5).map(e => ({
            name: e.name ?? 'Customer',
            service: (serviceById.get(String(e.serviceId))?.serviceName ??
                'Painting enquiry') +
                (e.message ? ` · ${e.message}` : ''),
            date: this.formatDate(e.createdAt),
            status: e.status ?? 'Pending',
            statusClass: getStatus(e.status)
        }));
        this.bookings = latestEnquiries
            .filter(e => String(e.message ?? '').toLowerCase().includes('[booking]'))
            .slice(0, 5)
            .map(e => ({
            name: e.name ?? 'Customer',
            phone: e.phone ?? '—',
            service: serviceById.get(String(e.serviceId))?.serviceName ??
                'Painting service',
            requestedDate: String(e.message ?? '')
                .replace(/\[booking\]\s*/i, '').trim() ||
                'Date to be confirmed',
            date: this.formatDate(e.createdAt)
        }));
    }
    getTimestamp(value) {
        const date = new Date(value);
        return isNaN(date.getTime()) ? 0 : date.getTime();
    }
    formatDate(value) {
        const timestamp = this.getTimestamp(value);
        return timestamp
            ? new Date(timestamp).toLocaleDateString('en-IN')
            : '—';
    }
    formatCurrency(amount) {
        return new Intl.NumberFormat('en-IN', {
            style: 'currency',
            currency: 'INR',
            maximumFractionDigits: 0
        }).format(amount || 0);
    }
    getMonthlyActivity(projects) {
        const now = new Date();
        const months = Array.from({ length: 12 }, (_, index) => {
            const monthDate = new Date(now.getFullYear(), now.getMonth() - 11 + index, 1);
            const count = projects.filter(project => {
                const createdAt = new Date(project.createdAt);
                return !isNaN(createdAt.getTime()) &&
                    createdAt.getFullYear() === monthDate.getFullYear() &&
                    createdAt.getMonth() === monthDate.getMonth();
            }).length;
            return {
                month: monthDate.toLocaleDateString('en', { month: 'short' }),
                count,
                value: 0
            };
        });
        const highestCount = Math.max(1, ...months.map(month => month.count));
        return months.map(month => ({
            ...month,
            value: month.count
                ? Math.max(8, Math.round(month.count / highestCount * 100))
                : 0
        }));
    }
};
DashboardComponent = __decorate([
    Component({
        selector: 'app-dashboard',
        standalone: true,
        imports: [CommonModule, RouterLink],
        templateUrl: './dashboard.html',
        styleUrl: './dashboard.css'
    })
], DashboardComponent);
export { DashboardComponent };
