import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReportService } from '../report.service';

@Component({
    selector: 'app-reports',
    standalone: true,
    imports: [CommonModule],
    template: `
    <div class="container">
      <h2>System Reports</h2>
      
      <div class="tabs">
        <button (click)="activeTab = 'fishermen'" [class.active]="activeTab === 'fishermen'">Top Fishermen</button>
        <button (click)="activeTab = 'stats'" [class.active]="activeTab === 'stats'">Ship Statistics</button>
        <button (click)="activeTab = 'carbon'" [class.active]="activeTab === 'carbon'">Carbon Footprint</button>
      </div>

      <div *ngIf="activeTab === 'fishermen'" class="report-content">
        <h3>Top Recreational Fishermen (Last Year)</h3>
        <ul>
          <li *ngFor="let f of topFishermen">
            <strong>{{f.name}}</strong> (Ticket: {{f.ticketId}}) - {{f.totalCatchKg}} kg
          </li>
        </ul>
      </div>

      <div *ngIf="activeTab === 'stats'" class="report-content">
        <h3>Ship Statistics</h3>
        <table class="table">
          <thead>
            <tr>
              <th>Ship</th>
              <th>Trips</th>
              <th>Avg Duration (h)</th>
              <th>Total Catch (kg)</th>
              <th>Max Catch/Trip (kg)</th>
            </tr>
          </thead>
          <tbody>
            <tr *ngFor="let s of shipStats">
              <td>{{s.shipName}}</td>
              <td>{{s.tripCount}}</td>
              <td>{{s.avgDurationHours | number:'1.1-2'}}</td>
              <td>{{s.totalCatchKg}}</td>
              <td>{{s.maxCatchKg}}</td>
            </tr>
          </tbody>
        </table>
      </div>

      <div *ngIf="activeTab === 'carbon'" class="report-content">
        <h3>Ecological Footprint</h3>
        <table class="table">
          <thead>
            <tr>
              <th>Ship</th>
              <th>Liters Fuel / Kg Fish</th>
            </tr>
          </thead>
          <tbody>
            <tr *ngFor="let c of carbonStats">
              <td>{{c.shipName}}</td>
              <td>{{c.carbonFootprintPerKg | number:'1.2-2'}} L/kg</td>
            </tr>
          </tbody>
        </table>
      </div>
    </div>
  `,
    styles: [`
    .container { padding: 20px; }
    .tabs { display: flex; gap: 10px; margin-bottom: 20px; }
    button { padding: 10px 20px; cursor: pointer; background: #eee; border: none; }
    button.active { background: #007bff; color: white; }
    .table { width: 100%; border-collapse: collapse; }
    .table th, .table td { border: 1px solid #ddd; padding: 8px; text-align: left; }
  `]
})
export class ReportsComponent implements OnInit {
    activeTab = 'fishermen';
    topFishermen: any[] = [];
    shipStats: any[] = [];
    carbonStats: any[] = [];

    constructor(private reportService: ReportService) { }

    ngOnInit() {
        this.reportService.getTopFishermen().subscribe(data => this.topFishermen = data);
        this.reportService.getShipStats().subscribe(data => this.shipStats = data);
        this.reportService.getCarbonFootprint().subscribe(data => this.carbonStats = data);
    }
}
