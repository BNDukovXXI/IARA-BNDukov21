import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ShipService } from '../ship.service';

@Component({
  selector: 'app-ships',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="container">
      <h2>Fishing Ships Register</h2>
      
      <div class="filters">
        <button (click)="loadAll()">All Ships</button>
        <button (click)="loadExpiring()">Expiring Permits (30 Days)</button>
      </div>

      <table class="table">
        <thead>
          <tr>
            <th>Name</th>
            <th>CFR</th>
            <th>Ext Mark</th>
            <th>Owner</th>
            <th>Length</th>
            <th>Fuel Type</th>
          </tr>
        </thead>
        <tbody>
          <tr *ngFor="let ship of ships">
            <td>{{ship.Name}}</td>
            <td>{{ship.CFR}}</td>
            <td>{{ship.ExternalMark}}</td>
            <td>{{ship.Owner?.FirstName}} {{ship.Owner?.LastName}}</td>
            <td>{{ship.Length}}m</td>
            <td>{{ship.FuelType}}</td>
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
    .filters { gap: 10px; display: flex; }
    button { padding: 8px 16px; cursor: pointer; }
  `]
})
export class ShipsComponent implements OnInit {
  ships: any[] = [];

  constructor(private shipService: ShipService) { }

  ngOnInit() {
    this.loadAll();
  }

  loadAll() {
    this.shipService.getShips().subscribe(data => this.ships = data);
  }

  loadExpiring() {
    this.shipService.getExpiringShips(30).subscribe(data => this.ships = data);
  }
}
