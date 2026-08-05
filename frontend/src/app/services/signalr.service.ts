import { Injectable } from '@angular/core';
import * as signalR from '@microsoft/signalr'
import { BehaviorSubject } from 'rxjs';
import { Order } from '../models/api-models';
import { environment } from '../../environments/environment.development';

@Injectable({
  providedIn: 'root'
})
export class SignalrService {

  private hubUrl = `${environment.hubUrl}/orders`;
  public hubConnection!:signalR.HubConnection;

  public ordersSubject = new BehaviorSubject<Order[]>([]);
  public orders$ = this.ordersSubject.asObservable();

  constructor() { }

  public startConnection = () =>{
    this.hubConnection = new signalR.HubConnectionBuilder()
      .withUrl(this.hubUrl)
      .withAutomaticReconnect()
      .build();

    this.hubConnection.on('ReceiveNewOrder',(order:Order)=>{
      console.log('Nueva Orden Recibida',order);
      this.addOrderToStream(order);
    });

    this.hubConnection.on('ReceiveOrderCompleted',(orderId:number)=>{
      console.log('Orden Completada Recibida ID',orderId)
      this.removeOrderFromStream(orderId);
    });

    this.hubConnection.on('ReceiveOrderStatusUpdated', (orderId: number, status: string) => {
      console.log(`Orden ${orderId} cambió a estado: ${status}`);
      this.updateOrderStatusInStream(orderId, status);
    });

    this.hubConnection.on('ReceiveOrderItemStatusUpdated', (itemId: number, status: string) => {
    });

    this.hubConnection
      .start()
      .then(()=>console.log('Conexion SignalR iniciada'))
      .catch(err=>console.log('Error'+err));
  }

  private addOrderToStream(newOrder:Order)
  {
    const currentOrders = this.ordersSubject.value;
    this.ordersSubject.next([...currentOrders,newOrder]);
  }

  public removeOrderFromStream(orderId:number)
  {
    const currentOrders = this.ordersSubject.value;
    const updatedOrders = currentOrders.filter(o=>o.id !== orderId);
    this.ordersSubject.next(updatedOrders);
  }

  private updateOrderStatusInStream(orderId: number, status: string) {
    const currentOrders = this.ordersSubject.value;
    const updatedOrders = currentOrders.map(o =>
      o.id === orderId ? { ...o, status: status } : o
    );
    this.ordersSubject.next(updatedOrders);
  }

  public loadInitialOrders(orders:Order[])
  {
    this.ordersSubject.next(orders);
  }
}
