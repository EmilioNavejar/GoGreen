import { Component, inject, OnInit } from '@angular/core';
import { ProductService } from '../../services/product.service';
import {
  CheckoutRequest,
  CreateOrderDTO,
  ModifierGroup,
  Order,
  Product,
  TableDTO,
  TicketClient,
} from '../../models/api-models';
import { OrderService } from '../../services/order.service';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { TableService } from '../../services/table.service';
import { ActivatedRoute, Router } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import Swal from 'sweetalert2';
import { PrintingService } from '../../services/printing.service';
import { AuthService } from '../../security/auth.service';
import { ThemeService } from '../../services/theme.service';
import { ModifierService } from '../../services/modifier.service';

@Component({
  selector: 'app-pos',
  imports: [FormsModule, CommonModule],
  templateUrl: './pos.component.html',
  styleUrl: './pos.component.css',
})
export class PosComponent implements OnInit {
  private productService = inject(ProductService);
  private orderService = inject(OrderService);
  private tableService = inject(TableService);
  private printingService = inject(PrintingService);
  private router = inject(Router);
  private route = inject(ActivatedRoute);
  private toastr = inject(ToastrService);
  private authService = inject(AuthService);
  private themeService = inject(ThemeService);
  private modifierService = inject(ModifierService);

  readonly IVA_RATE = 0.16;
  get ivaMultiplier(): number {
    return 1 + this.IVA_RATE;
  }

  products: Product[] = [];
  tables: TableDTO[] = [];

  currentOrder: {
    product: Product;
    quantity: number;
    note: string;
    guestNumber: number;
    modifiers?: string;
  }[] = [];

  selectedGuest: number = 1;
  tableId: number = 0;
  tableName: string = '';
  previousOrders: Order[] = [];
  paymentMethod: CheckoutRequest = { paymentMethod: '', tipAmount: 0 };
  isLoading: boolean = false;

  searchQuery: string = '';
  selectedCategory: number | null = null;

  guestCount: number = 1;

  showCheckoutModal: boolean = false;
  splitCheckMode: boolean = false;
  separetTicket: TicketClient[] = [];

  showModifierModal = false;
  selectedProductForModifiers: Product | null = null;
  selectedModifiers: { [key: string]: any } = {};
  currentModifierExtraPrice = 0;

  modifierGroups: ModifierGroup[] = [];

  ngOnInit(): void {
    this.tableId = Number(this.route.snapshot.paramMap.get('tableId'));
    this.route.queryParams.subscribe((params) => {
      if (params['guests']) {
        this.guestCount = Number(params['guests']);
      }
    });
    this.loadMenu();
    this.loadTableInfo();
    this.loadModifiers();
  }

  loadMenu() {
    this.productService.getProducts(false).subscribe({
      next: (data) => {
        this.products = data;
      },
      error: (err) => {
        console.error('Error Cargando los Productos', err);
      },
    });
  }

  loadTableInfo() {
    this.tableService.getTables().subscribe((tables) => {
      const table = tables.find((t) => t.id === this.tableId);
      if (table) this.tableName = table.name;
    });

    this.orderService.getDiningRoomOrders().subscribe((allOrders) => {
      this.previousOrders = allOrders.filter(
        (o) => o.tableId === this.tableId && o.status !== 'Paid',
      );

      if (this.previousOrders.length > 0) {
        const existingGuests = this.previousOrders.flatMap((o) =>
          o.items.map((i) => i.guestNumber || 1),
        );
        const maxGuest = Math.max(...existingGuests, 1);
        if (maxGuest > this.guestCount) {
          this.guestCount = maxGuest;
        }
      }

      if (this.showCheckoutModal) {
        if (this.splitCheckMode) {
          this.generateSeparateTickets();
          if (this.separetTicket.length === 0) {
            this.closePaymentMethod();
            this.router.navigate(['/tables']);
          }
        } else {
          if (this.previousOrders.length === 0 || this.getGrandTotal() === 0) {
            this.closePaymentMethod();
            this.router.navigate(['/tables']);
          }
        }
      }
    });
  }

  addToOrder(product: Product) {
    if (this.getAvailableStock(product) <= 0) {
      this.toastr.warning(
        'Ya no hay más stock disponible en bodega',
        'Agotado',
      );
      return;
    }

    const existingItem = this.currentOrder.find(
      (item) =>
        item.product.id === product.id &&
        item.guestNumber === this.selectedGuest,
    );

    if (existingItem) {
      existingItem.quantity++;
    } else {
      this.currentOrder.push({
        product: product,
        quantity: 1,
        note: '',
        guestNumber: this.selectedGuest,
      });
    }
  }

