import { __decorate } from "tslib";
import { ChangeDetectorRef, Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { AuthService } from '../../../../core/services/auth.service';
let LoginComponent = class LoginComponent {
    authService = inject(AuthService);
    router = inject(Router);
    changeDetector = inject(ChangeDetectorRef);
    email = '';
    password = '';
    errorMessage = '';
    isLoading = false;
    login() {
        if (!this.email || !this.password) {
            this.errorMessage = 'Please enter email and password.';
            return;
        }
        this.errorMessage = '';
        this.isLoading = true;
        this.authService.login({
            email: this.email,
            password: this.password
        }).subscribe({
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
};
LoginComponent = __decorate([
    Component({
        selector: 'app-login',
        standalone: true,
        imports: [CommonModule, FormsModule],
        templateUrl: './login.html',
        styleUrl: './login.css'
    })
], LoginComponent);
export { LoginComponent };
