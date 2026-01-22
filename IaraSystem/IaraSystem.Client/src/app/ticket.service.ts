import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
    providedIn: 'root'
})
export class TicketService {
    private apiUrl = 'api/tickets';

    constructor(private http: HttpClient) { }

    getTickets(): Observable<any[]> {
        return this.http.get<any[]>(this.apiUrl);
    }

    getTicket(id: number): Observable<any> {
        return this.http.get<any>(`${this.apiUrl}/${id}`);
    }

    purchaseTicket(ticket: any): Observable<any> {
        return this.http.post<any>(this.apiUrl, ticket);
    }

    validateTicket(id: number): Observable<boolean> {
        return this.http.get<boolean>(`${this.apiUrl}/validate/${id}`);
    }

    calculatePrice(ageCategory: string, validityDays: number): Observable<number> {
        return this.http.get<number>(`${this.apiUrl}/calculate-price?ageCategory=${ageCategory}&validityDays=${validityDays}`);
    }
}