  removeFromOrder(index: number) {
    this.currentOrder.splice(index, 1);
  }

  getPriceWithIva(basePrice: number): number {
    return basePrice * this.ivaMultiplier;
  }

  calculateTotal(): number {
    return this.currentOrder.reduce(
      (acc, item) => acc + item.product.price * item.quantity,
      0,
    );
  }

  calculateTotalWithIva(): number {
    return this.calculateTotal() * this.ivaMultiplier;
  }

  getGrandTotal(): number {
    const unpaidItems = this.previousOrders
      .flatMap((o) => o.items)
      .filter((item) => !item.isPaid);

    return unpaidItems.reduce(
      (sum, item) => sum + item.price * item.quantity,
      0,
    );
  }

  getGrandTotalWithIva(): number {
    return this.getGrandTotal() * this.ivaMultiplier;
  }

  preventDecimals(event: KeyboardEvent) {
    if (event.key === '.' || event.key === ',' || event.key === '-') {
      event.preventDefault();
    }
  }

  sendOrder() {
    if (this.currentOrder.length === 0) return;

    this.isLoading = true;

    const waiterId = this.authService.getId();

    const orderDTO: CreateOrderDTO = {
      tableId: this.tableId,
      guestCount: this.guestCount,
      waiterId: waiterId,
      items: this.currentOrder.map((item) => ({
        productId: item.product.id,
        quantity: item.quantity,
        note: item.note,
        guestNumber: item.guestNumber,
        modifiers: item.modifiers,
      })),
    };

    this.orderService.createOrder(orderDTO).subscribe({
      next: (data) => {
        this.toastr.success(
          `Orden ${data.orderNumber} Enviada a Cocina`,
          'Éxito',
        );
        this.isLoading = false;
        this.router.navigate(['/tables']);
      },
      error: (err) => {
        console.error(err);
        this.toastr.error('No se pudo enviar la orden', 'Error');
        this.isLoading = false;
      },
    });
  }

  increaseQuantity(index: number) {
    const item = this.currentOrder[index];
    if (this.getAvailableStock(item.product) <= 0) {
      this.toastr.warning('Llegaste al límite del inventario', 'Sin Stock');
      return;
    }
    item.quantity++;
  }

  decreaseQuantity(index: number) {
    if (this.currentOrder[index].quantity > 1) {
      this.currentOrder[index].quantity--;
    }
  }

  markAsServed(orderId: number) {
    this.orderService.updateOrderStatus(orderId, 'Served').subscribe(() => {
      this.loadTableInfo();
    });
  }

  closeTable() {
    this.openPaymentMethod();
  }

  async askForTip(total: number): Promise<number> {
    const options = {
      '0': 'Sin propina',
      [(total * 0.1).toFixed(2)]: `10% ($${(total * 0.1).toFixed(2)})`,
      [(total * 0.15).toFixed(2)]: `15% ($${(total * 0.15).toFixed(2)})`,
      [(total * 0.2).toFixed(2)]: `20% ($${(total * 0.2).toFixed(2)})`,
      custom: 'Otra cantidad...',
    };

    const result = await Swal.fire({
      title: '¿Agregar Propina?',
      text: `Total consumo: $${total.toFixed(2)}`,
      input: 'radio',
      inputOptions: options,
      inputValue: '0',
      confirmButtonColor: '#10b981',
      confirmButtonText: 'Continuar',
      showCancelButton: true,
      cancelButtonText: 'Cancelar',
    });

    if (!result.isConfirmed) return -1;

    if (result.value === 'custom') {
      const customTip = await Swal.fire({
        title: 'Ingresa la propina exacta',
        input: 'number',
        inputAttributes: { min: '0', step: '0.01' },
        confirmButtonColor: '#10b981',
        confirmButtonText: 'Aceptar',
        showCancelButton: true,
        cancelButtonText: 'Cancelar',
      });
      if (!customTip.isConfirmed || !customTip.value) return -1;
      return parseFloat(customTip.value);
    }

    return parseFloat(result.value);
  }

