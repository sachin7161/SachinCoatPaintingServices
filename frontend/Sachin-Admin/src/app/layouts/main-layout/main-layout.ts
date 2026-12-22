
import { ChangeDetectorRef, Component, inject } from '@angular/core';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-main-layout',
  standalone: true,
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  templateUrl: './main-layout.html',
  styleUrl: './main-layout.css'
})
export class MainLayoutComponent {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  private readonly changeDetector = inject(ChangeDetectorRef);

  get fullName(): string {
    return this.auth.getFullName() ?? 'Administrator';
  }

  logout(): void {
    this.auth.signOut().subscribe({
      next: () => void this.router.navigate(['/auth/login']),
      error: () => {
        this.auth.logout();
        this.changeDetector.markForCheck();
        void this.router.navigate(['/auth/login']);
      }
    });
  }
}
