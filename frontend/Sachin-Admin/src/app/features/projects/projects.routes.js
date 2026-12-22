export const PROJECTS_ROUTES = [
    {
        path: '',
        loadComponent: () => import('./pages/project-list/project-list').then((m) => m.ProjectListComponent),
    },
];