  confirmCheckout() {
    this.orderService
      .checkoutTable(this.tableId, this.paymentMethod)
      .subscribe({
        next: () => {
          this.printReceipt();
          this.toastr.success(
            `Mesa cobrada con ${this.paymentMethod.paymentMethod} correctamente`,
            '¡Listo!',
          );
          this.router.navigate(['/tables']);
        },
        error: (err) => {
          this.toastr.error(
            err.error?.message || 'No se pudo cerrar la mesa',
            'Error',
          );
        },
      });
  }

  printReceipt() {
    const subtotal = this.getGrandTotal();
    const iva = subtotal * this.IVA_RATE;
    const totalConIva = subtotal * this.ivaMultiplier;
    const propina = this.paymentMethod.tipAmount || 0;

    const currentOrder = this.previousOrders[0];
    const waiterName =
      (currentOrder as any)?.waiter?.name ||
      this.authService.getUserName() ||
      'Caja';

    const orderData = {
      tableName: this.tableName,
      orderNumber: currentOrder?.orderNumber || '--',
      waiterName: waiterName,
      items: this.previousOrders
        .flatMap((o) => o.items)
        .filter((i) => !i.isPaid),
      subtotal: subtotal,
      iva: iva,
      tip: propina,
      total: totalConIva + propina,
      paymentMethod: this.paymentMethod.paymentMethod,
    };

    this.printingService.printTicket(orderData);
  }

  setCategory(categoryId: number | null) {
    this.selectedCategory = categoryId;
  }

  get filteredProducts(): Product[] {
    if (!this.products) return [];

    return this.products.filter((p) => {
      const productName = p.name || '';
      const search = this.searchQuery || '';
      const matchesSearch = productName
        .toLowerCase()
        .includes(search.toLowerCase());
      const matchesCategory =
        this.selectedCategory === null || p.category === this.selectedCategory;

      return matchesSearch && matchesCategory;
    });
  }

  goBack() {
    this.router.navigate(['/tables']);
  }

  addGuest() {
    this.guestCount++;
  }

  removeGuest() {
    if (this.guestCount > 1) {
      this.guestCount--;
    }
  }

  get guestsArray(): number[] {
    return Array.from({ length: this.guestCount }, (_, i) => i + 1);
  }

  selectGuest(guestNumber: number) {
    this.selectedGuest = guestNumber;
  }

  getGuestColorClasses(guestNumber: number): string {
    const colors = [
      'bg-emerald-100 text-emerald-700 dark:bg-emerald-900/40 dark:text-emerald-400 border-emerald-200 dark:border-emerald-800',
      'bg-blue-100 text-blue-700 dark:bg-blue-900/40 dark:text-blue-400 border-blue-200 dark:border-blue-800',
      'bg-amber-100 text-amber-700 dark:bg-amber-900/40 dark:text-amber-400 border-amber-200 dark:border-amber-800',
      'bg-purple-100 text-purple-700 dark:bg-purple-900/40 dark:text-purple-400 border-purple-200 dark:border-purple-800',
      'bg-rose-100 text-rose-700 dark:bg-rose-900/40 dark:text-rose-400 border-rose-200 dark:border-rose-800',
    ];
    return colors[(guestNumber - 1) % colors.length];
  }

  generateSeparateTickets() {
    this.separetTicket = [];
    const mapTickets = new Map<number, TicketClient>();

    const unpaidItems = this.previousOrders
      .flatMap((o) => o.items)
      .filter((item) => !item.isPaid);

    unpaidItems.forEach((item) => {
      const client = item.guestNumber || 1;

      if (!mapTickets.has(client)) {
        mapTickets.set(client, {
          guestNumber: client,
          items: [],
          subtotal: 0,
          total: 0,
        });
      }

      const ticket = mapTickets.get(client)!;
      const existingItem = ticket.items.find(
        (i) => i.productId === item.productId,
      );

      if (existingItem) {
        existingItem.quantity += item.quantity;
      } else {
        ticket.items.push({ ...item });
      }

      ticket.subtotal += item.price * item.quantity;
      ticket.total = ticket.subtotal * this.ivaMultiplier;
    });

    this.separetTicket = Array.from(mapTickets.values()).sort(
      (a, b) => a.guestNumber - b.guestNumber,
    );
  }

  openPaymentMethod() {
    this.showCheckoutModal = true;
    this.splitCheckMode = false;
  }

  closePaymentMethod() {
    this.showCheckoutModal = false;
  }

  activateSeparateTickets() {
    this.splitCheckMode = true;
    this.generateSeparateTickets();
  }

