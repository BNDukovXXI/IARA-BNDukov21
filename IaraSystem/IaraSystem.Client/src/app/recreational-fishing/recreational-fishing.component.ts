import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RecreationalCatchService } from '../recreational-catch.service';
import { FormsModule } from '@angular/forms';

@Component({
    selector: 'app-recreational-fishing',
    standalone: true,
    imports: [CommonModule, FormsModule],
    templateUrl: './recreational-fishing.component.html',
    styleUrl: './recreational-fishing.component.css'
})
export class RecreationalFishingComponent implements OnInit {
    catches: any[] = [];

    newCatch = {
        ticketId: 1, // Default for demo
        fishType: '',
        quantityKg: 0,
        location: '',
        date: new Date().toISOString().substring(0, 10) // Today YYYY-MM-DD
    };

    constructor(private recService: RecreationalCatchService) { }

    ngOnInit(): void {
        this.loadCatches();
    }

    loadCatches(): void {
        this.recService.getAllCatches().subscribe(data => {
            this.catches = data;
        });
    }

    registerCatch(): void {
        const catchToSend = {
            ...this.newCatch,
            date: new Date(this.newCatch.date)
        };

        this.recService.registerCatch(catchToSend).subscribe(() => {
            this.loadCatches();
            alert('Уловът е регистриран успешно!');
            this.newCatch.fishType = '';
            this.newCatch.quantityKg = 0;
            this.newCatch.location = '';
        });
    }
}
