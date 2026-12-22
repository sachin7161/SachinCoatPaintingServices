import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { environment } from '../../../../environments/environment';
import { timeout } from 'rxjs';

interface Customer {
  clientId: number;
  fullName: string;
  phone: string;
  email: string | null;
  locationId: number | null;
  notes: string | null;
  isActive: boolean;
}

interface CustomerRequest {
  fullName: string;
  phone: string;
  email: string | null;
  locationId: number | null;
  notes: string | null;
  isActive: boolean;
}

interface CustomerLocation {
  locationId: number;
  addressLine: string;
}

@Component({
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <section class="management">
      <div class="head">
        <div><p>People</p><h1>Customers</h1></div>
        <button type="button" class="primary" (click)="openAdd()">+ Add customer</button>
      </div>
      <p class="notice" *ngIf="notice">{{ notice }}</p>
      <p class="error" *ngIf="error">{{ error }}</p>
      <div class="state" *ngIf="loading" role="status" aria-live="polite">
        <span class="loading-indicator" aria-hidden="true"></span>
        Loading customers...
      </div>
      <div class="error" *ngIf="!loading && error" role="alert">
        <button type="button" class="secondary" (click)="load()">Retry</button>
      </div>
      <div class="table" *ngIf="!loading">
        <div class="row header"><b>Name</b><b>Phone</b><b>Email</b><b>Status</b><b>Actions</b></div>
        <div class="row" *ngFor="let customer of items">
          <span>{{ customer.fullName }}</span>
          <span>{{ customer.phone }}</span>
          <span>{{ customer.email || '-' }}</span>
          <span>{{ customer.isActive ? 'Active' : 'Inactive' }}</span>
          <span class="actions">
            <button type="button" (click)="edit(customer)">Edit</button>
            <button type="button" class="danger" (click)="remove(customer)">Delete</button>
          </span>
        </div>
        <div class="empty" *ngIf="!items.length">No customers found.</div>
      </div>
    </section>

    <div class="modal" *ngIf="dialog" (click)="dialog = false">
      <form class="dialog" (ngSubmit)="save()" (click)="$event.stopPropagation()">
        <h2>{{ editingId === null ? 'Add customer' : 'Edit customer' }}</h2>
        <label>Full name<input name="fullName" [(ngModel)]="form.fullName" maxlength="150" required /></label>
        <label>Phone<input name="phone" [(ngModel)]="form.phone" maxlength="20" required /></label>
        <label>Email<input name="email" type="email" [(ngModel)]="form.email" maxlength="200" /></label>
        <label>Saved location
          <select name="locationId" [(ngModel)]="form.locationId">
            <option [ngValue]="null">No location</option>
            <option *ngFor="let location of locations" [ngValue]="location.locationId">{{ location.addressLine }}</option>
          </select>
          <p class="error" *ngIf="locationsError" role="alert">
            {{ locationsError }}
            <button type="button" class="secondary" (click)="loadLocations()">Retry locations</button>
          </p>
        </label>
        <label>Notes<textarea name="notes" [(ngModel)]="form.notes" maxlength="1000"></textarea></label>
        <label class="check"><input name="isActive" type="checkbox" [(ngModel)]="form.isActive" /> Active customer</label>
        <p class="error" *ngIf="saveError">{{ saveError }}</p>
        <div class="actions">
          <button type="button" class="secondary" (click)="dialog = false">Cancel</button>
          <button type="submit" class="primary" [disabled]="saving">{{ saving ? 'Saving...' : 'Save customer' }}</button>
        </div>
      </form>
    </div>
  `,
  styles: [`
    .head{display:flex;justify-content:space-between;align-items:center;margin-bottom:16px}.head p{color:#b58a46;margin:0}.head h1{color:#132846;margin:4px 0}
    .primary{border:0;background:#b58a46;color:white;padding:11px 16px;border-radius:8px;font-weight:700;cursor:pointer}.table{background:white;border-radius:14px;box-shadow:0 8px 30px #13284612;overflow:hidden}
    .row{display:grid;grid-template-columns:1.2fr 1fr 1.4fr .7fr 1fr;gap:12px;padding:15px 18px;border-top:1px solid #edf0f4;align-items:center}.header{border:0;background:#f8f5ed;color:#132846}
    .actions{display:flex;gap:8px}.actions button{border:0;background:none;color:#1f4f80;font-weight:700;cursor:pointer}.actions .danger{color:#9a4b43}
    .empty,.state{padding:30px;text-align:center;color:#6b7280}.notice{color:#18794e}.error{color:#9a4b43}
    .modal{position:fixed;inset:0;background:#0b172666;display:grid;place-items:center;z-index:50;padding:16px}.dialog{width:min(520px,100%);box-sizing:border-box;background:white;border-radius:16px;padding:24px;max-height:90vh;overflow:auto}
    .dialog label{display:block;margin:12px 0;font-weight:700}.dialog input:not([type=checkbox]),.dialog textarea,.dialog select{width:100%;box-sizing:border-box;margin-top:6px;padding:11px;border:1px solid #ccd3dc;border-radius:8px}.dialog textarea{min-height:80px}.check{display:flex!important;gap:8px;align-items:center}
    .dialog .actions{justify-content:flex-end;margin-top:18px}.secondary{border:0;background:#e8edf3;padding:11px 16px;border-radius:8px}.state{padding:30px;text-align:center}
    @media(max-width:700px){.row{grid-template-columns:1fr 1fr}.header{display:none}.row span:nth-child(3){display:none}.head{align-items:flex-start}}
  `]
})
export class CustomerManagementComponent implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly changeDetector = inject(ChangeDetectorRef);
  private readonly api = environment.apiUrl.replace(/\/+$/, '');
  items: Customer[] = [];
  locations: CustomerLocation[] = [];
  loading = true;
  saving = false;
  dialog = false;
  editingId: number | null = null;
  notice = '';
  error = '';
  locationsError = '';
  saveError = '';
  form: CustomerRequest = this.emptyForm();

  ngOnInit(): void {
    this.load();
    this.loadLocations();
  }

  loadLocations(): void {
    this.locationsError = '';
    this.http.get<CustomerLocation[]>(`${this.api}/Location`).pipe(timeout(20000)).subscribe({
      next: locations => {
        this.locations = locations.filter(location => location.locationId > 0);
        this.changeDetector.markForCheck();
      },
      error: () => {
        this.locationsError = 'Saved locations could not be loaded. Existing customer data remains available.';
        this.changeDetector.markForCheck();
      }
    });
  }

  load(): void {
    this.loading = true;
    this.error = '';
    this.http.get<Customer[]>(`${this.api}/Client`).pipe(timeout(20000)).subscribe({
      next: customers => {
        this.items = customers;
        this.loading = false;
        this.changeDetector.markForCheck();
      },
      error: error => {
        this.error = this.getError(error, 'Unable to load customers.');
        this.loading = false;
        this.changeDetector.markForCheck();
      }
    });
  }

  openAdd(): void {
    this.editingId = null;
    this.form = this.emptyForm();
    this.saveError = '';
    this.dialog = true;
  }

  edit(customer: Customer): void {
    this.editingId = customer.clientId;
    this.form = {
      fullName: customer.fullName,
      phone: customer.phone,
      email: customer.email,
      locationId: customer.locationId,
      notes: customer.notes,
      isActive: customer.isActive
    };
    this.saveError = '';
    this.dialog = true;
  }

  save(): void {
    this.saveError = '';
    this.saving = true;
    const request = this.editingId === null
      ? this.http.post<Customer>(`${this.api}/Client`, this.form)
      : this.http.put<Customer>(`${this.api}/Client/${this.editingId}`, this.form);

    request.pipe(timeout(30000)).subscribe({
      next: () => {
        this.saving = false;
        this.dialog = false;
        this.notice = 'Customer saved successfully.';
        this.changeDetector.markForCheck();
        this.load();
      },
      error: error => {
        this.saving = false;
        this.saveError = this.getError(error, 'Unable to save customer.');
        this.changeDetector.markForCheck();
      }
    });
  }

  remove(customer: Customer): void {
    if (!confirm(`Delete "${customer.fullName}"?`)) return;
    this.http.delete(`${this.api}/Client/${customer.clientId}`).subscribe({
      next: () => {
        this.notice = 'Customer deleted successfully.';
        this.changeDetector.markForCheck();
        this.load();
      },
      error: error => {
        this.error = this.getError(error, 'Unable to delete customer.');
        this.changeDetector.markForCheck();
      }
    });
  }

  private emptyForm(): CustomerRequest {
    return {
      fullName: '',
      phone: '',
      email: null,
      locationId: null,
      notes: null,
      isActive: true
    };
  }

  private getError(error: unknown, fallback: string): string {
    return error instanceof HttpErrorResponse && error.error?.message
      ? error.error.message
      : fallback;
  }
}
