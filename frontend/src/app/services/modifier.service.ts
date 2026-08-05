import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { ModifierGroup } from '../models/api-models';
import { environment } from '../../environments/environment.development';

@Injectable({
  providedIn: 'root',
})
export class ModifierService {
  private http = inject(HttpClient);
  private apiUrl = `${environment.apiUrl}/modifier`;

 getModifiers(): Observable<ModifierGroup[]> {
    return this.http.get<ModifierGroup[]>(this.apiUrl);
  }

  createModifierGroup(data: any): Observable<any> {
    return this.http.post(this.apiUrl, data);
  }

  updateModifierGroup(id: number, data: any): Observable<any> {
    return this.http.put(`${this.apiUrl}/${id}`, data);
  }

  deleteModifierGroup(id: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${id}`);
  }
}
