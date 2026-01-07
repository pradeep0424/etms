import type { TaskCreateRequest } from './task-create';

/**
 * Payload used to update an existing task.
 * Extends TaskCreateRequest since update shares the same editable fields.
 */
export interface TaskUpdateRequest extends TaskCreateRequest {}
