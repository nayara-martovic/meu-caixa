import { inject, Injectable } from '@angular/core';
import { MatSnackBar } from '@angular/material/snack-bar';

@Injectable({ providedIn: 'root' })
export class SnackbarService {
  private readonly snackBar = inject(MatSnackBar);

  public showSuccess(message: string, duration = 5000): void {
    this.show(message, 'OK', duration);
  }

  private show(message: string, action?: string, duration = 5000): void {
    this.snackBar.open(message, action, {
      duration: duration,
    });
  }
}
