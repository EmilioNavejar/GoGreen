import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { CheckoutRequest, CreateOrderDTO, Order, WaiterReport } from '../models/api-models';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment.development';

@Injectable({
  providedIn: 'root'
})
export class OrderService {
  private apiUrl = `${environment.apiUrl}/order`;
  private http = inject(HttpClient);

  constructor() { }

  createOrder(order: CreateOrderDTO): Observable<Order> {
    return this.http.post<Order>(this.apiUrl, order);
  }

  getPendingOrders(): Observable<Order[]> {
    return this.http.get<Order[]>(`${this.apiUrl}/pending`);
  }

  updateOrderStatus(id: number, status: string): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/${id}/status`,
      {status:status})
  }

  getHistory():Observable<Order[]>
  {
    return this.http.get<Order[]>(`${this.apiUrl}/history`);
  }
  getDiningRoomOrders():Observable<Order[]>
  {
    return this.http.get<Order[]>(`${this.apiUrl}/dining-room`);
  }

  checkoutTable(tableId:number, checkoutRequest:CheckoutRequest) : Observable<any>
  {
    return this.http.post(`${this.apiUrl}/table/${tableId}/checkout`,checkoutRequest);
  }

  checkoutGuest(tableId: number, guestNumber: number, paymentRequest: CheckoutRequest): Observable<any> {
    return this.http.post(`${this.apiUrl}/table/${tableId}/checkout/guest/${guestNumber}`, paymentRequest);
  }

  getWaitersReport(): Observable<WaiterReport[]> {
    return this.http.get<WaiterReport[]>(`${this.apiUrl}/waiters-report`);
  }

  updateOrderItemStatus(itemId: number, status: string) {
    return this.http.put(`${this.apiUrl}/item/${itemId}/status`, { status });
  }

}
