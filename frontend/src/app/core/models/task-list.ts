/**
 * Represents a task item in task list views.
 */
export interface TaskListItem {
  /** Unique identifier of the task */
  readonly id: string;

  /** Task title */
  readonly title: string;

  /** Optional detailed description */
  readonly description?: string;

  /** Task due date in ISO 8601 format */
  readonly dueDate: string;

  /** Human-readable task status */
  readonly status: string;

  /** Identifier for task status */
  readonly statusId: number;

  /** Human-readable priority */
  readonly priority: string;

  /** Email of the assigned user (if any) */
  readonly assignedUserEmail?: string;
}
