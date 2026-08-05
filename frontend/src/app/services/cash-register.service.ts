import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment.development';
import { CashRegisterDTO } from '../models/api-models';



@Injectable({
  providedIn: 'root',
})
export class CashRegisterService {
  private http = inject(HttpClient);
  private apiUrl = `${environment.apiUrl}/cashregister`;

  getCurrent(): Observable<CashRegisterDTO> {
    return this.http.get<CashRegisterDTO>(`${this.apiUrl}/current`);
  }

  openRegister(startingCash: number): Observable<any> {
    return this.http.post(`${this.apiUrl}/open`, { startingCash });
  }

  closeRegister(actualCash: number): Observable<CashRegisterDTO> {
    return this.http.post<CashRegisterDTO>(`${this.apiUrl}/close`, {
      actualCash,
    });
  }
}
