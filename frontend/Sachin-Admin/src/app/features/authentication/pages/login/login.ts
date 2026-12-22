
import { ChangeDetectorRef, Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { CommonModule } from '@angular/common';

import { AuthService } from '../../../../core/services/auth.service';
import { timeout } from 'rxjs';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule,FormsModule],
  templateUrl: './login.html',
  styleUrl: './login.css'
})
export class LoginComponent {

  private authService = inject(AuthService);
  private router = inject(Router);
  private readonly changeDetector = inject(ChangeDetectorRef);

  email = '';
  password = '';

  errorMessage = '';
  isLoading = false;

  login(): void {

    if (!this.email || !this.password) {
      this.errorMessage = 'Please enter email and password.';
      return;
    }

    this.errorMessage = '';
    this.isLoading = true;

    this.authService.login({
      email: this.email,
      password: this.password
    }).pipe(timeout(20000)).subscribe({

      next: () => {
        this.isLoading = false;
        this.changeDetector.markForCheck();
        this.router.navigate(['/admin']);
      },

      error: (error) => {
        this.isLoading = false;
        console.error('Login failed:', error);
        this.errorMessage = 'Invalid email or password.';
        this.changeDetector.markForCheck();
      }

    });
  }
}
