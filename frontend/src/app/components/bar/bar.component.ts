import { Component, inject, OnDestroy, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  StationConfig,
  StationComponent,
} from '../shared/station/station.component';

@Component({
  selector: 'app-bar',
  standalone: true,
  imports: [CommonModule, StationComponent],
  template: `<app-station [config]="barConfig"></app-station>`,
})
export class BarComponent {
  barConfig: StationConfig = {
    title: 'Barra',
    icon: '🍹',
    filterType: 'include',
    categoryId: 3,
    theme: 'bar',
    inProcessLabel: 'Preparando:',
    emptyTitle: 'Barra Limpia',
    emptySubtitle: 'No hay bebidas pendientes.',
    btnStart: 'Preparar',
    btnFinish: 'Terminar Bebidas',
  };
}
