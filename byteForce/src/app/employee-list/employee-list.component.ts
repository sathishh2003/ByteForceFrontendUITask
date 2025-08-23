import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { EmployeeService } from '../employee.service';
import { Employee } from '../models/employee.model';
import { DynamicDialogComponent } from '../dynamic-dialog/dynamic-dialog.component';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-employee-list',
  standalone: true,
  imports: [CommonModule, RouterLink, MatDialogModule,FormsModule],
  templateUrl: './employee-list.component.html',
  styleUrls: ['./employee-list.component.css']
})
export class EmployeeListComponent implements OnInit {
  employees: Employee[] = [];
  searchText: string = '';

  constructor(
    private employeeService: EmployeeService,
    private dialog: MatDialog
  ) {}

   ngOnInit(): void {
    this.loadEmployees();
  }

   loadEmployees(): void {
    this.employeeService.getAll().subscribe({
      next: (data) => {
        this.employees = data.filter(emp => emp.isActive !== false);
      },
      error: (err) => {
        console.error('Error fetching employees:', err);
      }
    });
  }

    get filteredEmployees(): Employee[] {
    if (!this.searchText) return this.employees;
    const lower = this.searchText.toLowerCase();
    return this.employees.filter(e =>
      e.firstName?.toLowerCase().includes(lower) ||
      e.lastName?.toLowerCase().includes(lower) ||
      e.email?.toLowerCase().includes(lower)
    );
  }

deactivateEmployee(id: number): void {
  const dialogRef = this.dialog.open(DynamicDialogComponent, {
    data: {
      title: 'Confirm Deactivation',
      message: 'Are you sure you want to deactivate this employee?',
      type: 'confirm'
    }
  });

  dialogRef.afterClosed().subscribe(result => {
    if (result) {
      const employee = this.employees.find(e => e.employeeId === id);
      const payload = employee ? { ...employee, isActive: false } : null;

      this.employeeService.update(id, payload).subscribe({
        next: () => {
          this.dialog.open(DynamicDialogComponent, {
            data: {
              title: 'Success',
              message: 'Employee deactivated successfully!',
              type: 'message'
            }
          });
          this.loadEmployees();
        },
        error: () => {
          this.dialog.open(DynamicDialogComponent, {
            data: {
              title: 'Error',
              message: 'Failed to deactivate employee.',
              type: 'message'
            }
          });
        }
      });
    }
  });
}
}
