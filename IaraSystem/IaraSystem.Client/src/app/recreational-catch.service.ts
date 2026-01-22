import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
    providedIn: 'root'
})
export class RecreationalCatchService {
    private apiUrl = 'api/RecreationalCatches';

    constructor(private http: HttpClient) { }

    getAllCatches(): Observable<any[]> {
        return this.http.get<any[]>(this.apiUrl);
    }

    registerCatch(recCatch: any): Observable<any> {
        return this.http.post<any>(this.apiUrl, recCatch);
    }

    getMyCatches(ticketId: number): Observable<any[]> {
        return this.http.get<any[]>(`${this.apiUrl}/my/${ticketId}`);
    }
}
