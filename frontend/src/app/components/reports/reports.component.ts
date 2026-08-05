import { Component, inject, OnInit } from '@angular/core';
import { OrderService } from '../../services/order.service';
import { Order } from '../../models/api-models';
import { CommonModule } from '@angular/common';
import { BaseChartDirective } from 'ng2-charts';
import { ChartConfiguration, ChartData, ChartType } from 'chart.js';
import { HeaderComponent } from "../shared/header/header.component";

@Component({
  selector: 'app-reports',
  imports: [CommonModule, BaseChartDirective, HeaderComponent],
  templateUrl: './reports.component.html',
  styleUrl: './reports.component.css'
})
export class ReportsComponent implements OnInit {

  private orderService = inject(OrderService);
  orders: Order[] = [];

  totalSales: number = 0;
  totalOrders: number = 0;
  averageTicket: number = 0;

  public barChartOptions: ChartConfiguration['options'] = {
    responsive: true,
    maintainAspectRatio: false,
    plugins: {
      legend: { display: false },
      tooltip: {
        backgroundColor: '#ffffff',
        titleColor: '#0f172a',
        bodyColor: '#0f172a',
        borderColor: '#e2e8f0',
        borderWidth: 1,
        padding: 12,
        displayColors: false,
        callbacks: {
          label: function(context) {
            return `Vendidos: ${context.parsed.y}`;
          }
        }
      }
    },
    scales: {
      x: {
        grid: { display: false },
        border: { display: false },
        ticks: { color: '#64748b', font: { weight: 'bold' } }
      },
      y: {
        grid: { color: '#f1f5f9' },
        border: { display: false, dash: [4, 4] },
        ticks: { color: '#64748b', stepSize: 1 }
      }
    }
  };

  public barChartType: ChartType = 'bar';

  public barChartData: ChartData<'bar'> = {
    labels: [],
    datasets: [{
      data: [],
      label: 'Unidades Vendidas',
      borderRadius: 8,
      backgroundColor: '#059669'
    }]
  };

  ngOnInit(): void {
    this.loadHistory();
  }

  loadHistory() {
    this.orderService.getHistory().subscribe((data) => {
      this.orders = data;
      this.calculateKPIs();
      this.generateChartData();
    });
  }

  calculateKPIs() {
    this.totalSales = this.orders.reduce((acc, order) => acc + order.totalAmount, 0);
    this.totalOrders = this.orders.length;
    if (this.totalOrders > 0) {
      this.averageTicket = this.totalSales / this.totalOrders;
    } else {
      this.averageTicket = 0;
    }
  }

  generateChartData() {
    const allItems = this.orders.flatMap(o => o.items);
    const productCount: Record<string, number> = {};

    allItems.forEach(item => {
      if (productCount[item.productName]) {
        productCount[item.productName] += item.quantity;
      } else {
        productCount[item.productName] = item.quantity;
      }
    });

    const sortedProducts = Object.entries(productCount)
      .sort((a, b) => b[1] - a[1])
      .slice(0, 5);

    this.barChartData = {
      labels: sortedProducts.map(p => p[0]),
      datasets: [
        {
          data: sortedProducts.map(p => p[1]),
          label: 'Unidades Vendidas',
          borderRadius: 8,
          borderSkipped: false,
          hoverBackgroundColor: '#047857',

          backgroundColor: (context) => {
            const chart = context.chart;
            const { ctx, chartArea } = chart;

            if (!chartArea) {
              return '#059669';
            }

            const gradient = ctx.createLinearGradient(0, chartArea.bottom, 0, chartArea.top);
            gradient.addColorStop(0, '#059669');
            gradient.addColorStop(1, '#34d399');

            return gradient;
          }
        }
      ]
    };
  }
}
