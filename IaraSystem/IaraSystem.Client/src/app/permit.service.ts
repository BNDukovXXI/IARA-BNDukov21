import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
    providedIn: 'root'
})
export class PermitService {
    private apiUrl = 'api/permits';

    constructor(private http: HttpClient) { }

    getPermits(): Observable<any[]> {
        return this.http.get<any[]>(this.apiUrl);
    }

    getPermit(id: number): Observable<any> {
        return this.http.get<any>(`${this.apiUrl}/${id}`);
    }

    createPermit(permit: any): Observable<any> {
        return this.http.post<any>(this.apiUrl, permit);
    }

    updatePermit(id: number, permit: any): Observable<any> {
        return this.http.put<any>(`${this.apiUrl}/${id}`, permit);
    }

    deletePermit(id: number): Observable<any> {
        return this.http.delete<any>(`${this.apiUrl}/${id}`);
    }

    getExpiringPermits(daysAhead: number = 30): Observable<any[]> {
        return this.http.get<any[]>(`${this.apiUrl}/expiring?daysAhead=${daysAhead}`);
    }

    suspendPermit(id: number, reason: string): Observable<any> {
        return this.http.post<any>(`${this.apiUrl}/${id}/suspend`, JSON.stringify(reason), {
            headers: { 'Content-Type': 'application/json' }
        });
    }

    validatePermit(id: number): Observable<boolean> {
        return this.http.get<boolean>(`${this.apiUrl}/${id}/validate`);
    }
}
