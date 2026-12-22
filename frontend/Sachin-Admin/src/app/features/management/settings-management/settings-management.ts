import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { catchError, forkJoin, map, of, switchMap, throwError, timeout } from 'rxjs';
import { environment } from '../../../../environments/environment';

interface BusinessProfile {
  businessProfileId: number;
  businessName: string;
  tagline: string | null;
  phone: string | null;
  whatsApp: string | null;
  email: string | null;
  locationId: number | null;
  address: string | null;
  about: string | null;
  website: string | null;
  isActive: boolean;
  isDeleted: boolean;
  createdAt: string;
}

interface BusinessLocation {
  locationId: number;
  addressLine: string;
  cityId: number;
  cityName: string;
  latitude: number | null;
  longitude: number | null;
  googleMapsUrl: string | null;
}

interface City {
  cityId: number;
  cityName: string;
}

interface LocationRequest {
  addressLine: string;
  cityId: number;
  areaId: number | null;
  pincodeId: number | null;
  latitude: number | null;
  longitude: number | null;
  googleMapsUrl: string | null;
}

@Component({
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <section class="settings">
      <header class="heading">
        <div><p>Configuration</p><h1>Business Settings</h1></div>
        <button type="button" class="primary" (click)="save()" [disabled]="loading || saving || profileLoadFailed">
          {{ saving ? 'Saving...' : 'Save settings' }}
        </button>
      </header>
      <p class="notice" *ngIf="notice">{{ notice }}</p>
      <p class="error" *ngIf="error" role="alert">
        {{ error }}
        <button type="button" (click)="load()" [disabled]="loading">Retry</button>
      </p>
      <p class="state" *ngIf="loading">Loading saved business settings...</p>

      <form *ngIf="!loading" (ngSubmit)="save()">
        <section class="panel">
          <h2>Business profile</h2>
          <p class="hint">These saved details are used on the public contact page. No address or coordinates are assumed.</p>
          <div class="fields">
            <label>Business name<input name="businessName" [(ngModel)]="form.businessName" maxlength="200" required /></label>
            <label>Tagline<input name="tagline" [(ngModel)]="form.tagline" maxlength="300" /></label>
            <label>Phone<input name="phone" [(ngModel)]="form.phone" maxlength="20" /></label>
            <label>WhatsApp<input name="whatsApp" [(ngModel)]="form.whatsApp" maxlength="20" /></label>
            <label>Email<input name="email" type="email" [(ngModel)]="form.email" maxlength="200" /></label>
            <label>Website<input name="website" type="url" [(ngModel)]="form.website" maxlength="500" /></label>
            <label class="wide">Address, including city/state if applicable<textarea name="address" [(ngModel)]="form.address" maxlength="500" rows="2"></textarea></label>
            <label class="wide">About<textarea name="about" [(ngModel)]="form.about" rows="4"></textarea></label>
          </div>
          <label class="active"><input type="checkbox" name="isActive" [(ngModel)]="form.isActive" /> Public business profile is active</label>
        </section>

        <section class="panel">
          <h2>Business location and map</h2>
          <p class="hint">Choose a saved location or enter verified business details. City options come from your existing Cities table.</p>
          <label>Saved location
            <select name="locationId" [(ngModel)]="selectedLocationId" (ngModelChange)="selectLocation($event)">
              <option [ngValue]="null">No saved location selected</option>
              <option *ngFor="let location of locations" [ngValue]="location.locationId">
                {{ location.addressLine }}{{ location.cityName ? ', ' + location.cityName : '' }}
              </option>
            </select>
          </label>
          <div class="fields">
            <label class="wide">Location address<input name="locationAddress" [(ngModel)]="locationForm.addressLine" maxlength="500" /></label>
            <label>City
              <select name="cityId" [(ngModel)]="locationForm.cityId">
                <option [ngValue]="null">Select saved city</option>
                <option *ngFor="let city of cities" [ngValue]="city.cityId">{{ city.cityName }}</option>
              </select>
            </label>
            <label>Google Maps URL<input name="googleMapsUrl" type="url" [(ngModel)]="locationForm.googleMapsUrl" maxlength="1000" /></label>
            <label>Latitude<input name="latitude" type="number" step="any" min="-90" max="90" [(ngModel)]="locationForm.latitude" /></label>
            <label>Longitude<input name="longitude" type="number" step="any" min="-180" max="180" [(ngModel)]="locationForm.longitude" /></label>
          </div>
          <p class="hint" *ngIf="!cities.length">No saved cities are available. Add a city through the existing City management API before creating a location.</p>
        </section>
      </form>
    </section>
  `,
  styles: [`
    .settings{max-width:1100px}.heading{display:flex;justify-content:space-between;align-items:center;margin-bottom:18px}.heading p{color:#b58a46;margin:0}.heading h1{color:#132846;margin:4px 0}
    .primary{border:0;background:#b58a46;color:#fff;padding:12px 18px;border-radius:8px;font-weight:700;cursor:pointer}.primary:disabled{opacity:.55;cursor:not-allowed}
    .panel{background:#fff;border-radius:14px;padding:24px;margin:16px 0;box-shadow:0 8px 30px #13284612}.panel h2{color:#132846;margin:0}.hint{color:#687587;line-height:1.55}.fields{display:grid;grid-template-columns:1fr 1fr;gap:14px}
    label{display:block;color:#26384d;font-weight:700;margin:10px 0}.fields input,.fields textarea,.fields select,.panel>label select{width:100%;box-sizing:border-box;margin-top:6px;padding:11px;border:1px solid #d5dbe3;border-radius:8px;font:inherit}.wide{grid-column:1/-1}.active{display:flex;align-items:center;gap:8px;margin-top:18px}.notice{color:#18794e}.error{color:#9a4b43}.state{padding:24px;text-align:center;color:#687587}
    @media(max-width:650px){.fields{grid-template-columns:1fr}.wide{grid-column:auto}.heading{align-items:flex-start;gap:12px}.panel{padding:18px}}
  `]
})
export class SettingsManagementComponent implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly changeDetector = inject(ChangeDetectorRef);
  private readonly api = environment.apiUrl.replace(/\/+$/, '');
  profile: BusinessProfile | null = null;
  locations: BusinessLocation[] = [];
  cities: City[] = [];
  selectedLocationId: number | null = null;
  loading = true;
  saving = false;
  profileLoadFailed = false;
  notice = '';
  error = '';

  form = {
    businessName: '',
    tagline: '',
    phone: '',
    whatsApp: '',
    email: '',
    address: '',
    about: '',
    website: '',
    isActive: true
  };

  locationForm: {
    addressLine: string;
    cityId: number | null;
    latitude: number | null;
    longitude: number | null;
    googleMapsUrl: string;
  } = this.emptyLocation();

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading = true;
    this.error = '';
    this.profileLoadFailed = false;
    forkJoin({
      profiles: this.http.get<BusinessProfile[]>(`${this.api}/BusinessProfile`).pipe(
        timeout(20000),
        catchError(error => {
          this.profileLoadFailed = true;
          this.error = this.getError(error, 'Business profiles could not be loaded.');
          return of([]);
        })
      ),
      locations: this.http.get<BusinessLocation[]>(`${this.api}/Location`).pipe(
        timeout(20000),
        catchError(error => {
          this.error = this.getError(error, 'Saved locations could not be loaded.');
          return of([]);
        })
      ),
      cities: this.http.get<City[]>(`${this.api}/City`).pipe(
        timeout(20000),
        catchError(error => {
          this.error = this.getError(error, 'Saved cities could not be loaded.');
          return of([]);
        })
      )
    }).subscribe(({ profiles, locations, cities }) => {
      this.locations = locations;
      this.cities = cities;
      this.profile = profiles
        .filter(profile => !profile.isDeleted)
        .sort((a, b) => new Date(b.createdAt).getTime() - new Date(a.createdAt).getTime())
        .find(profile => profile.isActive) ?? profiles.find(profile => !profile.isDeleted) ?? null;

      if (this.profile) {
        this.form = {
          businessName: this.profile.businessName,
          tagline: this.profile.tagline ?? '',
          phone: this.profile.phone ?? '',
          whatsApp: this.profile.whatsApp ?? '',
          email: this.profile.email ?? '',
          address: this.profile.address ?? '',
          about: this.profile.about ?? '',
          website: this.profile.website ?? '',
          isActive: this.profile.isActive
        };
        this.selectedLocationId = this.profile.locationId;
        if (this.profile.locationId !== null) {
          const location = locations.find(item => item.locationId === this.profile?.locationId);
          if (location) this.setLocationForm(location);
        }
      }

      this.loading = false;
      this.changeDetector.markForCheck();
    });
  }

  selectLocation(locationId: number | null): void {
    const location = this.locations.find(item => item.locationId === locationId);
    this.locationForm = location ? {
      addressLine: location.addressLine,
      cityId: location.cityId,
      latitude: location.latitude,
      longitude: location.longitude,
      googleMapsUrl: location.googleMapsUrl ?? ''
    } : this.emptyLocation();
  }

  save(): void {
    this.error = '';
    this.notice = '';
    if (!this.form.businessName.trim()) {
      this.error = 'Business name is required.';
      return;
    }

    if ((this.locationForm.latitude === null) !== (this.locationForm.longitude === null)) {
      this.error = 'Enter both coordinates or leave both empty.';
      return;
    }

    this.saving = true;
    this.saveLocation().pipe(
      switchMap(locationId => {
        const request = {
          ...this.form,
          locationId,
          businessName: this.form.businessName.trim(),
          isActive: this.form.isActive
        };
        return this.profile
          ? this.http.put(`${this.api}/BusinessProfile/${this.profile.businessProfileId}`, request)
          : this.http.post(`${this.api}/BusinessProfile`, request);
      })
    ).pipe(timeout(30000)).subscribe({
      next: () => {
        this.saving = false;
        this.notice = 'Business settings saved successfully.';
        this.changeDetector.markForCheck();
        this.load();
      },
      error: error => {
        this.saving = false;
        this.error = this.getError(error, 'Unable to save business settings.');
        this.changeDetector.markForCheck();
      }
    });
  }

  private saveLocation() {
    const addressLine = this.locationForm.addressLine.trim();
    if (!addressLine) return of(this.selectedLocationId);
    if (!this.locationForm.cityId) {
      return throwError(() => new Error('Select a saved city for the business location.'));
    }

    const request: LocationRequest = {
      addressLine,
      cityId: this.locationForm.cityId,
      areaId: null,
      pincodeId: null,
      latitude: this.locationForm.latitude,
      longitude: this.locationForm.longitude,
      googleMapsUrl: this.locationForm.googleMapsUrl.trim() || null
    };

    if (this.selectedLocationId !== null) {
      return this.http.put<void>(`${this.api}/Location/${this.selectedLocationId}`, request)
        .pipe(map(() => this.selectedLocationId));
    }

    return this.http.post<BusinessLocation>(`${this.api}/Location`, request)
      .pipe(map(location => location.locationId));
  }

  private setLocationForm(location: BusinessLocation): void {
    this.locationForm = {
      addressLine: location.addressLine,
      cityId: location.cityId,
      latitude: location.latitude,
      longitude: location.longitude,
      googleMapsUrl: location.googleMapsUrl ?? ''
    };
  }

  private emptyLocation(): typeof this.locationForm {
    return {
      addressLine: '',
      cityId: null,
      latitude: null,
      longitude: null,
      googleMapsUrl: ''
    };
  }

  private getError(error: unknown, fallback: string): string {
    if (error instanceof HttpErrorResponse && error.error?.message) {
      return error.error.message;
    }
    return error instanceof Error ? error.message : fallback;
  }
}
