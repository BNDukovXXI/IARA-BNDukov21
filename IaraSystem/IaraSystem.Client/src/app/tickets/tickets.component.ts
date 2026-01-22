import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { TicketService } from '../ticket.service';
import { FormsModule } from '@angular/forms';

@Component({
    selector: 'app-tickets',
    standalone: true,
    imports: [CommonModule, FormsModule],
    templateUrl: './tickets.component.html',
    styleUrl: './tickets.component.css'
})
export class TicketsComponent implements OnInit {
    tickets: any[] = [];
    filteredTickets: any[] = [];
    searchTerm: string = '';
    ticketTypeMap: { [key: string]: string } = {
        'Standard': 'Стандартен',
        'Under14': 'Под 14 г.',
        'Elderly': 'Възрастни',
        'Disabled': 'Инвалиди'
    };

    // New ticket form
    newTicket = {
        personId: 1, // Default to first person for demo
        ticketType: 'Standard',
        ageCategory: 'Adult',
        validityDays: 7,
        purchaseMethod: 'Online'
    };
    calculatedPrice: any = { price: 0 };

    constructor(private ticketService: TicketService) { }

    ngOnInit(): void {
        this.loadTickets();
        this.calculatePrice();
    }

    loadTickets(): void {
        this.ticketService.getTickets().subscribe(data => {
            this.tickets = data;
            this.filterTickets();
        });
    }

    filterTickets(): void {
        if (!this.searchTerm) {
            this.filteredTickets = this.tickets;
        } else {
            const term = this.searchTerm.toLowerCase();
            this.filteredTickets = this.tickets.filter(t =>
                (t.person?.firstName + ' ' + t.person?.lastName).toLowerCase().includes(term)
            );
        }
    }

    onTypeChange(): void {
        switch (this.newTicket.ticketType) {
            case 'Standard':
                this.newTicket.ageCategory = 'Adult';
                break;
            case 'Under14':
                this.newTicket.ageCategory = 'Under14';
                break;
            case 'Elderly':
                this.newTicket.ageCategory = 'Elderly';
                break;
            case 'Disabled':
                this.newTicket.ageCategory = 'Disabled';
                break;
        }
        this.calculatePrice();
    }

    calculatePrice(): void {
        this.ticketService.calculatePrice(this.newTicket.ageCategory, this.newTicket.validityDays)
            .subscribe(price => this.calculatedPrice = price);
    }

    purchaseTicket(): void {
        const ticketToBuy = {
            ...this.newTicket,
            validFrom: new Date(),
            validTo: new Date(), // Logic on server usually creates this but let's send basics
            price: this.calculatedPrice
        };

        // In real app we'd let server handle dates
        this.ticketService.purchaseTicket(ticketToBuy).subscribe(() => {
            this.loadTickets();
            alert('Билетът е закупен успешно!');
        });
    }

    editTicket(ticket: any) {
        alert(`Редактиране на билет #${ticket.id}`);
    }

    deleteTicket(ticket: any) {
        if (confirm(`Сигурни ли сте, че искате да анулирате билет #${ticket.id}?`)) {
            // TicketService needs delete method checking...
            // If not exists, we'll implement stub. 
            // Assuming it doesn't exist based on previous checks.
            alert('Функционалността за анулиране ще бъде налична скоро!');
        }
    }

    printTicket(ticket: any) {
        window.print();
    }
}
