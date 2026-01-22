import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-inspections',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './inspections.component.html',
  styleUrl: './inspections.component.css'
})
export class InspectionsComponent implements OnInit {
  inspections: any[] = [];
  filteredInspections: any[] = [];
  selectedType: string = 'All';
  searchTerm: string = '';
  inspectionTypeMap: { [key: string]: string } = {
    'Ship': 'Кораб',
    'Recreational': 'Любителски',
    'Store': 'Магазин',
    'Transport': 'Транспорт',
    'All': 'Всички'
  };

  constructor(private http: HttpClient) { }

  ngOnInit() {
    this.loadInspections();
  }

  loadInspections() {
    this.http.get<any[]>('/api/inspections').subscribe(data => {
      this.inspections = data;
      this.filterInspections();
    });
  }

  filterInspections() {
    let filtered = this.inspections;

    // Filter by type
    if (this.selectedType !== 'All') {
      filtered = filtered.filter(i => i.inspectionType === this.selectedType);
    }

    // Filter by search term
    if (this.searchTerm) {
      const term = this.searchTerm.toLowerCase();
      filtered = filtered.filter(i =>
        i.inspectorName.toLowerCase().includes(term) ||
        i.location.toLowerCase().includes(term) ||
        (i.ship?.name && i.ship.name.toLowerCase().includes(term))
      );
    }

    this.filteredInspections = filtered;
  }

  addInspection() {
    alert('Функционалитетът за създаване на нова инспекция ще бъде наличен скоро!');
  }

  editInspection(inspection: any) {
    alert(`Редактиране на инспекция от дата: ${new Date(inspection.inspectionDate).toLocaleDateString()}`);
  }

  deleteInspection(inspection: any) {
    if (confirm('Сигурни ли сте, че искате да изтриете този запис за инспекция?')) {
      alert('Записът беше изтрит успешно (симулация)!');
      // In a real implementation we would call logic to delete from DB
      this.inspections = this.inspections.filter(i => i !== inspection);
      this.filterInspections();
    }
  }
}
