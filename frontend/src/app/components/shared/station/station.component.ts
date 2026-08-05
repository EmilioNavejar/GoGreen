import { Component, inject, Input, OnDestroy, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Subscription } from 'rxjs';
import { ToastrService } from 'ngx-toastr';
import { OrderService } from '../../../services/order.service';
import { SignalrService } from '../../../services/signalr.service';
import { StationOrder } from '../../../models/api-models';
import { ThemeService } from '../../../services/theme.service';
import { AuthService } from '../../../security/auth.service';
import { Router } from '@angular/router';

export interface StationConfig {
  title: string;
  icon: string;
  filterType: 'include' | 'exclude';
  categoryId: number;
  theme: 'kitchen' | 'bar';
  inProcessLabel: string;
  emptyTitle: string;
  emptySubtitle: string;
  btnStart: string;
  btnFinish: string;
}

@Component({
  selector: 'app-station',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './station.component.html',
  styleUrl: './station.component.css',
})
export class StationComponent implements OnInit, OnDestroy {
  @Input({ required: true }) config!: StationConfig;

  private orderService = inject(OrderService);
  private signalService = inject(SignalrService);
  private toastr = inject(ToastrService);
  private themeService = inject(ThemeService);
  private authService = inject(AuthService);
  private router = inject(Router);

  orders: StationOrder[] = [];
  ordersSubscription!: Subscription;
  filterMode: 'active' | 'history' = 'active';
  private timerInterval: any;
  selectedNote: string | null = null;

  ngOnInit(): void {
    this.loadPendingOrders();
    this.signalService.startConnection();

    this.ordersSubscription = this.signalService.orders$.subscribe(
      (orders: any) => {
        this.orders = orders
          .map((o: any) => ({
            ...o,
            elapsedMinutes: this.calculateMinutes(o.createdAt || new Date()),
            stationItems: o.items.filter((i: any) => {
              if (this.config.filterType === 'exclude') {
                return i.categoryId !== this.config.categoryId;
              } else {
                return i.categoryId === this.config.categoryId;
              }
            }),
          }))
          .filter((o: any) => o.stationItems.length > 0);

        this.sortOrders();
      },
    );

    this.signalService.hubConnection.on('ReceiveStatusUpdate', (data: any) => {
      const order = this.orders.find((o) => o.id == data.orderId);
      if (order) order.status = data.status;
    });

    this.signalService.hubConnection.on(
      'ReceiveOrderItemStatusUpdated',
      (itemId: number, status: string) => {
        for (let order of this.orders) {
          let item = order.stationItems.find((i) => i.id === itemId);
          if (item) item.status = status;
        }
      },
    );

    this.timerInterval = setInterval(() => this.updateTimers(), 30000);
  }

  ngOnDestroy() {
    if (this.ordersSubscription) this.ordersSubscription.unsubscribe();
    if (this.timerInterval) clearInterval(this.timerInterval);
  }

  loadPendingOrders() {
    this.orderService.getPendingOrders().subscribe({
      next: (data: any) => this.signalService.loadInitialOrders(data),
      error: (err: any) => console.error('Error cargando órdenes:', err),
    });
  }

  updateTimers() {
    this.orders.forEach(
      (o) =>
        (o.elapsedMinutes = this.calculateMinutes(o.createdAt || new Date())),
    );
  }

  calculateMinutes(dateString: Date | string): number {
    const created = new Date(dateString).getTime();
    return Math.floor((new Date().getTime() - created) / 60000);
  }

  sortOrders() {
    this.orders.sort(
      (a, b) =>
        new Date(a.createdAt || 0).getTime() -
        new Date(b.createdAt || 0).getTime(),
    );
  }

  startProcess(order: StationOrder) {
    this.toastr.info(
      `Orden en preparación`,
      `${this.config.icon} ${this.config.title}`,
    );

    order.status = 'InProcess';

    this.orderService.updateOrderStatus(order.id, 'InProcess').subscribe({
      error: (err: any) => this.toastr.error('Error al actualizar'),
    });
  }

  markStationItemsAsReady(order: StationOrder) {
    let pendingItems = order.stationItems.filter((i) => i.status !== 'Ready');

    pendingItems.forEach((item) => {
      item.status = 'Ready';

      this.orderService.updateOrderItemStatus(item.id, 'Ready').subscribe({
        error: (err: any) => {
          item.status = 'Pending';
          this.toastr.error(`Error en ${item.productName}`);
        },
      });
    });

    this.toastr.success('Productos marcados como listos', '✔️ Terminado');
  }

  setFilter(mode: 'active' | 'history') {
    this.filterMode = mode;
  }

  get filteredOrders(): StationOrder[] {
    if (this.filterMode === 'active') {
      return this.orders.filter(
        (o) =>
          o.status === 'Cancelled' ||
          o.stationItems.some((i) => i.status !== 'Ready'),
      );
    } else {
      return this.orders.filter(
        (o) =>
          o.status !== 'Cancelled' &&
          o.stationItems.every((i) => i.status === 'Ready'),
      );
    }
  }

  get pendingCount(): number {
    return this.orders.filter(
      (o) =>
        o.status !== 'Cancelled' &&
        o.status === 'Pending' &&
        o.stationItems.some((i) => i.status !== 'Ready'),
    ).length;
  }
  get inProcessCount(): number {
    return this.orders.filter(
      (o) =>
        o.status === 'InProcess' &&
        o.stationItems.some((i) => i.status !== 'Ready'),
    ).length;
  }

  openNoteModal(note: string) {
    this.selectedNote = note;
  }
  closeNoteModal() {
    this.selectedNote = null;
  }
  acknowledgeCancellation(orderId: number) {
    this.signalService.removeOrderFromStream(orderId);
  }

  toggleTheme() {
    this.themeService.toggleTheme();
  }

  get isDarkMode() {
    return this.themeService.isDarkMode;
  }

  logout() {
    this.authService.logout();
    this.router.navigate(['/login']);
  }
}