  processFullPayment() {
    this.closePaymentMethod();

    Swal.fire({
      title: '¿Cerrar cuenta?',
      text: `El total es de $${this.getGrandTotalWithIva().toFixed(2)}.`,
      icon: 'question',
      input: 'select',
      inputOptions: {
        Efectivo: 'Efectivo',
        Tarjeta: 'Tarjeta Débito/Crédito',
        Transferencia: 'Transferencia',
        Cortesía: 'Cortesía (Invita la casa)',
      },
      inputPlaceholder: 'Selecciona método de pago',
      showCancelButton: true,
      confirmButtonColor: '#10b981',
      cancelButtonColor: '#ef4444',
      confirmButtonText: 'Continuar',
      cancelButtonText: 'Cancelar',
      preConfirm: (value) => {
        if (!value)
          Swal.showValidationMessage('Por favor selecciona un método de pago');
        return value;
      },
    }).then(async (result) => {
      if (result.isConfirmed) {
        const paymentMethod = result.value;
        const tipAmount = await this.askForTip(this.getGrandTotalWithIva());

        if (tipAmount === -1) {
          this.openPaymentMethod();
          return;
        }

        this.paymentMethod = {
          paymentMethod: paymentMethod,
          tipAmount: tipAmount,
        };
        this.confirmCheckout();
      }
    });
  }

  processSeparatePayment(ticket: TicketClient) {
    this.closePaymentMethod();

    Swal.fire({
      title: `Cobrar Cliente ${ticket.guestNumber}`,
      text: `El total es de $${ticket.total.toFixed(2)}. Selecciona método de pago:`,
      icon: 'question',
      input: 'select',
      inputOptions: {
        Efectivo: 'Efectivo',
        Tarjeta: 'Tarjeta Débito/Crédito',
        Transferencia: 'Transferencia',
        Cortesía: 'Cortesía (Invita la casa)',
      },
      inputPlaceholder: 'Selecciona método de pago',
      showCancelButton: true,
      confirmButtonColor: '#10b981',
      cancelButtonColor: '#ef4444',
      confirmButtonText: 'Continuar',
      cancelButtonText: 'Cancelar',
      preConfirm: (value) => {
        if (!value)
          Swal.showValidationMessage('Por favor selecciona un método de pago');
        return value;
      },
    }).then(async (result) => {
      if (result.isConfirmed) {
        const selectedPaymentMethod = result.value;
        const tipAmount = await this.askForTip(ticket.total);

        if (tipAmount === -1) {
          this.openPaymentMethod();
          return;
        }

        this.orderService
          .checkoutGuest(this.tableId, ticket.guestNumber, {
            paymentMethod: selectedPaymentMethod,
            tipAmount: tipAmount,
          })
          .subscribe({
            next: () => {
              this.paymentMethod = {
                paymentMethod: selectedPaymentMethod,
                tipAmount: tipAmount,
              };
              this.printGuestReceipt(ticket, selectedPaymentMethod);
              this.toastr.success(
                `Cliente ${ticket.guestNumber} cobrado exitosamente`,
                '¡Listo!',
              );
              this.loadTableInfo();
            },
            error: (err) => {
              console.error(err);
              this.toastr.error(
                'Error al registrar el cobro del ticket',
                'Error',
              );
              this.openPaymentMethod();
            },
          });
      } else {
        this.openPaymentMethod();
      }
    });
  }

  printGuestReceipt(ticket: TicketClient, paymentMethod: string) {
    const orderData = {
      tableName: `${this.tableName} (Cliente ${ticket.guestNumber})`,
      orderNumber: this.previousOrders[0]?.orderNumber || '--',
      items: ticket.items,
      subtotal: ticket.subtotal,
      iva: ticket.subtotal * this.IVA_RATE,
      total: ticket.total + (this.paymentMethod.tipAmount || 0),
      paymentMethod: paymentMethod,
    };

    this.printingService.printTicket(orderData);
  }

  get canManageCash(): boolean {
    const role = this.authService.getRole();
    return role === 'Admin' || role === 'Cashier';
  }

  cancelOrder(orderId: number) {
    Swal.fire({
      title: '¿Cancelar esta orden?',
      text: 'La orden desaparecerá de esta mesa y se notificará a la cocina en tiempo real.',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#ef4444',
      cancelButtonColor: '#64748b',
      confirmButtonText: 'Sí, cancelar orden',
      cancelButtonText: 'No, regresar',
    }).then((result) => {
      if (result.isConfirmed) {
        this.orderService.updateOrderStatus(orderId, 'Cancelled').subscribe({
          next: () => {
            this.toastr.success('Orden cancelada exitosamente', 'Cancelada');
            this.loadTableInfo();
          },
          error: (err) =>
            this.toastr.error('Error al cancelar la orden', 'Error'),
        });
      }
    });
  }

