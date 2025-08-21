// src/app/components/employee-list/employee-list.component.ts
import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { EmployeeService } from '../employee.service';
import { Employee } from '../models/employee.model'

@Component({
  selector: 'app-employee-list',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './employee-list.component.html',
  styleUrls: ['./employee-list.component.css']

})
export class EmployeeListComponent implements OnInit {
  private service = inject(EmployeeService);
  employees: Employee[] = [];

  ngOnInit(): void {
    this.service.getAll().subscribe({
      next: res => this.employees = res
    });
  }
}
