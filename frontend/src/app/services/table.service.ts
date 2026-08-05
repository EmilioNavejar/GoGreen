import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateTableDTO, TableDTO } from '../models/api-models';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment.development';

@Injectable({
  providedIn: 'root'
})
export class TableService {

  private apiUrl = `${environment.apiUrl}/table`;
  private http = inject(HttpClient)

  constructor() { }

  getTables():Observable<TableDTO[]>
  {
    return this.http.get<TableDTO[]>(this.apiUrl);
  }

  createTable(tableData:CreateTableDTO):Observable<TableDTO>
  {
    return this.http.post<TableDTO>(this.apiUrl,tableData);
  }

  freeTable(id: number): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/${id}/free`, {});
  }

}
