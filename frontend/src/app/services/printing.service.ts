import { Injectable } from '@angular/core';
import { jsPDF } from 'jspdf';

@Injectable({
  providedIn: 'root',
})
export class PrintingService {
  constructor() {}

  printTicket(orderData: any) {
    const docHeight = 130 + (orderData.items.length * 8); 
    
    const doc = new jsPDF({
      orientation: 'portrait',
      unit: 'mm',
      format: [80, docHeight] 
    });

    doc.setFontSize(14);
    doc.setFont('helvetica', 'bold');
    doc.text('POS Pro Restaurante', 40, 10, { align: 'center' });

    doc.setFontSize(10);
    doc.setFont('helvetica', 'normal');
    doc.text('Av. Siempre Viva 123', 40, 15, { align: 'center' });
    doc.text('Tel: 555-0123', 40, 20, { align: 'center' });

    doc.text('--------------------------------------', 40, 25, { align: 'center' });

    doc.text(`Mesa: ${orderData.tableName}`, 5, 30);
    doc.text(`Ticket #: ${orderData.orderNumber}`, 5, 35);
    doc.text(`Mesero: ${orderData.waiterName || 'Caja'}`, 5, 40); 
    doc.text(`Fecha: ${new Date().toLocaleDateString()} ${new Date().toLocaleTimeString()}`, 5, 45);

    doc.text('--------------------------------------', 40, 50, { align: 'center' });

    doc.setFont('helvetica', 'bold');
    doc.text('CANT', 5, 55);
    doc.text('DESCRIPCION', 18, 55);
    doc.text('TOTAL', 75, 55, { align: 'right' });
    doc.setFont('helvetica', 'normal');

    let yPos = 61;
    orderData.items.forEach((item: any) => {
      doc.text(`${item.quantity}`, 6, yPos);
      
      const name = item.productName.length > 20 ? item.productName.substring(0, 18) + '..' : item.productName;
      doc.text(`${name}`, 18, yPos);
      
      doc.text(`$${(item.price * item.quantity).toFixed(2)}`, 75, yPos, { align: 'right' });
      yPos += 6;
    });

    doc.text('--------------------------------------', 40, yPos, { align: 'center' });
    yPos += 7;

    doc.text('Subtotal:', 40, yPos, { align: 'right' });
    doc.text(`$${orderData.subtotal.toFixed(2)}`, 75, yPos, { align: 'right' });
    yPos += 6;

    doc.text('IVA (16%):', 40, yPos, { align: 'right' });
    doc.text(`$${orderData.iva.toFixed(2)}`, 75, yPos, { align: 'right' });
    yPos += 6;

    doc.text('Propina Voluntaria:', 40, yPos, { align: 'right' });
    doc.text(`$${(orderData.tip || 0).toFixed(2)}`, 75, yPos, { align: 'right' });
    yPos += 8;

    doc.setFontSize(12);
    doc.setFont('helvetica', 'bold');
    doc.text('TOTAL:', 40, yPos, { align: 'right' });
    doc.text(`$${orderData.total.toFixed(2)}`, 75, yPos, { align: 'right' });
    yPos += 8;

    doc.setFontSize(10);
    doc.setFont('helvetica', 'normal');
    doc.text(`Metodo de Pago: ${orderData.paymentMethod}`, 40, yPos, { align: 'center' });
    yPos += 12;

    doc.text('¡Gracias por su visita!', 40, yPos, { align: 'center' });
    yPos += 5;
    doc.setFontSize(8);
    doc.text('Este documento no es comprobante fiscal', 40, yPos, { align: 'center' });

    doc.autoPrint();
    window.open(doc.output('bloburl'), '_blank');
  }


printWaitersTicket(reportData: any) {
    const docHeight = 100 + (reportData.waiters.length * 55); 
    const doc = new jsPDF({ orientation: 'portrait', unit: 'mm', format: [80, docHeight] });

    doc.setFontSize(14); doc.setFont('helvetica', 'bold');
    doc.text(reportData.title, 40, 10, { align: 'center' });

    doc.setFontSize(10); doc.setFont('helvetica', 'normal');
    doc.text(reportData.date, 40, 16, { align: 'center' });

    doc.text('--------------------------------------', 40, 22, { align: 'center' });
    doc.setFont('helvetica', 'bold'); doc.text('DESGLOSE POR EMPLEADO', 40, 28, { align: 'center' });
    doc.text('--------------------------------------', 40, 34, { align: 'center' });

    let yPos = 42;
    let totalEfectivo = 0, totalTarjetas = 0, totalTransferencias = 0, totalPropinas = 0, totalAportaciones = 0;

    reportData.waiters.forEach((waiter: any) => {
      const aportacionCasa = waiter.totalSales * 0.05;
      const propinaNeta = waiter.totalTips - aportacionCasa;
      
      const textoPago = propinaNeta >= 0 ? 'A ENTREGAR (Al Mesero):' : 'DEBE A CAJA:';
      const montoPago = Math.abs(propinaNeta);

      totalEfectivo += waiter.cashSales;
      totalTarjetas += waiter.cardSales;
      totalTransferencias += waiter.transferSales;
      totalPropinas += waiter.totalTips;
      totalAportaciones += aportacionCasa;

      doc.setFont('helvetica', 'bold');
      doc.text(`MESERO: ${waiter.waiterName.toUpperCase()}`, 5, yPos); yPos += 6; 

      doc.setFont('helvetica', 'normal');
      doc.text('Ventas Efectivo:', 10, yPos); doc.text(`$${waiter.cashSales.toFixed(2)}`, 75, yPos, { align: 'right' }); yPos += 5;
      doc.text('Ventas Tarjeta:', 10, yPos); doc.text(`$${waiter.cardSales.toFixed(2)}`, 75, yPos, { align: 'right' }); yPos += 5;
      doc.text('Ventas Transf.:', 10, yPos); doc.text(`$${waiter.transferSales.toFixed(2)}`, 75, yPos, { align: 'right' }); yPos += 6;

      doc.setFont('helvetica', 'bold');
      doc.text('Ventas Totales:', 10, yPos); doc.text(`$${waiter.totalSales.toFixed(2)}`, 75, yPos, { align: 'right' }); yPos += 8;
      
      doc.setFont('helvetica', 'normal');
      doc.text('Propina Efectivo:', 10, yPos); doc.text(`$${waiter.cashTips.toFixed(2)}`, 75, yPos, { align: 'right' }); yPos += 5;
      doc.text('Propina Tarjeta:', 10, yPos); doc.text(`$${waiter.cardTips.toFixed(2)}`, 75, yPos, { align: 'right' }); yPos += 5;
      doc.text('Propina Transf.:', 10, yPos); doc.text(`$${waiter.transferTips.toFixed(2)}`, 75, yPos, { align: 'right' }); yPos += 5;

      doc.setFont('helvetica', 'bold');
      doc.text('Total Propinas:', 10, yPos); doc.text(`$${waiter.totalTips.toFixed(2)}`, 75, yPos, { align: 'right' }); yPos += 6;
      
      doc.setFont('helvetica', 'normal');
      doc.text('Aportacion (5%):', 10, yPos); doc.text(`-$${aportacionCasa.toFixed(2)}`, 75, yPos, { align: 'right' }); yPos += 7;

      doc.setFont('helvetica', 'bold');
      doc.text(textoPago, 10, yPos); doc.text(`$${montoPago.toFixed(2)}`, 75, yPos, { align: 'right' }); yPos += 8;
      
      doc.setFont('helvetica', 'normal');
      doc.text('- - - - - - - - - - - - - - - - - - -', 40, yPos, { align: 'center' }); yPos += 8;
    });

    doc.setFont('helvetica', 'bold');
    doc.text('RESUMEN GLOBAL DEL TURNO', 40, yPos, { align: 'center' }); yPos += 5;
    doc.text('--------------------------------------', 40, yPos, { align: 'center' }); yPos += 8;

    doc.setFont('helvetica', 'normal');
    const totalVentas = totalEfectivo + totalTarjetas + totalTransferencias;
    doc.text('Total Efectivo:', 5, yPos); doc.text(`$${totalEfectivo.toFixed(2)}`, 75, yPos, { align: 'right' }); yPos += 6;
    doc.text('Total Tarjetas:', 5, yPos); doc.text(`$${totalTarjetas.toFixed(2)}`, 75, yPos, { align: 'right' }); yPos += 8;
    
    doc.setFont('helvetica', 'bold'); doc.setFontSize(11);
    doc.text('TOTAL VENTAS:', 5, yPos); doc.text(`$${totalVentas.toFixed(2)}`, 75, yPos, { align: 'right' }); yPos += 8;
    doc.text('TOTAL PROPINAS:', 5, yPos); doc.text(`$${totalPropinas.toFixed(2)}`, 75, yPos, { align: 'right' }); yPos += 6;
    doc.text('TOTAL APORTACION:', 5, yPos); doc.text(`-$${totalAportaciones.toFixed(2)}`, 75, yPos, { align: 'right' }); yPos += 12;

    doc.setFontSize(9); doc.setFont('helvetica', 'normal');
    doc.text('*** FIN DEL REPORTE ***', 40, yPos, { align: 'center' });

    doc.autoPrint();
    window.open(doc.output('bloburl'), '_blank');
  }

