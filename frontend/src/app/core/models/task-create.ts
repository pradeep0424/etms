/**
 * Payload used to create a new task.
 */
export interface TaskCreateRequest {
  /** Short, descriptive title of the task */
  readonly title: string;

  /** Optional detailed description */
  readonly description?: string;

  /** Task due date in ISO 8601 format (YYYY-MM-DD or full ISO string) */
  readonly dueDate: string;

  /** Identifier for task status */
  readonly statusId: number;

  /** Identifier for task priority */
  readonly priorityId: number;

  /** Assigned user identifier (nullable if unassigned) */
  readonly assignedUserId?: string | null;
}
