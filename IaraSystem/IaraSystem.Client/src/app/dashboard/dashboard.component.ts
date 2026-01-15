import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, RouterLink],
  template: `
    <div class="dashboard-container">
      <h1>IARA Information System</h1>
      <div class="cards">
        <div class="card" routerLink="/ships">
          <h2>Ships & Registers</h2>
          <p>Manage fishing vessels, owners, and permits.</p>
        </div>
        <div class="card" routerLink="/inspections">
          <h2>Inspections</h2>
          <p>Record and view inspections and violations.</p>
        </div>
        <div class="card" routerLink="/reports">
          <h2>Recreational Fishing</h2>
          <p>Issue tickets and log recreational catches.</p>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .dashboard-container { padding: 20px; }
    .cards { display: flex; gap: 20px; margin-top: 20px; }
    .card { 
      border: 1px solid #ccc; 
      padding: 20px; 
      border-radius: 8px; 
      width: 300px;
      cursor: pointer;
      &:hover { background-color: #f9f9f9; }
    }
  `]
})
export class DashboardComponent { }
