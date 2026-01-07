import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import type { PagedResult } from '../models/paged-result';
import type { TaskListItem } from '../models/task-list';
import type { TaskCreateRequest } from '../models/task-create';
import type { TaskUpdateRequest } from '../models/task-update';
import { environment } from '../../../environments/environment';

/**
 * Filter options for retrieving paged tasks.
 */
export interface TaskQueryFilter {
  readonly statusId?: number;
  readonly priorityId?: number;
  readonly pageNumber: number;
  readonly pageSize: number;
}

/**
 * Represents a user lookup item.
 */
export interface UserLookup {
  readonly id: string;
  readonly email: string;
}

@Injectable({ providedIn: 'root' })
export class Task {
  private readonly baseUrl = environment.apiUrl;

  constructor(private readonly http: HttpClient) {}

  /**
   * Retrieves a paginated list of tasks based on filter criteria.
   */
  getTasks(filter: TaskQueryFilter) {
    let params = new HttpParams()
      .set('pageNumber', filter.pageNumber)
      .set('pageSize', filter.pageSize);

    if (filter.statusId !== undefined) {
      params = params.set('statusId', filter.statusId);
    }

    if (filter.priorityId !== undefined) {
      params = params.set('priorityId', filter.priorityId);
    }

    return this.http.get<PagedResult<TaskListItem>>(
      `${this.baseUrl}/tasks`,
      { params }
    );
  }

  /**
   * Retrieves a task by its identifier.
   */
  getById(id: string) {
    return this.http.get<TaskListItem>(`${this.baseUrl}/tasks/${id}`);
  }

  /**
   * Creates a new task.
   */
  create(task: TaskCreateRequest) {
    return this.http.post<void>(`${this.baseUrl}/tasks`, task);
  }

  /**
   * Updates an existing task.
   */
  update(id: string, task: TaskUpdateRequest) {
    return this.http.put<void>(`${this.baseUrl}/tasks/${id}`, task);
  }

  /**
   * Updates only the status of a task.
   */
  updateTaskStatus(taskId: string, statusId: number) {
    return this.http.patch<void>(
      `${this.baseUrl}/tasks/${taskId}/status`,
      { statusId }
    );
  }

  /**
   * Deletes a task.
   */
  delete(id: string) {
    return this.http.delete<void>(`${this.baseUrl}/tasks/${id}`);
  }

  /**
   * Retrieves users for task assignment.
   */
  getUsers() {
    return this.http.get<readonly UserLookup[]>(
      `${this.baseUrl}/users`
    );
  }
}
