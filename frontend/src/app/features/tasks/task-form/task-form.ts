import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';

import { Task as TaskService } from '../../../core/services/task';
import { Notification as NotificationService } from '../../../shared/services/notification';
import { MATERIAL_IMPORTS } from '../../../shared/material';

import type { TaskUpdateRequest } from '../../../core/models/task-update';
import type { UserLookup } from '../../../core/services/task';

@Component({
  standalone: true,
  selector: 'app-task-form',
  imports: [CommonModule, ReactiveFormsModule, ...MATERIAL_IMPORTS],
  templateUrl: './task-form.html',
  styleUrl: './task-form.scss',
})
export class TaskForm implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly taskService = inject(TaskService);
  private readonly notification = inject(NotificationService);

  readonly taskId: string | null = this.route.snapshot.paramMap.get('id');

  readonly form = this.fb.nonNullable.group({
    title: ['', Validators.required],
    description: [''],
    dueDate: ['', Validators.required],
    statusId: [1, Validators.required],
    priorityId: [1, Validators.required],
    assignedUserId: [null as string | null],
  });

  users: readonly UserLookup[] = [];

  ngOnInit(): void {
    this.loadUsers();

    if (this.taskId) {
      this.loadTaskForEdit(this.taskId);
    }
  }

  /**
   * Saves the task (create or update).
   */
  save(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const payload = this.mapFormToDto();

    if (this.taskId) {
      this.updateTask(this.taskId, payload);
    } else {
      this.createTask(payload);
    }
  }

  /**
   * Navigates back to task list.
   */
  goBack(): void {
    this.router.navigate(['/tasks']);
  }

  // ==========================
  // Private helpers
  // ==========================

  private loadUsers(): void {
    this.taskService.getUsers().subscribe(users => {
      this.users = users;
    });
  }

  private loadTaskForEdit(taskId: string): void {
    this.taskService.getById(taskId).subscribe(task => {
      this.form.patchValue(task);
    });
  }

  private mapFormToDto(): TaskUpdateRequest {
    const formValue = this.form.getRawValue();

    return {
      title: formValue.title,
      description: formValue.description || undefined,
      dueDate: formValue.dueDate,
      statusId: formValue.statusId,
      priorityId: formValue.priorityId,
      assignedUserId: formValue.assignedUserId || null,
    };
  }

  private createTask(payload: TaskUpdateRequest): void {
    this.taskService.create(payload).subscribe({
      next: () => {
        this.notification.success('Task created successfully');
        this.router.navigate(['/tasks']);
      },
      error: () => this.notification.error(),
    });
  }

  private updateTask(taskId: string, payload: TaskUpdateRequest): void {
    this.taskService.update(taskId, payload).subscribe({
      next: () => {
        this.notification.success('Task updated successfully');
        this.router.navigate(['/tasks']);
      },
      error: () => this.notification.error(),
    });
  }
}
