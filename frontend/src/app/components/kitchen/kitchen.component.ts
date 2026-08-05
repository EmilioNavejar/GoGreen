import { Component, inject, OnDestroy, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  StationConfig,
  StationComponent,
} from '../shared/station/station.component';


@Component({
  selector: 'app-kitchen',
  standalone: true,
  imports: [CommonModule, StationComponent],
  template: `<app-station [config]="kitchenConfig"></app-station>`,
})
export class KitchenComponent {
  kitchenConfig: StationConfig = {
    title: 'Cocina',
    icon: '🍳',
    filterType: 'exclude',
    categoryId: 3,
    theme: 'kitchen',
    inProcessLabel: 'Preparando:',
    emptyTitle: 'Cocina Limpia',
    emptySubtitle: 'No hay órdenes pendientes.',
    btnStart: 'Cocinar',
    btnFinish: 'Terminar Comida',
  };
}
