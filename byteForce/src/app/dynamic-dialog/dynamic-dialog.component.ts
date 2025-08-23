import { Component, Inject } from '@angular/core';
import { MAT_DIALOG_DATA, MatDialogRef, MatDialogModule } from '@angular/material/dialog';
import { MatButtonModule } from '@angular/material/button';
import { CommonModule } from '@angular/common';

export type DialogType = 'message' | 'confirm';

@Component({
  selector: 'app-dynamic-dialog',
  standalone: true,
  imports: [CommonModule, MatDialogModule, MatButtonModule],
  template: `
    <h2 mat-dialog-title>{{ data.title }}</h2>
    <mat-dialog-content>
      <p>{{ data.message }}</p>
    </mat-dialog-content>
    <mat-dialog-actions align="end">
      <!-- Confirmation dialog -->
      <ng-container *ngIf="data.type === 'confirm'; else messageButtons">
        <button mat-button (click)="close(false)">No</button>
        <button mat-raised-button color="primary" (click)="close(true)">Yes</button>
      </ng-container>

      <!-- Message dialog -->
      <ng-template #messageButtons>
        <button mat-raised-button color="primary" (click)="close(true)">OK</button>
      </ng-template>
    </mat-dialog-actions>
  `
})
export class DynamicDialogComponent {
  constructor(
    private dialogRef: MatDialogRef<DynamicDialogComponent>,
    @Inject(MAT_DIALOG_DATA)
    public data: { title: string; message: string; type: DialogType }
  ) {}

  close(result: boolean): void {
    this.dialogRef.close(result);
  }
}
