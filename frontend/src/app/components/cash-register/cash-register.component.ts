import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';
import { CashRegisterService } from '../../services/cash-register.service';
import { HeaderComponent } from '../shared/header/header.component';
import Swal from 'sweetalert2';
import { CashRegisterDTO, WaiterReport } from '../../models/api-models';
import { OrderService } from '../../services/order.service';
import { PrintingService } from '../../services/printing.service';

@Component({
  selector: 'app-cash-register',
  standalone: true,
  imports: [CommonModule, FormsModule, HeaderComponent],
  templateUrl: './cash-register.component.html'
})
export class CashRegisterComponent implements OnInit {
  private cashService = inject(CashRegisterService);
  private orderService = inject(OrderService);
  private printingService = inject(PrintingService);
  private toastr = inject(ToastrService);

  activeRegister: CashRegisterDTO | null = null;
  lastClosedSummary: CashRegisterDTO | null = null;

  startingCashInput: number = 0;
  actualCashInput: number = 0;

  waitersReport: WaiterReport[] = [];
  showWaitersModal: boolean = false;
  isReportLoading: boolean = false;

  isLoading: boolean = true;

  ngOnInit() {
    this.checkCurrentStatus();
  }

  checkCurrentStatus() {
    this.isLoading = true;
    this.cashService.getCurrent().subscribe({
      next: (data) => {
        this.activeRegister = data;
        this.isLoading = false;
      },
      error: (err) => {
        this.activeRegister = null;
        this.isLoading = false;
      }
    });
  }

  openShift() {
    if (this.startingCashInput < 0) {
      this.toastr.warning('El fondo inicial no puede ser negativo.');
      return;
    }

    this.cashService.openRegister(this.startingCashInput).subscribe({
      next: () => {
        this.toastr.success('Turno de caja abierto con éxito', 'Apertura Exitosa');
        this.startingCashInput = 0;
        this.checkCurrentStatus();
      },
      error: (err) => this.toastr.error(err.error?.message || 'Error al abrir caja')
    });
  }

  closeShift() {
    if (this.actualCashInput < 0) {
      this.toastr.warning('El dinero contado no puede ser negativo.');
      return;
    }

    Swal.fire({
      title: '¿Cerrar Turno?',
      text: 'Ya no se podrán agregar más ventas a este turno. ¿Estás seguro de continuar con el Corte Z?',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#2563eb',
      cancelButtonColor: '#64748b',
      confirmButtonText: 'Sí, cerrar caja',
      cancelButtonText: 'Cancelar'
    }).then((result) => {
      if (result.isConfirmed) {
        this.cashService.closeRegister(this.actualCashInput).subscribe({
          next: (summary) => {
            this.toastr.info('Corte de caja finalizado', 'Turno Cerrado');
            this.activeRegister = null;
            this.lastClosedSummary = summary;
            this.actualCashInput = 0;
          },
          error: (err) => this.toastr.error(err.error?.message || 'Error al cerrar caja')
        });
      }
    });
  }

  finishProcess() {
    this.lastClosedSummary = null;
    this.checkCurrentStatus();
  }
  openWaitersReport() {
    this.showWaitersModal = true;
    this.isReportLoading = true;

    this.orderService.getWaitersReport().subscribe({
      next: (data) => {
        this.waitersReport = data;
        this.isReportLoading = false;
      },
      error: (err) => {
        this.toastr.error('Error al cargar el reporte de meseros');
        this.isReportLoading = false;
      }
    });
  }

  closeWaitersReport() {
    this.showWaitersModal = false;
  }

  printWaitersReport() {
    const reportData = {
      title: 'CORTE DE MESEROS',
      date: new Date().toLocaleString(),
      waiters: this.waitersReport
    };
    
    this.printingService.printWaitersTicket(reportData); 
    this.toastr.success('Imprimiendo reporte de meseros...');
  }

  get totalTipsPool(): number {
    return this.waitersReport.reduce((sum, w) => sum + w.totalTips, 0);
  }

  get totalHouseFee(): number {
    return this.waitersReport.reduce((sum, w) => sum + (w.totalSales * 0.05), 0);
  }

  get netTipsPool(): number {
    return this.totalTipsPool - this.totalHouseFee;
  }


  printSingleWaiter(row: WaiterReport) {
    const date = new Date().toLocaleString();
    this.printingService.printSingleWaiterTicket(row, date);
    this.toastr.success(`Imprimiendo corte de ${row.waiterName}`);
  }

  printZReport() {
    if (this.lastClosedSummary) {
      this.printingService.printZReportTicket(this.lastClosedSummary);
    }
  }

}
