import type { Routes } from '@angular/router';
import { authGuard } from './core/auth/auth.guard';

export const routes: Routes = [
  {
    path: 'login',
    loadComponent: () =>
      import('./features/auth/login/login').then(m => m.Login),
  },
  {
    path: 'tasks',
    canActivate: [authGuard],
    children: [
      {
        path: '',
        loadComponent: () =>
          import('./features/tasks/task-list/task-list').then(
            m => m.TaskList
          ),
      },
      {
        path: 'new',
        loadComponent: () =>
          import('./features/tasks/task-form/task-form').then(
            m => m.TaskForm
          ),
      },
      {
        path: 'edit/:id',
        loadComponent: () =>
          import('./features/tasks/task-form/task-form').then(
            m => m.TaskForm
          ),
      },
    ],
  },
  {
    path: '**',
    redirectTo: 'login',
    pathMatch: 'full',
  },
];
