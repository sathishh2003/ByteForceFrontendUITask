// src/app/components/employee-form/employee-form.component.ts
import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { EmployeeService } from '../employee.service';

@Component({
  selector: 'app-employee-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './employee-form.component.html',
  styleUrls: ['./employee-form.component.css']

})
export class EmployeeFormComponent implements OnInit {
  private fb = inject(FormBuilder);
  private service = inject(EmployeeService);
  private route = inject(ActivatedRoute);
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
        alert("Data Updated successfully!");
      this.router.navigateByUrl('/employees');
      },
      error: (err) => {
        console.error('Error updating employee:', err);
        alert('Failed to update data. Please try again!');
      }
    });

    } else {
     this.service.create(this.form.value).subscribe({
  next: (res) => {
    alert(res); 
    this.router.navigate(['/employees']);
  },
  error: (err) => {
    console.error('Error creating employee:', err);
    alert('Failed to create employee');
  }
  });

    }
  }
}
