import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
    providedIn: 'root'
})
export class FishingTripService {
    private apiUrl = 'api/fishing-trips';

    constructor(private http: HttpClient) { }

    getFishingTrips(): Observable<any[]> {
        return this.http.get<any[]>(this.apiUrl);
    }

    getFishingTrip(id: number): Observable<any> {
        return this.http.get<any>(`${this.apiUrl}/${id}`);
    }

    createFishingTrip(trip: any): Observable<any> {
        return this.http.post<any>(this.apiUrl, trip);
    }

    updateFishingTrip(id: number, trip: any): Observable<any> {
        return this.http.put<any>(`${this.apiUrl}/${id}`, trip);
    }

    completeTrip(id: number): Observable<any> {
        return this.http.post<any>(`${this.apiUrl}/${id}/complete`, {});
    }

    addCatch(tripId: number, catchEntry: any): Observable<any> {
        return this.http.post<any>(`${this.apiUrl}/${tripId}/catch`, catchEntry);
    }
}
