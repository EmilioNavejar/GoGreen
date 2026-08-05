import { Component, inject, OnInit } from '@angular/core';
import { OrderService } from '../../services/order.service';
import { Router } from '@angular/router';
import { CreateTableDTO, Order, TableDTO } from '../../models/api-models';
import { TableService } from '../../services/table.service';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { HeaderComponent } from '../shared/header/header.component';

@Component({
  selector: 'app-tables',
  imports: [CommonModule, FormsModule, HeaderComponent],
  templateUrl: './tables.component.html',
  styleUrl: './tables.component.css',
})
export class TablesComponent implements OnInit {
  private orderService = inject(OrderService);
  private tableService = inject(TableService);
  private router = inject(Router);
  private toastr = inject(ToastrService);

  tables: TableDTO[] = [];
  activeOrders: Order[] = [];
  filteredTables: TableDTO[] = [];
  searchTerm: string = '';

  totalMesas: number = 0;
  disponibles: number = 0;
  ocupadas: number = 0;
  pidiendoCuenta: number = 0;

  showNewTableModal: boolean = false;
  newTableName: string = '';
  newTableCapacity: number = 2;

  newTableData: CreateTableDTO = {
    name: '',
    capacity: 2,
  };

  showOpenTableModal: boolean = false;
  selectedTableToOpen: TableDTO | null = null;
  openTableGuestCount: number = 2;

  ngOnInit(): void {
    this.loadData();
  }

  isTableOccupied(tableId: number): boolean {
    return this.activeOrders.some(
      (o) =>
        o.tableId === tableId &&
        o.status !== 'Served' &&
        o.status !== 'Cancelled',
    );
  }

  getTableTotal(tableId: number): number {
    const orders = this.activeOrders.filter(
      (o) => o.tableId === tableId && o.status !== 'Cancelled',
    );
    return orders.reduce((sum, o) => sum + o.totalAmount, 0);
  }

  openTable(tableId: number) {
    this.router.navigate(['/pos', tableId]);
  }

  loadData() {
    this.tableService.getTables().subscribe((data) => {
      this.tables = data;
      this.filteredTables = data;
      this.calculateKPIs();
      console.log('MESAS DESDE EL BACKEND:', this.tables);
    });

    this.orderService.getDiningRoomOrders().subscribe((data) => {
      this.activeOrders = data;
      this.calculateKPIs();
    });
  }

  calculateKPIs() {
    if (!this.tables.length) return;

    this.totalMesas = this.tables.length;
    this.ocupadas = 0;
    this.pidiendoCuenta = 0;

    this.tables.forEach((table) => {
      const status = this.getTableStatus(table.id);
      if (status === 'Ocupada') this.ocupadas++;
      if (status === 'Cuenta') this.pidiendoCuenta++;
    });

    this.disponibles = this.totalMesas - this.ocupadas - this.pidiendoCuenta;
  }

  getTableStatus(tableId: number): 'Disponible' | 'Ocupada' | 'Cuenta' {
    const tableOrders = this.activeOrders.filter((o) => o.tableId === tableId);

    if (tableOrders.length === 0) return 'Disponible';

    if (tableOrders.some((o) => o.status === 'WaitingForPayment')) {
      return 'Cuenta';
    }

    return 'Ocupada';
  }

  onSearch() {
    if (!this.searchTerm) {
      this.filteredTables = this.tables;
    } else {
      const term = this.searchTerm.toLowerCase();
      this.filteredTables = this.tables.filter((t) =>
        t.name.toLowerCase().includes(term),
      );
    }
  }

  getTimeOccupied(tableId: number): string {
    const tableOrders = this.activeOrders.filter((o) => o.tableId === tableId);
    if (tableOrders.length === 0) return '';

    const firstOrderDate = new Date(tableOrders[0].createdAt);
    const now = new Date();

    const diffMs = now.getTime() - firstOrderDate.getTime();
    const diffHrs = Math.floor((diffMs % 86400000) / 3600000);
    const diffMins = Math.round(((diffMs % 86400000) % 3600000) / 60000);

    return `${diffHrs}h ${diffMins}m`;
  }

  getGuestCount(tableId: number): number {
    const tableOrders = this.activeOrders.filter((o) => o.tableId === tableId);

    if (tableOrders.length === 0) {
      const mesa = this.tables.find((t) => t.id === tableId);
      return mesa?.capacity || 0;
    }

    return tableOrders[0].guestCount || 0;
  }

  openNewTableModal() {
    this.newTableName = '';
    this.newTableCapacity = 2;
    this.showNewTableModal = true;
  }

  closeNewTableModal() {
    this.showNewTableModal = false;
  }

  increaseCapacity() {
    this.newTableCapacity++;
  }

  decreaseCapacity() {
    if (this.newTableCapacity > 1) {
      this.newTableCapacity--;
    }
  }

  createTable() {
    if (!this.newTableName.trim()) return;

    console.log(
      'Creando mesa:',
      this.newTableName,
      'Personas:',
      this.newTableCapacity,
    );

    this.newTableData = {
      name: this.newTableName,
      capacity: this.newTableCapacity,
    };

    this.tableService.createTable(this.newTableData).subscribe({
      next: (data) => {
        this.toastr.success(
          `Mesa ${this.newTableName} creada correctamente`,
          '¡Éxito!',
        );

        this.closeNewTableModal();
        this.loadData();
      },
      error: (err) => {
        console.error(err);
        this.toastr.error(
          err.error?.message || 'Error al crear la mesa',
          'No se pudo crear',
        );
      },
    });
  }

  promptOpenTable(mesa: TableDTO) {
    this.selectedTableToOpen = mesa;
    this.openTableGuestCount = mesa.capacity || 2;
    this.showOpenTableModal = true;
  }

  closeOpenTableModal() {
    this.showOpenTableModal = false;
    this.selectedTableToOpen = null;
  }

  increaseGuestCount() {
    this.openTableGuestCount++;
  }

  decreaseGuestCount() {
    if (this.openTableGuestCount > 1) {
      this.openTableGuestCount--;
    }
  }

  confirmOpenTable() {
    if (this.selectedTableToOpen) {
      this.router.navigate(['/pos', this.selectedTableToOpen.id], {
        queryParams: { guests: this.openTableGuestCount },
      });
    }
  }
}
