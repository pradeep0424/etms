import { Injectable, inject } from '@angular/core';
import { MatSnackBar, MatSnackBarConfig } from '@angular/material/snack-bar';

type NotificationType = 'success' | 'error';

const DEFAULT_SUCCESS_DURATION = 2500;
const DEFAULT_ERROR_DURATION = 3000;

@Injectable({ providedIn: 'root' })
export class Notification {
  private readonly snackBar = inject(MatSnackBar);

  /**
   * Shows a success notification.
   */
  success(message: string): void {
    this.open(message, 'OK', {
      duration: DEFAULT_SUCCESS_DURATION,
      panelClass: ['success-snackbar'],
    });
  }

  /**
   * Shows an error notification.
   */
  error(message = 'Something went wrong. Please try again.'): void {
    this.open(message, 'Close', {
      duration: DEFAULT_ERROR_DURATION,
      panelClass: ['error-snackbar'],
    });
  }

  /**
   * Centralized snackbar configuration handler.
   */
  private open(
    message: string,
    action: string,
    config: MatSnackBarConfig
  ): void {
    this.snackBar.open(message, action, {
      horizontalPosition: 'right',
      verticalPosition: 'bottom',
      ...config,
    });
  }
}
