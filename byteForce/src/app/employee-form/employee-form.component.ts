import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { EmployeeService } from '../employee.service';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { DynamicDialogComponent } from '../dynamic-dialog/dynamic-dialog.component';

@Component({
  selector: 'app-employee-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, MatDialogModule],
  templateUrl: './employee-form.component.html',
  styleUrls: ['./employee-form.component.css']
})
export class EmployeeFormComponent implements OnInit {
  private fb = inject(FormBuilder);
  private service = inject(EmployeeService);
  private route = inject(ActivatedRoute);
  private dialog = inject(MatDialog);
  router = inject(Router);

  form = this.fb.group({
    firstName: ['', Validators.required],
    lastName: ['', Validators.required],
    email: ['', [Validators.required, Validators.email]],
    dateOfBirth: [''],
    isActive: [true]
  });

  isEdit = false;
  empId?: number;

  ngOnInit(): void {
    this.empId = Number(this.route.snapshot.paramMap.get('id'));
    if (this.empId) {
      this.isEdit = true;
      this.service.getById(this.empId).subscribe(emp => this.form.patchValue(emp));
    }
  }
onSubmit() {
  if (this.form.invalid) return;

  if (this.isEdit) {
    this.service.update(this.empId!, this.form.value).subscribe({
      next: () => {
        this.dialog.open(DynamicDialogComponent, {
          data: { title: 'Success', message: 'Data updated successfully!', type: 'message' }
        }).afterClosed().subscribe(() => {
          this.router.navigateByUrl('/employees');
        });
      },
      error: (err) => {
        console.error('Error updating employee:', err);

        let message = 'Failed to update data. Please try again!';
        if (err.status === 409) {   // <-- backend sends 409 when duplicate email
          message = 'Email already exists for another employee!';
        }

        this.dialog.open(DynamicDialogComponent, {
          data: { title: 'Error', message, type: 'message' }
        });
      }
    });
  } else {
    this.service.create(this.form.value).subscribe({
      next: (res) => {
        this.dialog.open(DynamicDialogComponent, {
          data: { title: 'Success', message: res, type: 'message' }
        }).afterClosed().subscribe(() => {
          this.router.navigate(['/employees']);
        });
      },
      error: (err) => {
        console.error('Error creating employee:', err);

        let message = 'Failed to create employee';
        if (err.status === 409) {
          message = 'Email already exists!';
        }

        this.dialog.open(DynamicDialogComponent, {
          data: { title: 'Error', message, type: 'message' }
        });
      }
    });
  }
}
}
