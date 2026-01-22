import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FishingTripService } from '../fishing-trip.service';
import { FormsModule } from '@angular/forms';

@Component({
    selector: 'app-fishing-trips',
    standalone: true,
    imports: [CommonModule, FormsModule],
    templateUrl: './fishing-trips.component.html',
    styleUrl: './fishing-trips.component.css'
})
export class FishingTripsComponent implements OnInit {
    trips: any[] = [];
    selectedTrip: any = null;

    newCatch = {
        fishType: '',
        quantityKg: 0
    };

    constructor(private tripService: FishingTripService) { }

    ngOnInit(): void {
        this.loadTrips();
    }

    loadTrips(): void {
        this.tripService.getFishingTrips().subscribe(data => {
            this.trips = data;
        });
    }

    selectTrip(trip: any): void {
        this.selectedTrip = trip;
    }

    addCatch(): void {
        if (!this.selectedTrip) return;

        this.tripService.addCatch(this.selectedTrip.id, {
            fishingTripId: this.selectedTrip.id,
            ...this.newCatch
        }).subscribe(() => {
            this.loadTrips(); // Reload to see new catch
            alert('Уловът е добавен успешно!');
            this.newCatch = { fishType: '', quantityKg: 0 };
        });
    }

    completeTrip(trip: any): void {
        if (!confirm('Сигурни ли сте, че искате да приключите този излет?')) return;

        this.tripService.completeTrip(trip.id).subscribe(() => {
            this.loadTrips();
        });
    }

    addTrip(): void {
        alert('Функционалитетът за регистриране на нов излет ще бъде наличен скоро!');
    }
}
