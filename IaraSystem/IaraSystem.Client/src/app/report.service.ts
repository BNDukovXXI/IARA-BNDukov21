import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
    providedIn: 'root'
})
export class ReportService {
    private apiUrl = 'api/reports';

    constructor(private http: HttpClient) { }

    getTopFishermen(count: number = 10): Observable<any[]> {
        return this.http.get<any[]>(`${this.apiUrl}/top-fishermen?count=${count}`);
    }

    getShipStats(): Observable<any[]> {
        return this.http.get<any[]>(`${this.apiUrl}/ship-stats`);
    }

    getCarbonFootprint(): Observable<any[]> {
        return this.http.get<any[]>(`${this.apiUrl}/carbon-footprint`);
    }
}
