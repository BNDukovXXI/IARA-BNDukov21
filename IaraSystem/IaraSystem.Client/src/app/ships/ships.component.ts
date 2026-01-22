import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ShipService } from '../ship.service';

import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-ships',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="container">
      <h2>Регистър на Риболовни Кораби</h2>
      
      <div class="header-actions">
        <div class="filters">
          <input type="text" placeholder="Търсене по име или CFR..." [(ngModel)]="searchTerm" (input)="filterShips()" class="search-input">
          <button (click)="loadAll()">Всички Кораби</button>
          <button (click)="loadExpiring()">Изтичащи Разрешителни (30 Дни)</button>
        </div>
        <button class="add-btn" (click)="addShip()">+ Добави Кораб</button>
      </div>

      <table class="table">
        <thead>
          <tr>
            <th>Име</th>
            <th>CFR</th>
            <th>Вн. Маркировка</th>
            <th>Собственик</th>
            <th>Дължина</th>
            <th>Гориво</th>
            <th>Действия</th>
          </tr>
        </thead>
        <tbody>
          <tr *ngFor="let ship of filteredShips">
            <td>{{ship.name}}</td>
            <td>{{ship.cfr}}</td>
            <td>{{ship.externalMark}}</td>
            <td>{{ship.owner?.firstName}} {{ship.owner?.lastName}}</td>
            <td>{{ship.length}}m</td>
            <td>{{ship.fuelType}}</td>
            <td class="actions-cell">
              <button class="action-btn edit" title="Редактирай" (click)="editShip(ship)">✏️</button>
              <button class="action-btn delete" title="Изтрий" (click)="deleteShip(ship)">🗑️</button>
            </td>
          </tr>
        </tbody>
      </table>
    </div>
  `,
  styles: [`
    .container { padding: 20px; }
    .header-actions { display: flex; justify-content: space-between; align-items: center; margin-bottom: 20px; }
    .table { width: 100%; border-collapse: collapse; margin-top: 10px; }
    .table th, .table td { border: 1px solid #ddd; padding: 12px 8px; text-align: left; }
    .table th { background-color: #f8f9fa; font-weight: 600; }
    .filters { gap: 10px; display: flex; }
    button { padding: 8px 16px; cursor: pointer; border: 1px solid #ccc; background: white; border-radius: 4px; }
    button:hover { background: #f0f0f0; }
    .add-btn { background-color: #28a745; color: white; border: none; font-weight: bold; }
    .add-btn:hover { background-color: #218838; }
    .actions-cell { white-space: nowrap; }
    .action-btn { padding: 4px 8px; margin-right: 5px; border: none; background: transparent; font-size: 1.2em; }
    .action-btn:hover { transform: scale(1.1); background: transparent; }
    .search-input { padding: 8px; border: 1px solid #ccc; border-radius: 4px; width: 250px; }
  `]
})
export class ShipsComponent implements OnInit {
  ships: any[] = [];
  filteredShips: any[] = [];
  searchTerm: string = '';

  constructor(private shipService: ShipService) { }

  ngOnInit() {
    this.loadAll();
  }

  loadAll() {
    this.shipService.getShips().subscribe(data => {
      this.ships = data;
      this.filterShips();
    });
  }

  filterShips() {
    if (!this.searchTerm) {
      this.filteredShips = this.ships;
    } else {
      const term = this.searchTerm.toLowerCase();
      this.filteredShips = this.ships.filter(s =>
        s.name.toLowerCase().includes(term) ||
        s.cfr.toLowerCase().includes(term)
      );
    }
  }

  loadExpiring() {
    this.shipService.getExpiringShips(30).subscribe(data => {
      this.ships = data;
      this.filterShips();
    });
  }

  addShip() {
    alert('Функционалността за добавяне на кораб ще бъде налична скоро!');
  }

  editShip(ship: any) {
    alert(`Редактиране на кораб: ${ship.name}`);
  }

  deleteShip(ship: any) {
    if (confirm(`Сигурни ли сте, че искате да изтриете кораб ${ship.name}?`)) {
      this.shipService.deleteShip(ship.id).subscribe(() => {
        this.loadAll();
      });
    }
  }
}
