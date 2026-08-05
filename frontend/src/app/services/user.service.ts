import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { environment } from '../../environments/environment.development';
import { Observable } from 'rxjs';
import { RegisterRequest, UserDTO } from '../models/api-models';

@Injectable({
  providedIn: 'root'
})
export class UserService {

  constructor() { }

  private http = inject(HttpClient);
  private userApiUrl = `${environment.apiUrl}/User`;
  private authApiUrl = `${environment.apiUrl}/Auth`;


  getUsers(): Observable<UserDTO[]> {
    return this.http.get<UserDTO[]>(this.userApiUrl);
  }

  registerUser(user: RegisterRequest): Observable<any> {
    return this.http.post(`${this.authApiUrl}/register`, user);
  }

  updateRole(id: number, newRole: string): Observable<any> {
    return this.http.put(`${this.userApiUrl}/${id}/role`, { role: newRole });
  }

  deleteUser(id: number): Observable<any> {
    return this.http.delete(`${this.userApiUrl}/${id}`);
  }

}

