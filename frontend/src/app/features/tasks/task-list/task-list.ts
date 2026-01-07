import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { PageEvent } from '@angular/material/paginator';
import { Router } from '@angular/router';

import { Task as TaskService } from '../../../core/services/task';
import { Lookup as LookupService } from '../../../core/services/lookup';
import { Auth as AuthService } from '../../../core/auth/auth';
import { Notification as NotificationService } from '../../../shared/services/notification';

import type { TaskListItem } from '../../../core/models/task-list';
import type { LookupItem } from '../../../core/services/lookup';

import { MATERIAL_IMPORTS } from '../../../shared/material';

@Component({
  standalone: true,
  selector: 'app-task-list',
  imports: [CommonModule, ...MATERIAL_IMPORTS],
  templateUrl: './task-list.html',
  styleUrl: './task-list.scss',
})
export class TaskList implements OnInit {
  private readonly taskService = inject(TaskService);
  private readonly lookupService = inject(LookupService);
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);
  private readonly notification = inject(NotificationService);

  // ==========================
  // UI State
  // ==========================

  readonly tasks = signal<readonly TaskListItem[]>([]);
  readonly statuses = signal<readonly LookupItem[]>([]);

  pageIndex = 0; // MatPaginator is 0-based
  pageSize = 10;
  totalCount = 0;

  selectedStatusId?: number;
  selectedPriorityId?: number;

  readonly userEmail = this.authService.getUserEmailFromToken();
  readonly isAdminOrManager = this.authService.hasRole('Admin', 'Manager');

  readonly displayedColumns = this.buildDisplayedColumns();

  // Lookup streams (template-friendly)
  readonly priorities$ = this.lookupService.getPriorities();

  ngOnInit(): void {
    this.loadStatuses();
    this.loadTasks();
  }

  // ==========================
  // Pagination & Filters
  // ==========================

  applyFilters(): void {
    this.pageIndex = 0;
    this.loadTasks();
  }

  clearFilters(): void {
    this.selectedStatusId = undefined;
    this.selectedPriorityId = undefined;
    this.applyFilters();
  }

  onPageChange(event: PageEvent): void {
    this.pageIndex = event.pageIndex;
    this.pageSize = event.pageSize;
    this.loadTasks();
  }

  // ==========================
  // Navigation
  // ==========================

  add(): void {
    this.router.navigate(['/tasks/new']);
  }

  edit(id: string): void {
    this.router.navigate(['/tasks/edit', id]);
  }

  logout(): void {
    this.authService.logout();
  }

  // ==========================
  // Actions
  // ==========================

  delete(id: string): void {
    if (!confirm('Delete this task?')) {
      return;
    }

    this.taskService.delete(id).subscribe({
      next: () => {
        this.notification.success('Task deleted successfully');
        this.loadTasks();
      },
      error: () => {
        this.notification.error('Failed to delete. Please try again.');
      },
    });
  }

  onStatusChange(task: TaskListItem, newStatusId: number): void {
    if (task.statusId === newStatusId) {
      return;
    }

    this.taskService.updateTaskStatus(task.id, newStatusId).subscribe({
      next: () => {
        const status = this.statuses().find(s => s.id === newStatusId);
        if (status) {
          this.notification.success(`Status updated to ${status.name}`);
        }
      },
      error: () => {
        this.notification.error('Failed to update status. Please try again.');
      },
    });
  }

  // ==========================
  // Private helpers
  // ==========================

  private loadTasks(): void {
    this.taskService
      .getTasks({
        statusId: this.selectedStatusId,
        priorityId: this.selectedPriorityId,
        pageNumber: this.pageIndex + 1,
        pageSize: this.pageSize,
      })
      .subscribe(res => {
        this.tasks.set([...res.items]); // readonly → mutable copy
        this.totalCount = res.totalCount;
      });
  }

  private loadStatuses(): void {
    this.lookupService.getStatuses().subscribe(statuses => {
      this.statuses.set(statuses);
    });
  }

  private buildDisplayedColumns(): readonly string[] {
    const baseColumns = ['title', 'dueDate', 'assignedUserEmail', 'status', 'priority'];
    return this.authService.hasRole('Admin', 'Manager')
      ? [...baseColumns, 'actions']
      : baseColumns;
  }
}