  freeEmptyTable() {
    Swal.fire({
      title: '¿Liberar Mesa?',
      text: 'Se cerrará esta mesa porque no tiene pedidos activos.',
      icon: 'question',
      showCancelButton: true,
      confirmButtonColor: '#ef4444',
      cancelButtonColor: '#64748b',
      confirmButtonText: 'Sí, liberar mesa',
      cancelButtonText: 'Cancelar',
    }).then((result) => {
      if (result.isConfirmed) {
        this.tableService.freeTable(this.tableId).subscribe({
          next: () => {
            this.toastr.success('Mesa liberada correctamente', 'Éxito');
            this.router.navigate(['/tables']);
          },
          error: () => this.toastr.error('Error al liberar la mesa', 'Error'),
        });
      }
    });
  }

  getAvailableStock(product: any): number {
    const inCart = this.currentOrder
      .filter((item) => item.product.id === product.id)
      .reduce((sum, item) => sum + item.quantity, 0);

    return product.calculatedStock - inCart;
  }

  toggleTheme() {
    this.themeService.toggleTheme();
  }

  get isDarkMode() {
    return this.themeService.isDarkMode;
  }

  openModifierModal(product: Product) {
    this.selectedProductForModifiers = product;
    this.selectedModifiers = {};
    this.currentModifierExtraPrice = 0;

    if (product.modifierGroups && product.modifierGroups.length > 0) {
      this.showModifierModal = true;
    } else {
      this.confirmModifiers(true);
    }
  }

  closeModifierModal() {
    this.showModifierModal = false;
    this.selectedProductForModifiers = null;
  }

  toggleModifier(group: any, option: any) {
    if (group.type === 'radio') {
      this.selectedModifiers[group.name] = [option];
    } else {
      if (!this.selectedModifiers[group.name])
        this.selectedModifiers[group.name] = [];
      const index = this.selectedModifiers[group.name].findIndex(
        (o: any) => o.name === option.name,
      );

      if (index > -1) this.selectedModifiers[group.name].splice(index, 1);
      else this.selectedModifiers[group.name].push(option);
    }
    this.calculateModifierPrice();
  }

  calculateModifierPrice() {
    this.currentModifierExtraPrice = 0;
    Object.values(this.selectedModifiers).forEach((options: any) => {
      options.forEach(
        (opt: any) => (this.currentModifierExtraPrice += opt.price),
      );
    });
  }

  confirmModifiers(skipModal = false) {
    if (!this.selectedProductForModifiers) return;

    let modifiersString = '';
    if (!skipModal) {
      const selectedNames: string[] = [];
      Object.values(this.selectedModifiers).forEach((options: any) => {
        options.forEach((opt: any) =>
          selectedNames.push(opt.price > 0 ? `+${opt.name}` : opt.name),
        );
      });
      modifiersString = selectedNames.join(', ');
    }

    const finalPrice =
      this.selectedProductForModifiers.price + this.currentModifierExtraPrice;

    this.addToOrderWithModifiers(
      this.selectedProductForModifiers,
      finalPrice,
      modifiersString,
    );

    this.closeModifierModal();
  }

  addToOrderWithModifiers(
    product: Product,
    finalPrice: number,
    modifiers: string,
  ) {
    const existingItem = this.currentOrder.find(
      (item: any) =>
        item.product.id === product.id &&
        item.guestNumber === this.selectedGuest &&
        item.modifiers === modifiers,
    );

    if (existingItem) {
      existingItem.quantity += 1;
    } else {
      this.currentOrder.push({
        product: { ...product, price: finalPrice },
        quantity: 1,
        guestNumber: this.selectedGuest,
        note: '',
        modifiers: modifiers !== '' ? modifiers : undefined,
      });
    }
  }

  loadModifiers() {
    this.modifierService.getModifiers().subscribe({
      next: (data) => {
        this.modifierGroups = data;
      },
      error: (err) => {
        console.error('Error cargando modificadores', err);
      },
    });
  }

  handleImageError(event: any) {
    event.target.src = 'https://placehold.co/500x500/e2e8f0/64748b?text=Sin+Foto';
  }
}
