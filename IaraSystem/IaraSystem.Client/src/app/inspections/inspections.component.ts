import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';

@Component({
    selector: 'app-inspections',
    standalone: true,
    imports: [CommonModule],
    template: `
    <div class="container">
      <h2>Inspections Log</h2>
      <table class="table">
        <thead>
          <tr>
            <th>Date</th>
            <th>Ship</th>
            <th>Inspector</th>
            <th>Location</th>
            <th>Status</th>
            <th>Fine</th>
          </tr>
        </thead>
        <tbody>
          <tr *ngFor="let insp of inspections">
            <td>{{insp.inspectionDate | date:'shortDate'}}</td>
            <td>{{insp.ship?.name || 'Unknown'}}</td>
            <td>{{insp.inspectorName}}</td>
            <td>{{insp.location}}</td>
            <td [style.color]="insp.isViolating ? 'red' : 'green'">
              {{insp.isViolating ? 'VIOLATION' : 'OK'}}
              <div *ngIf="insp.isViolating"><small>{{insp.violationDescription}}</small></div>
            </td>
            <td>{{insp.fineAmount ? (insp.fineAmount | currency) : '-'}}</td>
          </tr>
        </tbody>
      </table>
    </div>
  `,
    styles: [`
    .container { padding: 20px; }
    .table { width: 100%; border-collapse: collapse; margin-top: 20px; }
    .table th, .table td { border: 1px solid #ddd; padding: 8px; text-align: left; }
    .table th { background-color: #f2f2f2; }
  `]
})
export class InspectionsComponent implements OnInit {
    inspections: any[] = [];

    constructor(private http: HttpClient) { }

    ngOnInit() {
        // We didn't create a dedicated service for this, so calling http directly for now
        this.http.get<any[]>('/api/inspections').subscribe(data => this.inspections = data);
    }
}
