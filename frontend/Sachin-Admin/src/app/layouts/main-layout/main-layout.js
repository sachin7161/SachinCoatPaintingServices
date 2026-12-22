import { __decorate } from "tslib";
import { ChangeDetectorRef, Component, inject } from '@angular/core';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';
let MainLayoutComponent = class MainLayoutComponent {
    auth = inject(AuthService);
    router = inject(Router);
    changeDetector = inject(ChangeDetectorRef);
    get fullName() {
        return this.auth.getFullName() ?? 'Administrator';
    }
    logout() {
        this.auth.signOut().subscribe({
            next: () => void this.router.navigate(['/auth/login']),
            error: () => {
                this.auth.logout();
                this.changeDetector.markForCheck();
                void this.router.navigate(['/auth/login']);
            }
        });
    }
};
MainLayoutComponent = __decorate([
    Component({
        selector: 'app-main-layout',
        standalone: true,
        imports: [RouterOutlet, RouterLink, RouterLinkActive],
        templateUrl: './main-layout.html',
        styleUrl: './main-layout.css'
    })
], MainLayoutComponent);
export { MainLayoutComponent };
