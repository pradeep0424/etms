import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';

/**
 * Represents a simple lookup item.
 */
export interface LookupItem {
  readonly id: number;
  readonly name: string;
}

@Injectable({ providedIn: 'root' })
export class Lookup {
  private readonly baseUrl = environment.apiUrl;

  constructor(private readonly http: HttpClient) {}

  /**
   * Retrieves task statuses.
   */
  getStatuses() {
    return this.http.get<readonly LookupItem[]>(
      `${this.baseUrl}/lookups/statuses`
    );
  }

  /**
   * Retrieves task priorities.
   */
  getPriorities() {
    return this.http.get<readonly LookupItem[]>(
      `${this.baseUrl}/lookups/priorities`
    );
  }
}
