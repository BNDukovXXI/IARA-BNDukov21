import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class ShipService {
  private apiUrl = 'api/ships';

  constructor(private http: HttpClient) { }

  getShips(): Observable<any[]> {
    return this.http.get<any[]>(this.apiUrl);
  }

  getExpiringShips(days: number): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/expiring?days=${days}`);
  }

  deleteShip(id: number): Observable<any> {
    return this.http.delete<any>(`${this.apiUrl}/${id}`);
  }
}