  printSingleWaiterTicket(waiter: any, date: string) {
    const doc = new jsPDF({ orientation: 'portrait', unit: 'mm', format: [80, 160] }); 

    const aportacionCasa = waiter.totalSales * 0.05;
    const propinaNeta = waiter.totalTips - aportacionCasa;
    
    const textoPago = propinaNeta >= 0 ? 'A ENTREGAR (A ti):' : 'DEBES A CAJA:';
    const montoPago = Math.abs(propinaNeta);

    doc.setFontSize(14); doc.setFont('helvetica', 'bold');
    doc.text('CORTE DE MESERO', 40, 10, { align: 'center' });
    
    doc.setFontSize(10); doc.setFont('helvetica', 'normal');
    doc.text(date, 40, 16, { align: 'center' });
    doc.text('--------------------------------------', 40, 22, { align: 'center' });

    doc.setFontSize(12); doc.setFont('helvetica', 'bold');
    doc.text(`MESERO: ${waiter.waiterName.toUpperCase()}`, 40, 30, { align: 'center' });
    
    doc.setFontSize(10); doc.setFont('helvetica', 'normal');
    doc.text('--------------------------------------', 40, 36, { align: 'center' });

    let yPos = 46;
    doc.text('Ventas Efectivo:', 5, yPos); doc.text(`$${waiter.cashSales.toFixed(2)}`, 75, yPos, { align: 'right' }); yPos += 6;
    doc.text('Ventas Tarjetas:', 5, yPos); doc.text(`$${waiter.cardSales.toFixed(2)}`, 75, yPos, { align: 'right' }); yPos += 6;
    doc.text('Ventas Transf.:', 5, yPos); doc.text(`$${waiter.transferSales.toFixed(2)}`, 75, yPos, { align: 'right' }); yPos += 8;

    doc.setFont('helvetica', 'bold'); doc.setFontSize(11);
    doc.text('TOTAL VENTAS:', 5, yPos); doc.text(`$${waiter.totalSales.toFixed(2)}`, 75, yPos, { align: 'right' }); yPos += 10;
    doc.text('--------------------------------------', 40, yPos, { align: 'center' }); yPos += 10;

    doc.setFontSize(10); doc.setFont('helvetica', 'normal');
    doc.text('Propina Efectivo:', 5, yPos); doc.text(`$${waiter.cashTips.toFixed(2)}`, 75, yPos, { align: 'right' }); yPos += 6;
    doc.text('Propina Tarjeta:', 5, yPos); doc.text(`$${waiter.cardTips.toFixed(2)}`, 75, yPos, { align: 'right' }); yPos += 6;
    doc.text('Propina Transf.:', 5, yPos); doc.text(`$${waiter.transferTips.toFixed(2)}`, 75, yPos, { align: 'right' }); yPos += 8;

    doc.setFontSize(11); doc.setFont('helvetica', 'bold');
    doc.text('Total Propinas:', 5, yPos); doc.text(`$${waiter.totalTips.toFixed(2)}`, 75, yPos, { align: 'right' }); yPos += 8;
    
    doc.setFont('helvetica', 'normal'); doc.setFontSize(10);
    doc.text('Aportacion (5%):', 5, yPos); doc.text(`-$${aportacionCasa.toFixed(2)}`, 75, yPos, { align: 'right' }); yPos += 10;

    doc.setFont('helvetica', 'bold'); doc.setFontSize(14);
    doc.text(textoPago, 5, yPos); doc.text(`$${montoPago.toFixed(2)}`, 75, yPos, { align: 'right' }); yPos += 20;

    doc.setFont('helvetica', 'normal'); doc.setFontSize(10);
    doc.text('_______________________', 40, yPos, { align: 'center' }); yPos += 6;
    doc.text('Firma de Recibido', 40, yPos, { align: 'center' });

    doc.autoPrint();
    window.open(doc.output('bloburl'), '_blank');
  }


