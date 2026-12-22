import { __decorate } from "tslib";
import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { environment } from '../../../../environments/environment';
let ContactManagementComponent = class ContactManagementComponent {
    http = inject(HttpClient);
    changeDetector = inject(ChangeDetectorRef);
    api = environment.apiUrl.replace(/\/+$/, '');
    items = [];
    loading = true;
    error = '';
    notice = '';
    ngOnInit() {
        this.load();
    }
    load() {
        this.loading = true;
        this.error = '';
        this.http.get(`${this.api}/Contact`).subscribe({
            next: items => {
                this.items = items;
                this.loading = false;
                this.changeDetector.markForCheck();
            },
            error: error => {
                this.error = this.getError(error, 'Unable to load contact enquiries.');
                this.loading = false;
                this.changeDetector.markForCheck();
            }
        });
    }
    update(contact, status) {
        const request = {
            name: contact.name,
            phone: contact.phone,
            email: contact.email,
            subject: contact.subject,
            message: contact.message,
            status
        };
        this.http.put(`${this.api}/Contact/${contact.contactId}`, request).subscribe({
            next: () => {
                this.notice = 'Contact enquiry status updated.';
                this.changeDetector.markForCheck();
                this.load();
            },
            error: error => {
                this.error = this.getError(error, 'Unable to update contact enquiry.');
                this.changeDetector.markForCheck();
            }
        });
    }
    remove(contact) {
        if (!confirm('Delete this contact enquiry?'))
            return;
        this.http.delete(`${this.api}/Contact/${contact.contactId}`).subscribe({
            next: () => {
                this.notice = 'Contact enquiry deleted successfully.';
                this.changeDetector.markForCheck();
                this.load();
            },
            error: error => {
                this.error = this.getError(error, 'Unable to delete contact enquiry.');
                this.changeDetector.markForCheck();
            }
        });
    }
    getError(error, fallback) {
        return error instanceof HttpErrorResponse && error.error?.message
            ? error.error.message
            : fallback;
    }
};
ContactManagementComponent = __decorate([
    Component({
        standalone: true,
        imports: [CommonModule, FormsModule],
        template: `
    <section class="management">
      <div class="head"><div><p>Inbox</p><h1>Contact Enquiries</h1></div></div>
      <p class="notice" *ngIf="notice">{{ notice }}</p>
      <p class="error" *ngIf="error" role="alert">
        {{ error }}
        <button type="button" (click)="load()" [disabled]="loading">Retry</button>
      </p>
      <div class="state" *ngIf="loading" role="status" aria-live="polite">
        <span class="loading-indicator" aria-hidden="true"></span>
        Loading contact enquiries...
      </div>
      <div class="cards" *ngIf="!loading">
        <article *ngFor="let contact of items">
          <div class="top"><b>{{ contact.name }}</b><span>{{ contact.status }}</span></div>
          <p>{{ contact.phone || '-' }} · {{ contact.email || '-' }}</p>
          <p><b>{{ contact.subject || 'General enquiry' }}</b></p>
          <p>{{ contact.message }}</p>
          <select [ngModel]="contact.status" (ngModelChange)="update(contact, $event)">
            <option>New</option><option>Contacted</option><option>Closed</option>
          </select>
          <button type="button" (click)="remove(contact)">Delete</button>
        </article>
        <div class="empty" *ngIf="!items.length">No contact enquiries found.</div>
      </div>
    </section>
  `,
        styles: [`
    .head p{color:#b58a46;margin:0}.head h1{color:#132846}.cards{display:grid;grid-template-columns:repeat(auto-fill,minmax(280px,1fr));gap:16px}
    .cards article{background:white;border-radius:14px;padding:18px;box-shadow:0 8px 30px #13284612}.top{display:flex;justify-content:space-between}.top span{color:#95601d}
    .cards select{padding:8px;margin-right:12px}.cards button{border:0;background:none;color:#9a4b43;cursor:pointer}.empty,.state{text-align:center;padding:30px;color:#687587}
    .notice{color:#18794e}.error{color:#9a4b43}
  `]
    })
], ContactManagementComponent);
export { ContactManagementComponent };
