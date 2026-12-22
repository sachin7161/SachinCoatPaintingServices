import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../../environments/environment';
import { timeout } from 'rxjs';

interface PaintingService {
  serviceId: number;
  serviceName: string;
  description: string | null;
  isActive: boolean;
  isDeleted: boolean;
  createdAt: string;
}

@Component({
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
  <section class="management">
    <div class="head"><div><p>Catalogue</p><h1>Painting Services</h1></div>
      <button (click)="openAdd()">+ Add Service</button></div>
    <p *ngIf="loadError" class="error" role="alert">{{loadError}} <button type="button" (click)="load()" [disabled]="loading">Retry</button></p>
    <div *ngIf="loading" class="state" role="status" aria-live="polite"><span class="loading-indicator" aria-hidden="true"></span>Loading services...</div>
    <div class="table" *ngIf="!loading">
      <div class="row header"><b>Service</b><b>Description</b><b>Status</b><b>Actions</b></div>
      <div class="row" *ngFor="let item of items">
        <span>{{item.serviceName}}</span><span>{{item.description || '-'}}</span>
        <span class="status" [class.off]="!item.isActive">{{item.isActive ? 'Active' : 'Inactive'}}</span>
        <span><button class="link" (click)="edit(item)">Edit</button><button class="link danger" (click)="remove(item)">Delete</button></span>
      </div>
      <div *ngIf="!items.length" class="empty">No services found.</div>
    </div>
    <div class="modal" *ngIf="dialog">
      <div class="dialog">
        <h2>{{editing ? 'Edit' : 'Add'}} Service</h2>
        <label>Service name<input [(ngModel)]="form.serviceName" /></label>
        <label>Description<textarea [(ngModel)]="form.description"></textarea></label>
        <label class="check"><input type="checkbox" [(ngModel)]="form.isActive" /> Active</label>
        <div class="actions"><button class="secondary" (click)="dialog=false">Cancel</button><button (click)="save()">Save</button></div>
      </div>
    </div>
  </section>`,
  styles: [`
  .management{max-width:1200px}.head{display:flex;justify-content:space-between;align-items:center;margin-bottom:20px}.head p{color:#b58a46;margin:0}.head h1{color:#132846;margin:4px 0}.head button,.dialog button{border:0;background:#b58a46;color:white;padding:12px 18px;border-radius:8px;font-weight:700}.table{background:white;border-radius:14px;box-shadow:0 8px 30px #13284612;overflow:hidden}.row{display:grid;grid-template-columns:1.2fr 2fr .7fr .8fr;padding:16px 18px;border-top:1px solid #edf0f4}.header{border:0;background:#f8f5ed;color:#132846}.status{color:#18794e;font-weight:700}.status.off{color:#9a4b43}.link{border:0;background:none;color:#1f4f80;font-weight:700;cursor:pointer}.danger{color:#9a4b43}.modal{position:fixed;inset:0;background:#0b172666;display:grid;place-items:center;z-index:50}.dialog{width:min(520px,calc(100% - 32px));background:white;border-radius:16px;padding:24px}.dialog label{display:block;margin:14px 0;font-weight:700}.dialog input:not([type=checkbox]),.dialog textarea{width:100%;box-sizing:border-box;margin-top:6px;padding:11px;border:1px solid #ccd3dc;border-radius:8px}.dialog textarea{min-height:100px}.check{display:flex!important;gap:8px}.actions{display:flex;justify-content:flex-end;gap:10px}.secondary{background:#e8edf3!important;color:#132846!important}.state,.empty{padding:30px;text-align:center;color:#6b7280}.error{color:#9a4b43}.loading-indicator{display:inline-block;width:14px;height:14px;margin-right:8px;border:2px solid #e8edf4;border-top-color:#b58a46;border-radius:50%;vertical-align:middle;animation:spin .8s linear infinite}@keyframes spin{to{transform:rotate(360deg)}}@media(max-width:700px){.row{grid-template-columns:1fr 1fr}.header{display:none}.row span:nth-child(2){display:none}}
  `]
})
export class ServiceManagementComponent implements OnInit {
  private http = inject(HttpClient);
  private readonly changeDetector = inject(ChangeDetectorRef);
  private url = `${environment.apiUrl.replace(/\/+$/, '')}/Service`;
  items: PaintingService[] = [];
  loading = true;
  loadError = '';
  dialog = false;
  editing = false;
  editingId: number | null = null;
  form: { serviceName: string; description: string | null; isActive: boolean } =
    { serviceName: '', description: '', isActive: true };

  ngOnInit() { this.load(); }
  load() { this.loading = true; this.loadError = ''; this.http.get<PaintingService[]>(this.url).pipe(timeout(20000)).subscribe({ next: v => { this.items = v; this.loading = false; this.changeDetector.markForCheck(); }, error: () => { this.loadError = 'Unable to load services.'; this.loading = false; this.changeDetector.markForCheck(); } }); }
  openAdd() { this.editing = false; this.editingId = null; this.form = { serviceName: '', description: '', isActive: true }; this.dialog = true; }
  edit(item: PaintingService) { this.editing = true; this.editingId = item.serviceId; this.form = { serviceName: item.serviceName, description: item.description, isActive: item.isActive }; this.dialog = true; }
  save() {
    if (!this.form.serviceName.trim()) { alert('Service name is required.'); return; }
    const request = this.editing
      ? this.http.put<PaintingService>(`${this.url}/${this.editingId}`, this.form)
      : this.http.post<PaintingService>(this.url, this.form);
    request.subscribe({ next: () => { this.dialog = false; this.load(); this.changeDetector.markForCheck(); }, error: e => { alert(e.error?.message ?? 'Unable to save service.'); this.changeDetector.markForCheck(); } });
  }
  remove(item: PaintingService) {
    if (!confirm(`Delete "${item.serviceName}"?`)) return;
    this.http.delete(`${this.url}/${item.serviceId}`).subscribe({ next: () => { this.load(); this.changeDetector.markForCheck(); }, error: e => { alert(e.error?.message ?? 'Unable to delete service.'); this.changeDetector.markForCheck(); } });
  }
}