  printZReportTicket(summary: any) {
    const doc = new jsPDF({ orientation: 'portrait', unit: 'mm', format: [80, 185] });

    doc.setFontSize(14); doc.setFont('helvetica', 'bold');
    doc.text('CORTE DE CAJA Z', 40, 10, { align: 'center' });

    doc.setFontSize(10); doc.setFont('helvetica', 'normal');
    const closeDate = new Date(summary.closeTime).toLocaleString();
    doc.text(closeDate, 40, 16, { align: 'center' });

    doc.text('--------------------------------------', 40, 22, { align: 'center' });

    let yPos = 28;
    doc.setFont('helvetica', 'bold');
    doc.text(`Cajero: ${summary.cashierName}`, 5, yPos); yPos += 6;
    
    doc.setFont('helvetica', 'normal');
    const openDate = new Date(summary.openTime).toLocaleString();
    doc.text(`Apertura: ${openDate}`, 5, yPos); yPos += 8;

    doc.text('--------------------------------------', 40, yPos, { align: 'center' }); yPos += 8;

    doc.text('Ventas Efectivo:', 5, yPos); doc.text(`+$${summary.cashSales.toFixed(2)}`, 75, yPos, { align: 'right' }); yPos += 6;
    doc.text('Ventas Tarjeta:', 5, yPos); doc.text(`+$${summary.cardSales.toFixed(2)}`, 75, yPos, { align: 'right' }); yPos += 6;
    doc.text('Transferencias:', 5, yPos); doc.text(`+$${summary.transferSales.toFixed(2)}`, 75, yPos, { align: 'right' }); yPos += 8;

    const totalIngresos = summary.cashSales + summary.cardSales + summary.transferSales;
    doc.setFont('helvetica', 'bold'); doc.setFontSize(11);
    doc.text('TOTAL INGRESOS:', 5, yPos); doc.text(`$${totalIngresos.toFixed(2)}`, 75, yPos, { align: 'right' }); yPos += 8;

    doc.setFont('helvetica', 'normal'); doc.setFontSize(10);
    doc.text('--------------------------------------', 40, yPos, { align: 'center' }); yPos += 8;

    doc.text('Cortesias (No cobrado):', 5, yPos); doc.text(`$${(summary.courtesySales || 0).toFixed(2)}`, 75, yPos, { align: 'right' }); yPos += 8;

    doc.text('--------------------------------------', 40, yPos, { align: 'center' }); yPos += 8;

    doc.text('Fondo Inicial:', 5, yPos); doc.text(`$${summary.startingCash.toFixed(2)}`, 75, yPos, { align: 'right' }); yPos += 6;
    doc.text('Efectivo Entrante:', 5, yPos); doc.text(`+$${summary.cashSales.toFixed(2)}`, 75, yPos, { align: 'right' }); yPos += 8;

    doc.setFont('helvetica', 'bold');
    doc.text('Debe haber en cajon:', 5, yPos); doc.text(`$${summary.expectedCash.toFixed(2)}`, 75, yPos, { align: 'right' }); yPos += 6;
    doc.text('Efectivo Contado:', 5, yPos); doc.text(`$${summary.actualCash.toFixed(2)}`, 75, yPos, { align: 'right' }); yPos += 10;

    let diffText = 'CAJA CUADRADA PERFECTA';
    if (summary.difference > 0) diffText = `SOBRANTE: +$${summary.difference.toFixed(2)}`;
    if (summary.difference < 0) diffText = `FALTANTE: -$${Math.abs(summary.difference).toFixed(2)}`;

    doc.setFontSize(12);
    doc.text(diffText, 40, yPos, { align: 'center' }); yPos += 15;

    doc.setFont('helvetica', 'normal'); doc.setFontSize(10);
    doc.text('_______________________', 40, yPos, { align: 'center' }); yPos += 6;
    doc.text('Firma Gerente / Cajero', 40, yPos, { align: 'center' });

    doc.autoPrint();
    window.open(doc.output('bloburl'), '_blank');
  }

}