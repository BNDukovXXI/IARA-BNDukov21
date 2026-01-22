import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { PermitService } from '../permit.service';
import { FormsModule } from '@angular/forms';

@Component({
    selector: 'app-permits',
    standalone: true,
    imports: [CommonModule, FormsModule],
    templateUrl: './permits.component.html',
    styleUrl: './permits.component.css'
})
export class PermitsComponent implements OnInit {
    permits: any[] = [];
    filteredPermits: any[] = [];
    searchTerm: string = '';
    expiringPermits: any[] = [];
    showExpiring = false;

    constructor(private permitService: PermitService) { }

    ngOnInit(): void {
        this.loadPermits();
        this.loadExpiringPermits();
    }

    loadPermits(): void {
        this.permitService.getPermits().subscribe(data => {
            this.permits = data;
            this.filterPermits();
        });
    }

    filterPermits(): void {
        if (!this.searchTerm) {
            this.filteredPermits = this.permits;
        } else {
            const term = this.searchTerm.toLowerCase();
            this.filteredPermits = this.permits.filter(p =>
                p.permitNumber.toLowerCase().includes(term) ||
                p.ship?.name?.toLowerCase().includes(term)
            );
        }
    }

    loadExpiringPermits(): void {
        this.permitService.getExpiringPermits(30).subscribe(data => {
            this.expiringPermits = data;
        });
    }

    toggleView(): void {
        this.showExpiring = !this.showExpiring;
    }

    addPermit(): void {
        alert('Функционалитетът за добавяне на разрешително ще бъде наличен скоро!');
    }

    editPermit(permit: any): void {
        alert(`Редактиране на разрешително за кораб: ${permit.ship?.name}`);
    }

    deletePermit(permit: any): void {
        if (confirm(`Сигурни ли сте, че искате да отнемете разрешително №${permit.permitNumber}?`)) {
            // Use suspend logic instead of delete for permits as per business logic usually, 
            // but here we have a delete button. Let's assume delete for now or suspend.
            // The UI says "Отнеми" which means Suspend.
            const reason = prompt('Моля въведете причина за отнемане:');
            if (reason) {
                this.permitService.suspendPermit(permit.id, reason).subscribe(() => {
                    this.loadPermits();
                    this.loadExpiringPermits();
                });
            }
        }
    }
}
