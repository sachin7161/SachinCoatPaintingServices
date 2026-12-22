import { __decorate } from "tslib";
import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Router } from '@angular/router';
import { environment } from '../../../../environments/environment';
let EnquiryManagementComponent = class EnquiryManagementComponent {
    http = inject(HttpClient);
    changeDetector = inject(ChangeDetectorRef);
    router = inject(Router);
    api = environment.apiUrl.replace(/\/+$/, '');
    items = [];
    filter = 'All';
    loading = true;
    error = '';
    notice = '';
    get pageTitle() { return this.router.url.split('?')[0].endsWith('/quotations') ? 'Quotations' : 'Bookings'; }
    ngOnInit() { this.load(); }
    load() { this.loading = true; this.error = ''; this.http.get(`${this.api}/Enquiry`).subscribe({ next: v => { this.items = v; this.loading = false; this.changeDetector.markForCheck(); }, error: e => { this.error = this.getError(e, 'Unable to load enquiries.'); this.loading = false; this.changeDetector.markForCheck(); } }); }
    get filtered() { const kind = this.pageTitle.toLowerCase(); return this.items.filter(e => { const message = String(e.message || '').toLowerCase(); const matchesKind = kind === 'bookings' ? message.includes('[booking]') : message.includes('[quotation]'); return matchesKind && (this.filter === 'All' || e.status === this.filter); }); }
    update(e, status) { const body = { clientId: e.clientId, serviceId: e.serviceId, locationId: e.locationId, name: e.name, phone: e.phone, email: e.email, message: e.message, status }; this.http.put(`${this.api}/Enquiry/${e.enquiryId}`, body).subscribe({ next: () => { this.notice = 'Enquiry status updated.'; this.changeDetector.markForCheck(); this.load(); }, error: error => { this.error = this.getError(error, 'Unable to update enquiry.'); this.changeDetector.markForCheck(); } }); }
    remove(e) { if (confirm('Delete this enquiry?'))
        this.http.delete(`${this.api}/Enquiry/${e.enquiryId}`).subscribe({ next: () => { this.notice = 'Enquiry deleted successfully.'; this.changeDetector.markForCheck(); this.load(); }, error: error => { this.error = this.getError(error, 'Unable to delete enquiry.'); this.changeDetector.markForCheck(); } }); }
    getError(error, fallback) { return error instanceof HttpErrorResponse && error.error?.message ? error.error.message : fallback; }
};
EnquiryManagementComponent = __decorate([
    Component({
        standalone: true, imports: [CommonModule, FormsModule],
        template: `<section class="management"><div class="head"><div><p>Lead Management</p><h1>{{pageTitle}}</h1></div><select [(ngModel)]="filter"><option>All</option><option>New</option><option>Contacted</option><option>Converted</option><option>Closed</option></select></div><p class="notice" *ngIf="notice">{{notice}}</p><p class="error" *ngIf="error" role="alert">{{error}} <button type="button" (click)="load()" [disabled]="loading">Retry</button></p><div class="state" *ngIf="loading" role="status" aria-live="polite"><span class="loading-indicator" aria-hidden="true"></span>Loading {{pageTitle.toLowerCase()}}...</div><div class="cards" *ngIf="!loading"><article *ngFor="let e of filtered"><div class="top"><b>{{e.name}}</b><span>{{e.status}}</span></div><p>{{e.phone}} · {{e.email || 'No email'}}</p><p class="message">{{e.message || 'No details supplied'}}</p><p class="date">{{e.createdAt|date:'medium'}}</p><div class="actions"><select [ngModel]="e.status" (ngModelChange)="update(e,$event)"><option>New</option><option>Contacted</option><option>Converted</option><option>Closed</option></select><button (click)="remove(e)">Delete</button></div></article><div class="empty" *ngIf="!filtered.length">No {{pageTitle.toLowerCase()}} found.</div></div></section>`,
        styles: [`.head{display:flex;justify-content:space-between}.head p{color:#b58a46;margin:0}.head h1{color:#132846}.head select,.actions select{padding:9px;border:1px solid #d7dde5;border-radius:8px}.cards{display:grid;grid-template-columns:repeat(auto-fill,minmax(280px,1fr));gap:16px}.cards article{background:white;border-radius:14px;padding:18px;box-shadow:0 8px 30px #13284612}.top{display:flex;justify-content:space-between}.top span{background:#fff3d6;color:#95601d;padding:5px 8px;border-radius:20px;font-size:.8rem}.message{min-height:44px}.date{color:#7b8491;font-size:.85rem}.actions{display:flex;justify-content:space-between}.actions button{border:0;color:#9a4b43;background:none;font-weight:700}.empty{grid-column:1/-1;padding:30px;text-align:center}`]
    })
], EnquiryManagementComponent);
export { EnquiryManagementComponent };
