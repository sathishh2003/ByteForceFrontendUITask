// src/app/components/employee-list/employee-list.component.ts
import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { EmployeeService } from '../employee.service';
import { Employee } from '../models/employee.model';

@Component({
  selector: 'app-employee-list',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './employee-list.component.html',
  styleUrls: ['./employee-list.component.css']
})
export class EmployeeListComponent implements OnInit {
  employees: Employee[] = [];

  constructor(private employeeService: EmployeeService) {}

  ngOnInit(): void {
    this.loadEmployees();
  }

  // Reusable method to fetch employees
  loadEmployees(): void {
    this.employeeService.getAll().subscribe({
      next: (data) => {
        this.employees = data.filter(emp => emp.isActive !== false);
        console.log("Employees array", this.employees);
      },
      error: (err) => {
        console.error('Error fetching employees:', err);
      }
    });
  }

  deactivateEmployee(id: number): void {
    if (!confirm("Are you sure you want to deactivate this employee?")) return;

    const payload = { isActive: false };

    this.employeeService.update(id, payload).subscribe({
      next: () => {
        alert('Employee deactivated successfully!');
        this.loadEmployees(); // Refresh from API
      },
      error: (err) => {
        console.error('Error deactivating employee:', err);
        alert('Failed to deactivate employee.');
      }
    });
  }
}
