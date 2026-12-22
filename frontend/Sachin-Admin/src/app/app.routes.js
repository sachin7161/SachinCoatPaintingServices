import { adminGuard } from './core/guards/admin.guard';
import { authGuard } from './core/guards/auth.guard';
const publicPage = () => import('./features/public/public-site/public-site')
    .then(module => module.PublicSiteComponent);
export const routes = [
    { path: '', loadComponent: publicPage },
    { path: 'about', loadComponent: publicPage },
    { path: 'services', loadComponent: publicPage },
    { path: 'projects', loadComponent: publicPage },
    { path: 'before-after', loadComponent: publicPage },
    { path: 'quotation', loadComponent: publicPage },
    { path: 'booking', loadComponent: publicPage },
    { path: 'contact', loadComponent: publicPage },
    {
        path: 'auth/login',
        loadComponent: () => import('./features/authentication/pages/login/login')
            .then(module => module.LoginComponent)
    },
    {
        path: 'admin',
        canActivate: [authGuard, adminGuard],
        canActivateChild: [authGuard, adminGuard],
        loadComponent: () => import('./layouts/main-layout/main-layout')
            .then(module => module.MainLayoutComponent),
        children: [
            {
                path: '',
                loadComponent: () => import('./features/dashboard/pages/dashboard.list/dashboard')
                    .then(module => module.DashboardComponent)
            },
            {
                path: 'projects',
                loadChildren: () => import('./features/projects/projects.routes')
                    .then(module => module.PROJECTS_ROUTES)
            },
            {
                path: 'services',
                loadComponent: () => import('./features/management/service-management/service-management')
                    .then(module => module.ServiceManagementComponent)
            },
            {
                path: 'customers',
                loadComponent: () => import('./features/management/customer-management/customer-management')
                    .then(module => module.CustomerManagementComponent)
            },
            {
                path: 'bookings',
                loadComponent: () => import('./features/management/enquiry-management/enquiry-management')
                    .then(module => module.EnquiryManagementComponent)
            },
            {
                path: 'quotations',
                loadComponent: () => import('./features/management/enquiry-management/enquiry-management')
                    .then(module => module.EnquiryManagementComponent)
            },
            { path: 'enquiries', redirectTo: 'bookings' },
            {
                path: 'contacts',
                loadComponent: () => import('./features/management/contact-management/contact-management')
                    .then(module => module.ContactManagementComponent)
            },
            {
                path: 'settings',
                loadComponent: () => import('./features/management/settings-management/settings-management')
                    .then(module => module.SettingsManagementComponent)
            }
        ]
    },
    { path: '**', redirectTo: '' }
];
