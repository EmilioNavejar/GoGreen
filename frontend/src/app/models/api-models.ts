export interface Product {
  id: number;
  name: string;
  description: string;
  price: number;
  imageUrl: string;
  category: number;
  calculatedStock: number;
  modifierGroups?: ModifierGroup[];
}

export interface ProductDTO {
  id: number;
  name: string;
  description: string;
  price: number;
  imageUrl: string;
  category: number;
  stock: number;
  isActive: boolean;
  calculatedStock: number;
  modifierGroups?: ModifierGroup[];
}

export interface OrderItem {
  id: number;
  productId: number;
  productName: string;
  categoryId: number;
  quantity: number;
  price: number;
  note?: string;
  guestNumber: number;
  isPaid: boolean;
  status: string;
  modifiers?: string;
}

export interface CreateProductDTO {
  name: string;
  description: string;
  price: number;
  imageUrl: string;
  category: number;
  stock: number;
  modifierGroupIds?: number[];
}

export interface UpdateProductDTO {
  name: string;
  description: string;
  price: number;
  imageUrl: string;
  category: number;
  stock: number;
  isActive: boolean;
  modifierGroupIds?: number[];
}

export interface Order {
  id: number;
  orderNumber: string;
  tableId: number;
  tableName: string;
  totalAmount: number;
  guestCount: number;
  status: string;
  createdAt: Date;
  items: OrderItem[];
}

export interface CreateOrderDetailDTO {
  productId: number;
  quantity: number;
  note?: string;
  guestNumber: number;
  modifiers?: string;
}

export interface CreateOrderDTO {
  tableId: number;
  guestCount: number;
  waiterId: number;
  items: CreateOrderDetailDTO[];
  modifiers?: string;
}

export interface TableDTO {
  id: number;
  name: string;
  capacity: number;
  isActive: boolean;
  currentGuests: number;
}

export interface CreateTableDTO {
  name: string;
  capacity: number;
}

export interface CheckoutRequest {
  paymentMethod: string;
  tipAmount?: number;
}

export interface TicketClient {
  guestNumber: number;
  items: any[];
  subtotal: number;
  total: number;
}

export interface LoginRequest {
  pin: string;
}

export interface AuthResponse {
  id: number;
  name: string;
  lastName: string;
  role: string;
  token: string;
}

export interface UserDTO {
  id: number;
  name: string;
  lastName: string;
  role: string;
  isActive: boolean;
}

export interface RegisterRequest {
  name: string;
  lastName: string;
  pin: string;
  role: string;
}

export interface CashRegisterDTO {
  id: number;
  cashierName: string;
  openTime: string;
  closeTime?: string;
  startingCash: number;
  cashSales: number;
  cardSales: number;
  expectedCash: number;
  actualCash?: number;
  difference?: number;
  status: string;
  transferSales: number;
  courtesySales: number;
}

export interface Ingredient {
  id: number;
  name: string;
  unitOfMeasure: string;
  currentStock: number;
  minimumStockAlert: number;
  isActive?: boolean;
}

export interface WaiterReport {
  waiterName: string;
  cashSales: number;
  cardSales: number;
  transferSales: number;
  totalTips: number;
  cashTips: number;
  cardTips: number;
  transferTips: number;
  totalSales: number;
}

export interface StationOrder extends Order {
  elapsedMinutes: number;
  stationItems: OrderItem[];
}

export interface ModifierOption {
  id: number;
  name: string;
  price: number;
}

export interface ModifierGroup {
  id: number;
  name: string;
  type: string;
  options: ModifierOption[];
}
