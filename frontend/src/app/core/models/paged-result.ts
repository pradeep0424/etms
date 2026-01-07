/**
 * Generic structure for paginated API responses.
 */
export interface PagedResult<T> {
  /** List of items for the current page */
  readonly items: readonly T[];

  /** Total number of records available */
  readonly totalCount: number;

  /** Current page number (1-based index) */
  readonly pageNumber: number;

  /** Number of items per page */
  readonly pageSize: number;
}
